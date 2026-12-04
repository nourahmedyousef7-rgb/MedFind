namespace MedFind
{
    partial class UsersForm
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
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.btnToggle = new System.Windows.Forms.Button();
            this.grpCreateAdmin = new System.Windows.Forms.GroupBox();
            this.lblNewUsername = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewUsername = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.btnCreateAdmin = new System.Windows.Forms.Button();
            this.lblConfirm = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            this.grpCreateAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(98, 73);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(89, 23);
            this.lblRole.TabIndex = 0;
            this.lblRole.Text = "Show role:";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(193, 70);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(121, 31);
            this.cmbRole.TabIndex = 1;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            // 
            // gridUsers
            // 
            this.gridUsers.AllowUserToAddRows = false;
            this.gridUsers.AllowUserToDeleteRows = false;
            this.gridUsers.AllowUserToResizeRows = false;
            this.gridUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUsers.Location = new System.Drawing.Point(22, 250);
            this.gridUsers.MultiSelect = false;
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.ReadOnly = true;
            this.gridUsers.RowHeadersVisible = false;
            this.gridUsers.RowHeadersWidth = 51;
            this.gridUsers.RowTemplate.Height = 24;
            this.gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsers.Size = new System.Drawing.Size(840, 325);
            this.gridUsers.TabIndex = 2;
            this.gridUsers.SelectionChanged += new System.EventHandler(this.gridUsers_SelectionChanged);
            // 
            // btnToggle
            // 
            this.btnToggle.AutoSize = true;
            this.btnToggle.Location = new System.Drawing.Point(193, 125);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(100, 33);
            this.btnToggle.TabIndex = 3;
            this.btnToggle.Text = "Deactivate";
            this.btnToggle.UseVisualStyleBackColor = true;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            // 
            // grpCreateAdmin
            // 
            this.grpCreateAdmin.Controls.Add(this.lblConfirm);
            this.grpCreateAdmin.Controls.Add(this.btnCreateAdmin);
            this.grpCreateAdmin.Controls.Add(this.txtConfirm);
            this.grpCreateAdmin.Controls.Add(this.txtNewPassword);
            this.grpCreateAdmin.Controls.Add(this.txtNewUsername);
            this.grpCreateAdmin.Controls.Add(this.lblNewPassword);
            this.grpCreateAdmin.Controls.Add(this.lblNewUsername);
            this.grpCreateAdmin.Location = new System.Drawing.Point(417, 50);
            this.grpCreateAdmin.Name = "grpCreateAdmin";
            this.grpCreateAdmin.Size = new System.Drawing.Size(445, 168);
            this.grpCreateAdmin.TabIndex = 4;
            this.grpCreateAdmin.TabStop = false;
            this.grpCreateAdmin.Text = "Create a new admin";
            // 
            // lblNewUsername
            // 
            this.lblNewUsername.AutoSize = true;
            this.lblNewUsername.Location = new System.Drawing.Point(3, 26);
            this.lblNewUsername.Name = "lblNewUsername";
            this.lblNewUsername.Size = new System.Drawing.Size(91, 23);
            this.lblNewUsername.TabIndex = 0;
            this.lblNewUsername.Text = "Username:";
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Location = new System.Drawing.Point(6, 85);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(84, 23);
            this.lblNewPassword.TabIndex = 1;
            this.lblNewPassword.Text = "Password:";
            // 
            // txtNewUsername
            // 
            this.txtNewUsername.Location = new System.Drawing.Point(100, 26);
            this.txtNewUsername.Name = "txtNewUsername";
            this.txtNewUsername.Size = new System.Drawing.Size(149, 30);
            this.txtNewUsername.TabIndex = 2;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Location = new System.Drawing.Point(100, 78);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(149, 30);
            this.txtNewPassword.TabIndex = 3;
            // 
            // txtConfirm
            // 
            this.txtConfirm.Location = new System.Drawing.Point(100, 132);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(149, 30);
            this.txtConfirm.TabIndex = 4;
            // 
            // btnCreateAdmin
            // 
            this.btnCreateAdmin.AutoSize = true;
            this.btnCreateAdmin.Location = new System.Drawing.Point(304, 75);
            this.btnCreateAdmin.Name = "btnCreateAdmin";
            this.btnCreateAdmin.Size = new System.Drawing.Size(125, 33);
            this.btnCreateAdmin.TabIndex = 5;
            this.btnCreateAdmin.Text = "Create Admin";
            this.btnCreateAdmin.UseVisualStyleBackColor = true;
            this.btnCreateAdmin.Click += new System.EventHandler(this.btnCreateAdmin_Click);
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(6, 135);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(75, 23);
            this.lblConfirm.TabIndex = 8;
            this.lblConfirm.Text = "Confirm:";
            // 
            // UsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.grpCreateAdmin);
            this.Controls.Add(this.btnToggle);
            this.Controls.Add(this.gridUsers);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "UsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MedFind - Users";
            this.Load += new System.EventHandler(this.UsersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            this.grpCreateAdmin.ResumeLayout(false);
            this.grpCreateAdmin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.GroupBox grpCreateAdmin;
        private System.Windows.Forms.Label lblNewUsername;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtNewUsername;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.Button btnCreateAdmin;
        private System.Windows.Forms.TextBox txtConfirm;
    }
}
