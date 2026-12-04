namespace MedFind
{
    partial class CatalogForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabMedicines = new System.Windows.Forms.TabPage();
            this.tabShortage = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.gridMedicines = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblIngredient = new System.Windows.Forms.Label();
            this.cmbIngredient = new System.Windows.Forms.ComboBox();
            this.lblStrength = new System.Windows.Forms.Label();
            this.txtStrength = new System.Windows.Forms.TextBox();
            this.lblForm = new System.Windows.Forms.Label();
            this.cmbForm = new System.Windows.Forms.ComboBox();
            this.chkPrescription = new System.Windows.Forms.CheckBox();
            this.chkShortage = new System.Windows.Forms.CheckBox();
            this.lblReorder = new System.Windows.Forms.Label();
            this.numReorder = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtNewIngredient = new System.Windows.Forms.TextBox();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.gridShortage = new System.Windows.Forms.DataGridView();
            this.tabs.SuspendLayout();
            this.tabMedicines.SuspendLayout();
            this.tabShortage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMedicines)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridShortage)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabMedicines);
            this.tabs.Controls.Add(this.tabShortage);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(900, 600);
            this.tabs.TabIndex = 0;
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.tabs_SelectedIndexChanged);
            // 
            // tabMedicines
            // 
            this.tabMedicines.Controls.Add(this.panel1);
            this.tabMedicines.Controls.Add(this.gridMedicines);
            this.tabMedicines.Controls.Add(this.btnSearch);
            this.tabMedicines.Controls.Add(this.txtSearch);
            this.tabMedicines.Controls.Add(this.lblSearch);
            this.tabMedicines.Location = new System.Drawing.Point(4, 32);
            this.tabMedicines.Name = "tabMedicines";
            this.tabMedicines.Padding = new System.Windows.Forms.Padding(3);
            this.tabMedicines.Size = new System.Drawing.Size(892, 564);
            this.tabMedicines.TabIndex = 0;
            this.tabMedicines.Text = "Medicines";
            this.tabMedicines.UseVisualStyleBackColor = true;
            // 
            // tabShortage
            // 
            this.tabShortage.Controls.Add(this.gridShortage);
            this.tabShortage.Location = new System.Drawing.Point(4, 32);
            this.tabShortage.Name = "tabShortage";
            this.tabShortage.Padding = new System.Windows.Forms.Padding(3);
            this.tabShortage.Size = new System.Drawing.Size(892, 564);
            this.tabShortage.TabIndex = 1;
            this.tabShortage.Text = "Shortage";
            this.tabShortage.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(8, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(65, 23);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(108, 18);
            this.txtSearch.MaximumSize = new System.Drawing.Size(100, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 30);
            this.txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.AutoSize = true;
            this.btnSearch.Location = new System.Drawing.Point(387, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(81, 33);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // gridMedicines
            // 
            this.gridMedicines.AllowUserToAddRows = false;
            this.gridMedicines.AllowUserToDeleteRows = false;
            this.gridMedicines.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gridMedicines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMedicines.Location = new System.Drawing.Point(12, 100);
            this.gridMedicines.MultiSelect = false;
            this.gridMedicines.Name = "gridMedicines";
            this.gridMedicines.ReadOnly = true;
            this.gridMedicines.RowHeadersVisible = false;
            this.gridMedicines.RowHeadersWidth = 51;
            this.gridMedicines.RowTemplate.Height = 24;
            this.gridMedicines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMedicines.Size = new System.Drawing.Size(560, 430);
            this.gridMedicines.TabIndex = 3;
            this.gridMedicines.SelectionChanged += new System.EventHandler(this.gridMedicines_SelectionChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnAddIngredient);
            this.panel1.Controls.Add(this.txtNewIngredient);
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.numReorder);
            this.panel1.Controls.Add(this.lblReorder);
            this.panel1.Controls.Add(this.chkShortage);
            this.panel1.Controls.Add(this.chkPrescription);
            this.panel1.Controls.Add(this.cmbForm);
            this.panel1.Controls.Add(this.lblForm);
            this.panel1.Controls.Add(this.txtStrength);
            this.panel1.Controls.Add(this.lblStrength);
            this.panel1.Controls.Add(this.cmbIngredient);
            this.panel1.Controls.Add(this.lblIngredient);
            this.panel1.Controls.Add(this.txtName);
            this.panel1.Controls.Add(this.lblName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(589, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(300, 558);
            this.panel1.TabIndex = 4;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(17, 25);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(60, 23);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(98, 18);
            this.txtName.MaximumSize = new System.Drawing.Size(100, 0);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 30);
            this.txtName.TabIndex = 1;
            // 
            // lblIngredient
            // 
            this.lblIngredient.AutoSize = true;
            this.lblIngredient.Location = new System.Drawing.Point(17, 86);
            this.lblIngredient.Name = "lblIngredient";
            this.lblIngredient.Size = new System.Drawing.Size(144, 23);
            this.lblIngredient.TabIndex = 2;
            this.lblIngredient.Text = "Active Ingredient:";
            // 
            // cmbIngredient
            // 
            this.cmbIngredient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIngredient.FormattingEnabled = true;
            this.cmbIngredient.Location = new System.Drawing.Point(167, 83);
            this.cmbIngredient.Name = "cmbIngredient";
            this.cmbIngredient.Size = new System.Drawing.Size(121, 31);
            this.cmbIngredient.TabIndex = 3;
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(17, 150);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(79, 23);
            this.lblStrength.TabIndex = 4;
            this.lblStrength.Text = "Strength:";
            // 
            // txtStrength
            // 
            this.txtStrength.Location = new System.Drawing.Point(108, 143);
            this.txtStrength.MaximumSize = new System.Drawing.Size(80, 0);
            this.txtStrength.Name = "txtStrength";
            this.txtStrength.Size = new System.Drawing.Size(53, 30);
            this.txtStrength.TabIndex = 5;
            // 
            // lblForm
            // 
            this.lblForm.AutoSize = true;
            this.lblForm.Location = new System.Drawing.Point(21, 215);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(53, 23);
            this.lblForm.TabIndex = 6;
            this.lblForm.Text = "Form:";
            // 
            // cmbForm
            // 
            this.cmbForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbForm.FormattingEnabled = true;
            this.cmbForm.Items.AddRange(new object[] {
            "Tablet",
            "Capsule",
            "Syrup",
            "Injection",
            "Inhaler",
            "Pen",
            "Cream",
            "Drops"});
            this.cmbForm.Location = new System.Drawing.Point(98, 207);
            this.cmbForm.Name = "cmbForm";
            this.cmbForm.Size = new System.Drawing.Size(121, 31);
            this.cmbForm.TabIndex = 7;
            // 
            // chkPrescription
            // 
            this.chkPrescription.AutoSize = true;
            this.chkPrescription.Location = new System.Drawing.Point(25, 273);
            this.chkPrescription.Name = "chkPrescription";
            this.chkPrescription.Size = new System.Drawing.Size(191, 27);
            this.chkPrescription.TabIndex = 8;
            this.chkPrescription.Text = "Prescription required";
            this.chkPrescription.UseVisualStyleBackColor = true;
            // 
            // chkShortage
            // 
            this.chkShortage.AutoSize = true;
            this.chkShortage.Location = new System.Drawing.Point(25, 316);
            this.chkShortage.Name = "chkShortage";
            this.chkShortage.Size = new System.Drawing.Size(193, 27);
            this.chkShortage.TabIndex = 9;
            this.chkShortage.Text = "Nationwide Shortage";
            this.chkShortage.UseVisualStyleBackColor = true;
            // 
            // lblReorder
            // 
            this.lblReorder.AutoSize = true;
            this.lblReorder.Location = new System.Drawing.Point(21, 365);
            this.lblReorder.Name = "lblReorder";
            this.lblReorder.Size = new System.Drawing.Size(117, 23);
            this.lblReorder.TabIndex = 10;
            this.lblReorder.Text = "Reorder Level:";
            // 
            // numReorder
            // 
            this.numReorder.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numReorder.Location = new System.Drawing.Point(151, 358);
            this.numReorder.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numReorder.Name = "numReorder";
            this.numReorder.Size = new System.Drawing.Size(120, 30);
            this.numReorder.TabIndex = 11;
            this.numReorder.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnAdd
            // 
            this.btnAdd.AutoSize = true;
            this.btnAdd.Location = new System.Drawing.Point(16, 406);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(51, 33);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSave
            // 
            this.btnSave.AutoSize = true;
            this.btnSave.Location = new System.Drawing.Point(79, 406);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(55, 33);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AutoSize = true;
            this.btnDelete.Location = new System.Drawing.Point(146, 406);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(69, 33);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.AutoSize = true;
            this.btnClear.Location = new System.Drawing.Point(227, 406);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(59, 33);
            this.btnClear.TabIndex = 15;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtNewIngredient
            // 
            this.txtNewIngredient.Location = new System.Drawing.Point(16, 479);
            this.txtNewIngredient.MaximumSize = new System.Drawing.Size(100, 0);
            this.txtNewIngredient.Name = "txtNewIngredient";
            this.txtNewIngredient.Size = new System.Drawing.Size(100, 30);
            this.txtNewIngredient.TabIndex = 16;
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.AutoSize = true;
            this.btnAddIngredient.Location = new System.Drawing.Point(146, 477);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(135, 33);
            this.btnAddIngredient.TabIndex = 17;
            this.btnAddIngredient.Text = "Add Ingredient";
            this.btnAddIngredient.UseVisualStyleBackColor = true;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // gridShortage
            // 
            this.gridShortage.AllowUserToAddRows = false;
            this.gridShortage.AllowUserToDeleteRows = false;
            this.gridShortage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridShortage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridShortage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridShortage.Location = new System.Drawing.Point(3, 3);
            this.gridShortage.MultiSelect = false;
            this.gridShortage.Name = "gridShortage";
            this.gridShortage.ReadOnly = true;
            this.gridShortage.RowHeadersVisible = false;
            this.gridShortage.RowHeadersWidth = 51;
            this.gridShortage.RowTemplate.Height = 24;
            this.gridShortage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridShortage.Size = new System.Drawing.Size(886, 558);
            this.gridShortage.TabIndex = 4;
            // 
            // CatalogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "CatalogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MedFind - Catalog";
            this.Load += new System.EventHandler(this.CatalogForm_Load);
            this.tabs.ResumeLayout(false);
            this.tabMedicines.ResumeLayout(false);
            this.tabMedicines.PerformLayout();
            this.tabShortage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMedicines)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridShortage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabMedicines;
        private System.Windows.Forms.TabPage tabShortage;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.DataGridView gridMedicines;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtStrength;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.ComboBox cmbIngredient;
        private System.Windows.Forms.Label lblIngredient;
        private System.Windows.Forms.ComboBox cmbForm;
        private System.Windows.Forms.Label lblForm;
        private System.Windows.Forms.NumericUpDown numReorder;
        private System.Windows.Forms.Label lblReorder;
        private System.Windows.Forms.CheckBox chkShortage;
        private System.Windows.Forms.CheckBox chkPrescription;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnAddIngredient;
        private System.Windows.Forms.TextBox txtNewIngredient;
        private System.Windows.Forms.DataGridView gridShortage;
    }
}
