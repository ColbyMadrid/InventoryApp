using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp
{
    public partial class AddProductForm : Form
    {
        BindingList<Part> associated = new BindingList<Part>();

        public AddProductForm()
        {
            InitializeComponent();
        }

        void AddProductForm_Load(object sender, EventArgs e)
        {
            TitleLabel.Text = "Add Product";

            var nextId = Inventory.Products.Any() ? Inventory.Products.Max(p => p.ProductID) + 1 : 0;
            IDBox.Text = nextId.ToString();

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

        void AnyFieldChanged(object sender, EventArgs e)
        {
            UpdateSaveEnabled();
        }

        void UpdateSaveEnabled()
        {
            SaveButton.Enabled = FormIsValid(silent: true);
        }

        bool FormIsValid(bool silent)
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
            var rows = CandidatePartsGrid.Rows.Cast<DataGridViewRow>();
            var hit = rows.FirstOrDefault(r =>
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
                if (MessageBox.Show($"Remove part \"{p.Name}\" from product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    associated.Remove(p);
            }
            else
            {
                MessageBox.Show("Select a part to remove.");
            }
        }

        void SaveButton_Click(object sender, EventArgs e)
        {
            if (!FormIsValid(silent: false))
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text)) { MessageBox.Show("Name required."); return; }
                if (!int.TryParse(InvBox.Text, out _)) { MessageBox.Show("Inventory must be an integer."); return; }
                if (!decimal.TryParse(PriceBox.Text, out _)) { MessageBox.Show("Price must be numeric."); return; }
                if (!int.TryParse(MaxBox.Text, out _)) { MessageBox.Show("Max must be an integer."); return; }
                if (!int.TryParse(MinBox.Text, out _)) { MessageBox.Show("Min must be an integer."); return; }
                int min = int.Parse(MinBox.Text), max = int.Parse(MaxBox.Text), stock = int.Parse(InvBox.Text);
                if (min > max) { MessageBox.Show("Min cannot be greater than Max."); return; }
                if (stock < min || stock > max) { MessageBox.Show("Inventory must be between Min and Max."); return; }
                return;
            }

            var product = new Product
            {
                ProductID = int.Parse(IDBox.Text),
                Name = NameBox.Text.Trim(),
                InStock = int.Parse(InvBox.Text),
                Price = decimal.Parse(PriceBox.Text),
                Min = int.Parse(MinBox.Text),
                Max = int.Parse(MaxBox.Text)
            };

            foreach (var part in associated)
                product.associatedParts.Add(part);

            Inventory.AddProduct(product);
            DialogResult = DialogResult.OK;
            Close();
        }

        void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
