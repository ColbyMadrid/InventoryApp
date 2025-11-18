using System;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        void MainForm_Load(object sender, EventArgs e)
        {
            PartsGrid.AutoGenerateColumns = true;
            ProductsGrid.AutoGenerateColumns = true;

            PartsGrid.DataSource = Inventory.AllParts;
            ProductsGrid.DataSource = Inventory.Products;

            if (Inventory.AllParts.Count == 0 && Inventory.Products.Count == 0)
            {
                Inventory.AddPart(new InHouse { PartID = 0, Name = "Wheel", Price = 12.11m, InStock = 15, Min = 5, Max = 25, MachineID = 1 });
                Inventory.AddPart(new InHouse { PartID = 1, Name = "Pedal", Price = 8.22m, InStock = 11, Min = 5, Max = 25, MachineID = 2 });
                Inventory.AddPart(new InHouse { PartID = 2, Name = "Chain", Price = 8.33m, InStock = 12, Min = 5, Max = 25, MachineID = 3 });
                Inventory.AddPart(new InHouse { PartID = 3, Name = "Seat", Price = 4.55m, InStock = 8, Min = 5, Max = 25, MachineID = 4 });

                Inventory.AddProduct(new Product { ProductID = 0, Name = "Red Bicycle", Price = 11.44m, InStock = 15, Min = 1, Max = 25 });
                Inventory.AddProduct(new Product { ProductID = 1, Name = "Yellow Bicycle", Price = 9.66m, InStock = 19, Min = 1, Max = 20 });
                Inventory.AddProduct(new Product { ProductID = 2, Name = "Blue Bicycle", Price = 12.77m, InStock = 5, Min = 1, Max = 25 });
            }

            PartsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ProductsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            PartsGrid.MultiSelect = false;
            ProductsGrid.MultiSelect = false;
            PartsGrid.ReadOnly = true;
            ProductsGrid.ReadOnly = true;
        }

        void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        void DeletePartButton_Click(object sender, EventArgs e)
        {
            if (PartsGrid.CurrentRow?.DataBoundItem is Part p)
            {
                if (MessageBox.Show($"Delete part \"{p.Name}\"?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Inventory.DeletePart(p);
                    PartsGrid.ClearSelection();
                    PartsGrid.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Select a part first.");
            }
        }

        void DeleteProductButton_Click(object sender, EventArgs e)
        {
            if (ProductsGrid.CurrentRow?.DataBoundItem is Product prod)
            {
                if (prod.associatedParts != null && prod.associatedParts.Count > 0)
                {
                    MessageBox.Show("Cannot delete a product with associated parts.");
                    return;
                }
                if (MessageBox.Show($"Delete product \"{prod.Name}\"?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Inventory.RemoveProduct(prod.ProductID);
                    ProductsGrid.ClearSelection();
                    ProductsGrid.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Select a product first.");
            }
        }

        void AddPartButton_Click(object sender, EventArgs e)
        {
            using (var f = new AddPartForm())
            {
                f.ShowDialog(this);
                PartsGrid.Refresh();
            }
        }

        void ModifyPartButton_Click(object sender, EventArgs e)
        {
            if (PartsGrid.CurrentRow?.DataBoundItem is Part p)
            {
                using (var f = new ModifyPartForm(p))
                {
                    f.ShowDialog(this);
                    PartsGrid.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Select a part to modify.");
            }
        }

        void AddProductButton_Click(object sender, EventArgs e)
        {
            using (var f = new AddProductForm())
            {
                f.ShowDialog(this);
                ProductsGrid.Refresh();
            }
        }

        void ModifyProductButton_Click(object sender, EventArgs e)
        {
            if (ProductsGrid.CurrentRow?.DataBoundItem is Product prod)
            {
                using (var f = new ModifyProductForm(prod))
                {
                    f.ShowDialog(this);
                    ProductsGrid.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Select a product to modify.");
            }
        }

        void SearchPartButton_Click(object sender, EventArgs e)
        {
            SelectPartMatch(PartSearchBox.Text?.Trim() ?? "");
        }

        void SearchProductButton_Click(object sender, EventArgs e)
        {
            SelectProductMatch(ProductSearchBox.Text?.Trim() ?? "");
        }

        void PartSearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectPartMatch(PartSearchBox.Text?.Trim() ?? "");
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        void ProductSearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectProductMatch(ProductSearchBox.Text?.Trim() ?? "");
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        void SelectPartMatch(string query)
        {
            PartsGrid.ClearSelection();
            if (string.IsNullOrEmpty(query)) return;
            int id;
            var hit = PartsGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
            {
                var part = r.DataBoundItem as Part;
                if (part == null) return false;
                if (int.TryParse(query, out id) && part.PartID == id) return true;
                return part.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            });
            if (hit != null)
            {
                hit.Selected = true;
                PartsGrid.FirstDisplayedScrollingRowIndex = hit.Index;
            }
            else
            {
                MessageBox.Show("No matching part found.");
            }
        }

        void SelectProductMatch(string query)
        {
            ProductsGrid.ClearSelection();
            if (string.IsNullOrEmpty(query)) return;
            int id;
            var hit = ProductsGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
            {
                var prod = r.DataBoundItem as Product;
                if (prod == null) return false;
                if (int.TryParse(query, out id) && prod.ProductID == id) return true;
                return prod.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            });
            if (hit != null)
            {
                hit.Selected = true;
                ProductsGrid.FirstDisplayedScrollingRowIndex = hit.Index;
            }
            else
            {
                MessageBox.Show("No matching product found.");
            }
        }

        private void SearchPartButton_Click_1(object sender, EventArgs e)
        {
            SelectPartMatch(PartSearchBox.Text?.Trim() ?? "");
        }

        private void SearchProductButton_Click_1(object sender, EventArgs e)
        {
            SelectProductMatch(ProductSearchBox.Text?.Trim() ?? "");
        }

    }
}
