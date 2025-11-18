using System;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp
{
    public partial class ModifyPartForm : Form
    {
        Part original;

        public ModifyPartForm(Part part)
        {
            InitializeComponent();
            original = part;
        }

        void ModifyPartForm_Load(object sender, EventArgs e)
        {
            TitleLabel.Text = "Modify Part";
            IDBox.Text = original.PartID.ToString();
            NameBox.Text = original.Name;
            InvBox.Text = original.InStock.ToString();
            PriceBox.Text = original.Price.ToString();
            MinBox.Text = original.Min.ToString();
            MaxBox.Text = original.Max.ToString();

            if (original is InHouse ih)
            {
                InHouseRadio.Checked = true;
                LastFieldLabel.Text = "Machine ID";
                LastFieldBox.Text = ih.MachineID.ToString();
            }
            else if (original is Outsourced os)
            {
                OutsourcedRadio.Checked = true;
                LastFieldLabel.Text = "Company Name";
                LastFieldBox.Text = os.CompanyName;
            }
        }

        void InHouseRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (InHouseRadio.Checked) LastFieldLabel.Text = "Machine ID";
        }

        void OutsourcedRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (OutsourcedRadio.Checked) LastFieldLabel.Text = "Company Name";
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

            var id = original.PartID;

            if (InHouseRadio.Checked)
            {
                if (!int.TryParse(LastFieldBox.Text, out var machineId)) { MessageBox.Show("Machine ID must be an integer."); return; }

                Part updated;
                if (original is InHouse ih)
                {
                    ih.Name = NameBox.Text.Trim();
                    ih.InStock = stock;
                    ih.Price = price;
                    ih.Min = min;
                    ih.Max = max;
                    ih.MachineID = machineId;
                    updated = ih;
                }
                else
                {
                    updated = new InHouse
                    {
                        PartID = id,
                        Name = NameBox.Text.Trim(),
                        InStock = stock,
                        Price = price,
                        Min = min,
                        Max = max,
                        MachineID = machineId
                    };
                }

                Inventory.UpdatePart(id, updated);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(LastFieldBox.Text)) { MessageBox.Show("Company Name required."); return; }

                Part updated;
                if (original is Outsourced os)
                {
                    os.Name = NameBox.Text.Trim();
                    os.InStock = stock;
                    os.Price = price;
                    os.Min = min;
                    os.Max = max;
                    os.CompanyName = LastFieldBox.Text.Trim();
                    updated = os;
                }
                else
                {
                    updated = new Outsourced
                    {
                        PartID = id,
                        Name = NameBox.Text.Trim(),
                        InStock = stock,
                        Price = price,
                        Min = min,
                        Max = max,
                        CompanyName = LastFieldBox.Text.Trim()
                    };
                }

                Inventory.UpdatePart(id, updated);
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
