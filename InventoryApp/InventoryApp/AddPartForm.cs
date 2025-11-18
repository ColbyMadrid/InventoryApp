using System;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp
{
    public partial class AddPartForm : Form
    {
        public AddPartForm()
        {
            InitializeComponent();
        }

        void AddPartForm_Load(object sender, EventArgs e)
        {
            var nextId = Inventory.AllParts.Any() ? Inventory.AllParts.Max(p => p.PartID) + 1 : 0;
            IDBox.Text = nextId.ToString();
            LastFieldLabel.Text = InHouseRadio.Checked ? "Machine ID" : "Company Name";
        }

        void InHouseRadio_CheckedChanged(object sender, EventArgs e)
        {
            LastFieldLabel.Text = "Machine ID";
        }

        void OutsourcedRadio_CheckedChanged(object sender, EventArgs e)
        {
            LastFieldLabel.Text = "Company Name";
        }

        void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text)) { MessageBox.Show("Name required."); return; }
            if (!int.TryParse(InvBox.Text, out var stock)) { MessageBox.Show("Inventory must be an integer."); return; }
            if (!decimal.TryParse(PriceBox.Text, out var price)) { MessageBox.Show("Price must be numeric."); return; }
            if (!int.TryParse(MaxBox.Text, out var max)) { MessageBox.Show("Max must be an integer."); return; }
            if (!int.TryParse(MinBox.Text, out var min)) { MessageBox.Show("Min must be an integer."); return; }
            if (min > max) { MessageBox.Show("Min cannot be greater than Max."); return; }
            if (stock < min || stock > max) { MessageBox.Show("Inventory must be between Min and Max."); return; }

            var id = int.Parse(IDBox.Text);

            if (InHouseRadio.Checked)
            {
                if (!int.TryParse(LastFieldBox.Text, out var machineId)) { MessageBox.Show("Machine ID must be an integer."); return; }
                var part = new InHouse { PartID = id, Name = NameBox.Text.Trim(), InStock = stock, Price = price, Min = min, Max = max, MachineID = machineId };
                Inventory.AddPart(part);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(LastFieldBox.Text)) { MessageBox.Show("Company Name required."); return; }
                var part = new Outsourced { PartID = id, Name = NameBox.Text.Trim(), InStock = stock, Price = price, Min = min, Max = max, CompanyName = LastFieldBox.Text.Trim() };
                Inventory.AddPart(part);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
