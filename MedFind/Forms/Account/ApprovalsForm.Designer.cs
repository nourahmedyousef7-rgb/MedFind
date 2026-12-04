namespace MedFind
{
    partial class ApprovalsForm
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
            this.tabPharmacies = new System.Windows.Forms.TabPage();
            this.tabPharmacists = new System.Windows.Forms.TabPage();
            this.tabDistributors = new System.Windows.Forms.TabPage();
            this.gridPharmacies = new System.Windows.Forms.DataGridView();
            this.gridPharmacists = new System.Windows.Forms.DataGridView();
            this.gridDistributors = new System.Windows.Forms.DataGridView();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.tabs.SuspendLayout();
            this.tabPharmacies.SuspendLayout();
            this.tabPharmacists.SuspendLayout();
            this.tabDistributors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPharmacies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPharmacists)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDistributors)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tabs.Controls.Add(this.tabPharmacies);
            this.tabs.Controls.Add(this.tabPharmacists);
            this.tabs.Controls.Add(this.tabDistributors);
            this.tabs.Location = new System.Drawing.Point(0, 34);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(900, 571);
            this.tabs.TabIndex = 0;
            // 
            // tabPharmacies
            // 
            this.tabPharmacies.Controls.Add(this.gridPharmacies);
            this.tabPharmacies.Location = new System.Drawing.Point(4, 32);
            this.tabPharmacies.Name = "tabPharmacies";
            this.tabPharmacies.Padding = new System.Windows.Forms.Padding(3);
            this.tabPharmacies.Size = new System.Drawing.Size(892, 535);
            this.tabPharmacies.TabIndex = 0;
            this.tabPharmacies.Text = "Pharmacies";
            this.tabPharmacies.UseVisualStyleBackColor = true;
            // 
            // tabPharmacists
            // 
            this.tabPharmacists.Controls.Add(this.gridPharmacists);
            this.tabPharmacists.Location = new System.Drawing.Point(4, 32);
            this.tabPharmacists.Name = "tabPharmacists";
            this.tabPharmacists.Padding = new System.Windows.Forms.Padding(3);
            this.tabPharmacists.Size = new System.Drawing.Size(892, 535);
            this.tabPharmacists.TabIndex = 1;
            this.tabPharmacists.Text = "Pharmacists";
            this.tabPharmacists.UseVisualStyleBackColor = true;
            // 
            // tabDistributors
            // 
            this.tabDistributors.Controls.Add(this.gridDistributors);
            this.tabDistributors.Location = new System.Drawing.Point(4, 32);
            this.tabDistributors.Name = "tabDistributors";
            this.tabDistributors.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tabDistributors.Size = new System.Drawing.Size(892, 535);
            this.tabDistributors.TabIndex = 2;
            this.tabDistributors.Text = "Distributors";
            this.tabDistributors.UseVisualStyleBackColor = true;
            // 
            // gridPharmacies
            // 
            this.gridPharmacies.AllowUserToAddRows = false;
            this.gridPharmacies.AllowUserToDeleteRows = false;
            this.gridPharmacies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPharmacies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPharmacies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPharmacies.Location = new System.Drawing.Point(3, 3);
            this.gridPharmacies.MultiSelect = false;
            this.gridPharmacies.Name = "gridPharmacies";
            this.gridPharmacies.ReadOnly = true;
            this.gridPharmacies.RowHeadersVisible = false;
            this.gridPharmacies.RowHeadersWidth = 51;
            this.gridPharmacies.RowTemplate.Height = 24;
            this.gridPharmacies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPharmacies.Size = new System.Drawing.Size(886, 529);
            this.gridPharmacies.TabIndex = 4;
            // 
            // gridPharmacists
            // 
            this.gridPharmacists.AllowUserToAddRows = false;
            this.gridPharmacists.AllowUserToDeleteRows = false;
            this.gridPharmacists.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPharmacists.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPharmacists.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPharmacists.Location = new System.Drawing.Point(3, 3);
            this.gridPharmacists.MultiSelect = false;
            this.gridPharmacists.Name = "gridPharmacists";
            this.gridPharmacists.ReadOnly = true;
            this.gridPharmacists.RowHeadersVisible = false;
            this.gridPharmacists.RowHeadersWidth = 51;
            this.gridPharmacists.RowTemplate.Height = 24;
            this.gridPharmacists.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPharmacists.Size = new System.Drawing.Size(886, 529);
            this.gridPharmacists.TabIndex = 4;
            // 
            // gridDistributors
            // 
            this.gridDistributors.AllowUserToAddRows = false;
            this.gridDistributors.AllowUserToDeleteRows = false;
            this.gridDistributors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDistributors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDistributors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDistributors.Location = new System.Drawing.Point(0, 0);
            this.gridDistributors.MultiSelect = false;
            this.gridDistributors.Name = "gridDistributors";
            this.gridDistributors.ReadOnly = true;
            this.gridDistributors.RowHeadersVisible = false;
            this.gridDistributors.RowHeadersWidth = 51;
            this.gridDistributors.RowTemplate.Height = 24;
            this.gridDistributors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDistributors.Size = new System.Drawing.Size(892, 535);
            this.gridDistributors.TabIndex = 4;
            // 
            // btnApprove
            // 
            this.btnApprove.AutoSize = true;
            this.btnApprove.Location = new System.Drawing.Point(560, 12);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(84, 33);
            this.btnApprove.TabIndex = 1;
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = true;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.AutoSize = true;
            this.btnReject.Location = new System.Drawing.Point(682, 12);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(81, 33);
            this.btnReject.TabIndex = 2;
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = true;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // ApprovalsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ApprovalsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MedFind - Approvals";
            this.Load += new System.EventHandler(this.ApprovalsForm_Load);
            this.tabs.ResumeLayout(false);
            this.tabPharmacies.ResumeLayout(false);
            this.tabPharmacists.ResumeLayout(false);
            this.tabDistributors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridPharmacies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPharmacists)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDistributors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabPharmacies;
        private System.Windows.Forms.TabPage tabPharmacists;
        private System.Windows.Forms.TabPage tabDistributors;
        private System.Windows.Forms.DataGridView gridPharmacies;
        private System.Windows.Forms.DataGridView gridPharmacists;
        private System.Windows.Forms.DataGridView gridDistributors;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
    }
}
