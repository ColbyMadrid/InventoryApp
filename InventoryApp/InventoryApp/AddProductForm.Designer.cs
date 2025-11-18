namespace InventoryApp
{
    partial class AddProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TitleLabel = new System.Windows.Forms.Label();
            this.IDLabel = new System.Windows.Forms.Label();
            this.IDBox = new System.Windows.Forms.TextBox();
            this.NameLabel = new System.Windows.Forms.Label();
            this.NameBox = new System.Windows.Forms.TextBox();
            this.InvLabel = new System.Windows.Forms.Label();
            this.InvBox = new System.Windows.Forms.TextBox();
            this.PriceLabel = new System.Windows.Forms.Label();
            this.PriceBox = new System.Windows.Forms.TextBox();
            this.MaxLabel = new System.Windows.Forms.Label();
            this.MaxBox = new System.Windows.Forms.TextBox();
            this.MinLabel = new System.Windows.Forms.Label();
            this.MinBox = new System.Windows.Forms.TextBox();
            this.CandidatesLabel = new System.Windows.Forms.Label();
            this.CandidatePartsGrid = new System.Windows.Forms.DataGridView();
            this.AddButton = new System.Windows.Forms.Button();
            this.CandidateSearchBox = new System.Windows.Forms.TextBox();
            this.SearchCandidateButton = new System.Windows.Forms.Button();
            this.AssociatedPartsGrid = new System.Windows.Forms.DataGridView();
            this.AssociatedLabel = new System.Windows.Forms.Label();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.SaveButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.CandidatePartsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AssociatedPartsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLabel.Location = new System.Drawing.Point(20, 20);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(120, 25);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Add Product";
            // 
            // IDLabel
            // 
            this.IDLabel.AutoSize = true;
            this.IDLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IDLabel.Location = new System.Drawing.Point(20, 175);
            this.IDLabel.Name = "IDLabel";
            this.IDLabel.Size = new System.Drawing.Size(31, 25);
            this.IDLabel.TabIndex = 1;
            this.IDLabel.Text = "ID";
            // 
            // IDBox
            // 
            this.IDBox.Location = new System.Drawing.Point(125, 175);
            this.IDBox.Multiline = true;
            this.IDBox.Name = "IDBox";
            this.IDBox.ReadOnly = true;
            this.IDBox.Size = new System.Drawing.Size(150, 25);
            this.IDBox.TabIndex = 2;
            this.IDBox.TabStop = false;
            this.IDBox.WordWrap = false;
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameLabel.Location = new System.Drawing.Point(20, 225);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(64, 25);
            this.NameLabel.TabIndex = 3;
            this.NameLabel.Text = "Name";
            // 
            // NameBox
            // 
            this.NameBox.Location = new System.Drawing.Point(125, 225);
            this.NameBox.Multiline = true;
            this.NameBox.Name = "NameBox";
            this.NameBox.Size = new System.Drawing.Size(150, 25);
            this.NameBox.TabIndex = 4;
            this.NameBox.WordWrap = false;
            // 
            // InvLabel
            // 
            this.InvLabel.AutoSize = true;
            this.InvLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InvLabel.Location = new System.Drawing.Point(20, 275);
            this.InvLabel.Name = "InvLabel";
            this.InvLabel.Size = new System.Drawing.Size(92, 25);
            this.InvLabel.TabIndex = 5;
            this.InvLabel.Text = "Inventory";
            // 
            // InvBox
            // 
            this.InvBox.Location = new System.Drawing.Point(125, 275);
            this.InvBox.Multiline = true;
            this.InvBox.Name = "InvBox";
            this.InvBox.Size = new System.Drawing.Size(150, 25);
            this.InvBox.TabIndex = 6;
            this.InvBox.WordWrap = false;
            // 
            // PriceLabel
            // 
            this.PriceLabel.AutoSize = true;
            this.PriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PriceLabel.Location = new System.Drawing.Point(20, 325);
            this.PriceLabel.Name = "PriceLabel";
            this.PriceLabel.Size = new System.Drawing.Size(56, 25);
            this.PriceLabel.TabIndex = 7;
            this.PriceLabel.Text = "Price";
            // 
            // PriceBox
            // 
            this.PriceBox.Location = new System.Drawing.Point(125, 325);
            this.PriceBox.Multiline = true;
            this.PriceBox.Name = "PriceBox";
            this.PriceBox.Size = new System.Drawing.Size(150, 25);
            this.PriceBox.TabIndex = 8;
            this.PriceBox.WordWrap = false;
            // 
            // MaxLabel
            // 
            this.MaxLabel.AutoSize = true;
            this.MaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaxLabel.Location = new System.Drawing.Point(20, 375);
            this.MaxLabel.Name = "MaxLabel";
            this.MaxLabel.Size = new System.Drawing.Size(50, 25);
            this.MaxLabel.TabIndex = 9;
            this.MaxLabel.Text = "Max";
            // 
            // MaxBox
            // 
            this.MaxBox.Location = new System.Drawing.Point(100, 375);
            this.MaxBox.Multiline = true;
            this.MaxBox.Name = "MaxBox";
            this.MaxBox.Size = new System.Drawing.Size(100, 25);
            this.MaxBox.TabIndex = 10;
            this.MaxBox.WordWrap = false;
            // 
            // MinLabel
            // 
            this.MinLabel.AutoSize = true;
            this.MinLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinLabel.Location = new System.Drawing.Point(225, 375);
            this.MinLabel.Name = "MinLabel";
            this.MinLabel.Size = new System.Drawing.Size(44, 25);
            this.MinLabel.TabIndex = 11;
            this.MinLabel.Text = "Min";
            // 
            // MinBox
            // 
            this.MinBox.Location = new System.Drawing.Point(305, 375);
            this.MinBox.Multiline = true;
            this.MinBox.Name = "MinBox";
            this.MinBox.Size = new System.Drawing.Size(100, 25);
            this.MinBox.TabIndex = 12;
            this.MinBox.WordWrap = false;
            // 
            // CandidatesLabel
            // 
            this.CandidatesLabel.AutoSize = true;
            this.CandidatesLabel.Location = new System.Drawing.Point(450, 100);
            this.CandidatesLabel.Name = "CandidatesLabel";
            this.CandidatesLabel.Size = new System.Drawing.Size(96, 13);
            this.CandidatesLabel.TabIndex = 13;
            this.CandidatesLabel.Text = "All Candidate Parts";
            // 
            // CandidatePartsGrid
            // 
            this.CandidatePartsGrid.AllowUserToAddRows = false;
            this.CandidatePartsGrid.AllowUserToDeleteRows = false;
            this.CandidatePartsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CandidatePartsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CandidatePartsGrid.Location = new System.Drawing.Point(450, 120);
            this.CandidatePartsGrid.MultiSelect = false;
            this.CandidatePartsGrid.Name = "CandidatePartsGrid";
            this.CandidatePartsGrid.ReadOnly = true;
            this.CandidatePartsGrid.RowHeadersVisible = false;
            this.CandidatePartsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CandidatePartsGrid.Size = new System.Drawing.Size(450, 175);
            this.CandidatePartsGrid.TabIndex = 14;
            // 
            // AddButton
            // 
            this.AddButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.Location = new System.Drawing.Point(800, 315);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(75, 30);
            this.AddButton.TabIndex = 15;
            this.AddButton.Text = "Add";
            this.AddButton.UseVisualStyleBackColor = true;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // CandidateSearchBox
            // 
            this.CandidateSearchBox.Location = new System.Drawing.Point(700, 80);
            this.CandidateSearchBox.Multiline = true;
            this.CandidateSearchBox.Name = "CandidateSearchBox";
            this.CandidateSearchBox.Size = new System.Drawing.Size(200, 25);
            this.CandidateSearchBox.TabIndex = 16;
            this.CandidateSearchBox.WordWrap = false;
            // 
            // SearchCandidateButton
            // 
            this.SearchCandidateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchCandidateButton.Location = new System.Drawing.Point(600, 80);
            this.SearchCandidateButton.Name = "SearchCandidateButton";
            this.SearchCandidateButton.Size = new System.Drawing.Size(75, 25);
            this.SearchCandidateButton.TabIndex = 17;
            this.SearchCandidateButton.Text = "Search";
            this.SearchCandidateButton.UseVisualStyleBackColor = true;
            this.SearchCandidateButton.Click += new System.EventHandler(this.SearchCandidateButton_Click);
            // 
            // AssociatedPartsGrid
            // 
            this.AssociatedPartsGrid.AllowUserToAddRows = false;
            this.AssociatedPartsGrid.AllowUserToDeleteRows = false;
            this.AssociatedPartsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.AssociatedPartsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AssociatedPartsGrid.Location = new System.Drawing.Point(450, 375);
            this.AssociatedPartsGrid.MultiSelect = false;
            this.AssociatedPartsGrid.Name = "AssociatedPartsGrid";
            this.AssociatedPartsGrid.ReadOnly = true;
            this.AssociatedPartsGrid.RowHeadersVisible = false;
            this.AssociatedPartsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.AssociatedPartsGrid.Size = new System.Drawing.Size(450, 175);
            this.AssociatedPartsGrid.TabIndex = 18;
            // 
            // AssociatedLabel
            // 
            this.AssociatedLabel.AutoSize = true;
            this.AssociatedLabel.Location = new System.Drawing.Point(450, 350);
            this.AssociatedLabel.Name = "AssociatedLabel";
            this.AssociatedLabel.Size = new System.Drawing.Size(174, 13);
            this.AssociatedLabel.TabIndex = 19;
            this.AssociatedLabel.Text = "Parts Associated With This Product";
            // 
            // DeleteButton
            // 
            this.DeleteButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteButton.Location = new System.Drawing.Point(800, 575);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(75, 30);
            this.DeleteButton.TabIndex = 20;
            this.DeleteButton.Text = "Delete";
            this.DeleteButton.UseVisualStyleBackColor = true;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // CancelButton
            // 
            this.CancelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelButton.Location = new System.Drawing.Point(800, 625);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 30);
            this.CancelButton.TabIndex = 21;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // SaveButton
            // 
            this.SaveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveButton.Location = new System.Drawing.Point(700, 625);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(75, 30);
            this.SaveButton.TabIndex = 22;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // AddProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 711);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.AssociatedLabel);
            this.Controls.Add(this.AssociatedPartsGrid);
            this.Controls.Add(this.SearchCandidateButton);
            this.Controls.Add(this.CandidateSearchBox);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.CandidatePartsGrid);
            this.Controls.Add(this.CandidatesLabel);
            this.Controls.Add(this.MinBox);
            this.Controls.Add(this.MinLabel);
            this.Controls.Add(this.MaxBox);
            this.Controls.Add(this.MaxLabel);
            this.Controls.Add(this.PriceBox);
            this.Controls.Add(this.PriceLabel);
            this.Controls.Add(this.InvBox);
            this.Controls.Add(this.InvLabel);
            this.Controls.Add(this.NameBox);
            this.Controls.Add(this.NameLabel);
            this.Controls.Add(this.IDBox);
            this.Controls.Add(this.IDLabel);
            this.Controls.Add(this.TitleLabel);
            this.MaximizeBox = false;
            this.Name = "AddProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Product";
            this.Load += new System.EventHandler(this.AddProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CandidatePartsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AssociatedPartsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.Label IDLabel;
        private System.Windows.Forms.TextBox IDBox;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.TextBox NameBox;
        private System.Windows.Forms.Label InvLabel;
        private System.Windows.Forms.TextBox InvBox;
        private System.Windows.Forms.Label PriceLabel;
        private System.Windows.Forms.TextBox PriceBox;
        private System.Windows.Forms.Label MaxLabel;
        private System.Windows.Forms.TextBox MaxBox;
        private System.Windows.Forms.Label MinLabel;
        private System.Windows.Forms.TextBox MinBox;
        private System.Windows.Forms.Label CandidatesLabel;
        private System.Windows.Forms.DataGridView CandidatePartsGrid;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.TextBox CandidateSearchBox;
        private System.Windows.Forms.Button SearchCandidateButton;
        private System.Windows.Forms.DataGridView AssociatedPartsGrid;
        private System.Windows.Forms.Label AssociatedLabel;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.Button SaveButton;
    }
}