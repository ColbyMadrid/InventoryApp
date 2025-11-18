using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp
{
    public partial class ModifyProductForm : Form
    {
        readonly Product original;
        BindingList<Part> associated = new BindingList<Part>();

        public ModifyProductForm(Product product)
        {
            InitializeComponent();
            original = product;
        }

        void ModifyProductForm_Load(object sender, EventArgs e)
        {
            TitleLabel.Text = "Modify Product";

            IDBox.Text = original.ProductID.ToString();
            NameBox.Text = original.Name;
            InvBox.Text = original.InStock.ToString();
            PriceBox.Text = original.Price.ToString();
            MinBox.Text = original.Min.ToString();
            MaxBox.Text = original.Max.ToString();

            foreach (var p in original.associatedParts)
                associated.Add(p);

            CandidatePartsGrid.AutoGenerateColumns = true;
            CandidatePartsGrid.DataSource = Inventory.AllParts;

            AssociatedPartsGrid.AutoGenerateColumns = true;
            AssociatedPartsGrid.DataSource = associated;

            SaveButton.Enabled = false;

            NameBox.TextChanged += AnyFieldChanged;
            InvBox.TextChanged += AnyFieldChanged;
            PriceBox.TextChanged += AnyFieldChanged;
            MaxBox.TextChanged += AnyFieldChanged;
            MinBox.TextChanged += AnyFieldChanged;
            associated.ListChanged += (_, __) => UpdateSaveEnabled();

            UpdateSaveEnabled();
        }

        void AnyFieldChanged(object sender, EventArgs e) => UpdateSaveEnabled();

        void UpdateSaveEnabled() => SaveButton.Enabled = FormIsValid();

        bool FormIsValid()
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text)) return false;
            if (!int.TryParse(InvBox.Text, out var stock)) return false;
            if (!decimal.TryParse(PriceBox.Text, out var price)) return false;
            if (!int.TryParse(MaxBox.Text, out var max)) return false;
            if (!int.TryParse(MinBox.Text, out var min)) return false;
            if (min > max) return false;
            if (stock < min || stock > max) return false;
            return true;
        }

        void SearchCandidateButton_Click(object sender, EventArgs e)
        {
            var q = CandidateSearchBox.Text?.Trim() ?? "";
            CandidatePartsGrid.ClearSelection();
            if (string.IsNullOrEmpty(q)) return;

            int id;
            var hit = CandidatePartsGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
            {
                var part = r.DataBoundItem as Part;
                if (part == null) return false;
                if (int.TryParse(q, out id) && part.PartID == id) return true;
                return part.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
            });

            if (hit != null)
            {
                hit.Selected = true;
                CandidatePartsGrid.FirstDisplayedScrollingRowIndex = hit.Index;
            }
            else
            {
                MessageBox.Show("No matching part found.");
            }
        }

        void AddButton_Click(object sender, EventArgs e)
        {
            if (CandidatePartsGrid.CurrentRow?.DataBoundItem is Part p)
            {
                if (!associated.Any(x => x.PartID == p.PartID))
                    associated.Add(p);
            }
            else
            {
                MessageBox.Show("Select a part to add.");
            }
        }

        void DeleteButton_Click(object sender, EventArgs e)
        {
            if (AssociatedPartsGrid.CurrentRow?.DataBoundItem is Part p)
            {
                if (MessageBox.Show($"Remove part \"{p.Name}\" from product?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    associated.Remove(p);
                }
            }
            else
            {
                MessageBox.Show("Select a part to remove.");
            }
        }

        void SaveButton_Click(object sender, EventArgs e)
        {
            if (!FormIsValid())
            {
                MessageBox.Show("Please fix invalid fields.");
                return;
            }

            var updated = new Product
            {
                ProductID = original.ProductID,
                Name = NameBox.Text.Trim(),
                InStock = int.Parse(InvBox.Text),
                Price = decimal.Parse(PriceBox.Text),
                Min = int.Parse(MinBox.Text),
                Max = int.Parse(MaxBox.Text)
            };

            foreach (var p in associated)
                updated.associatedParts.Add(p);

            Inventory.UpdateProduct(original.ProductID, updated);

            DialogResult = DialogResult.OK;
            Close();
        }

        void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
