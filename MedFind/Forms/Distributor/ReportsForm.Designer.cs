namespace MedFind
{
    partial class ReportsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea17 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend17 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series17 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea18 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend18 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series18 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea19 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend19 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series19 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea20 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend20 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series20 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabR1 = new System.Windows.Forms.TabPage();
            this.dgvR1 = new System.Windows.Forms.DataGridView();
            this.chartR1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabR3 = new System.Windows.Forms.TabPage();
            this.tabR4 = new System.Windows.Forms.TabPage();
            this.tabR5 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.chartR3 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvR3 = new System.Windows.Forms.DataGridView();
            this.dgvR4 = new System.Windows.Forms.DataGridView();
            this.dgvR5 = new System.Windows.Forms.DataGridView();
            this.chartR4 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartR5 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cboOverview = new System.Windows.Forms.ComboBox();
            this.tabReports.SuspendLayout();
            this.tabR1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartR1)).BeginInit();
            this.tabR3.SuspendLayout();
            this.tabR4.SuspendLayout();
            this.tabR5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartR3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartR4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartR5)).BeginInit();
            this.SuspendLayout();
            // 
            // tabReports
            // 
            this.tabReports.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabReports.Controls.Add(this.tabR1);
            this.tabReports.Controls.Add(this.tabR3);
            this.tabReports.Controls.Add(this.tabR4);
            this.tabReports.Controls.Add(this.tabR5);
            this.tabReports.Location = new System.Drawing.Point(2, 40);
            this.tabReports.Name = "tabReports";
            this.tabReports.SelectedIndex = 0;
            this.tabReports.Size = new System.Drawing.Size(877, 548);
            this.tabReports.TabIndex = 0;
            // 
            // tabR1
            // 
            this.tabR1.Controls.Add(this.dgvR1);
            this.tabR1.Controls.Add(this.chartR1);
            this.tabR1.Location = new System.Drawing.Point(4, 37);
            this.tabR1.Name = "tabR1";
            this.tabR1.Padding = new System.Windows.Forms.Padding(3);
            this.tabR1.Size = new System.Drawing.Size(869, 507);
            this.tabR1.TabIndex = 0;
            this.tabR1.Text = "R1 Out of stock";
            this.tabR1.UseVisualStyleBackColor = true;
            // 
            // dgvR1
            // 
            this.dgvR1.AllowUserToAddRows = false;
            this.dgvR1.AllowUserToDeleteRows = false;
            this.dgvR1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvR1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvR1.Location = new System.Drawing.Point(445, 94);
            this.dgvR1.MultiSelect = false;
            this.dgvR1.Name = "dgvR1";
            this.dgvR1.ReadOnly = true;
            this.dgvR1.RowHeadersVisible = false;
            this.dgvR1.RowHeadersWidth = 62;
            this.dgvR1.RowTemplate.Height = 28;
            this.dgvR1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvR1.Size = new System.Drawing.Size(418, 348);
            this.dgvR1.TabIndex = 1;
            // 
            // chartR1
            // 
            chartArea17.Name = "ChartArea1";
            this.chartR1.ChartAreas.Add(chartArea17);
            legend17.Name = "Legend1";
            this.chartR1.Legends.Add(legend17);
            this.chartR1.Location = new System.Drawing.Point(40, 83);
            this.chartR1.Name = "chartR1";
            series17.ChartArea = "ChartArea1";
            series17.Legend = "Legend1";
            series17.Name = "Series1";
            this.chartR1.Series.Add(series17);
            this.chartR1.Size = new System.Drawing.Size(377, 382);
            this.chartR1.TabIndex = 0;
            this.chartR1.Text = "chart1";
            this.chartR1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // tabR3
            // 
            this.tabR3.Controls.Add(this.dgvR3);
            this.tabR3.Controls.Add(this.chartR3);
            this.tabR3.Location = new System.Drawing.Point(4, 37);
            this.tabR3.Name = "tabR3";
            this.tabR3.Padding = new System.Windows.Forms.Padding(3);
            this.tabR3.Size = new System.Drawing.Size(869, 507);
            this.tabR3.TabIndex = 1;
            this.tabR3.Text = "R3 Reservation completion";
            this.tabR3.UseVisualStyleBackColor = true;
            // 
            // tabR4
            // 
            this.tabR4.Controls.Add(this.chartR4);
            this.tabR4.Controls.Add(this.dgvR4);
            this.tabR4.Location = new System.Drawing.Point(4, 37);
            this.tabR4.Name = "tabR4";
            this.tabR4.Size = new System.Drawing.Size(869, 507);
            this.tabR4.TabIndex = 2;
            this.tabR4.Text = "R4 On-time delivery";
            this.tabR4.UseVisualStyleBackColor = true;
            // 
            // tabR5
            // 
            this.tabR5.Controls.Add(this.cboOverview);
            this.tabR5.Controls.Add(this.chartR5);
            this.tabR5.Controls.Add(this.dgvR5);
            this.tabR5.Location = new System.Drawing.Point(4, 37);
            this.tabR5.Name = "tabR5";
            this.tabR5.Size = new System.Drawing.Size(869, 507);
            this.tabR5.TabIndex = 3;
            this.tabR5.Text = "R5 System overview";
            this.tabR5.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 9);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label1.Size = new System.Drawing.Size(79, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "Reports";
            // 
            // chartR3
            // 
            chartArea18.Name = "ChartArea1";
            this.chartR3.ChartAreas.Add(chartArea18);
            legend18.Name = "Legend1";
            this.chartR3.Legends.Add(legend18);
            this.chartR3.Location = new System.Drawing.Point(29, 23);
            this.chartR3.Name = "chartR3";
            series18.ChartArea = "ChartArea1";
            series18.Legend = "Legend1";
            series18.Name = "Series1";
            this.chartR3.Series.Add(series18);
            this.chartR3.Size = new System.Drawing.Size(405, 422);
            this.chartR3.TabIndex = 0;
            this.chartR3.Text = "chart1";
            // 
            // dgvR3
            // 
            this.dgvR3.AllowUserToAddRows = false;
            this.dgvR3.AllowUserToDeleteRows = false;
            this.dgvR3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvR3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvR3.Location = new System.Drawing.Point(430, 51);
            this.dgvR3.MultiSelect = false;
            this.dgvR3.Name = "dgvR3";
            this.dgvR3.ReadOnly = true;
            this.dgvR3.RowHeadersVisible = false;
            this.dgvR3.RowHeadersWidth = 62;
            this.dgvR3.RowTemplate.Height = 28;
            this.dgvR3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvR3.Size = new System.Drawing.Size(407, 332);
            this.dgvR3.TabIndex = 1;
            // 
            // dgvR4
            // 
            this.dgvR4.AllowUserToAddRows = false;
            this.dgvR4.AllowUserToDeleteRows = false;
            this.dgvR4.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvR4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvR4.Location = new System.Drawing.Point(454, 41);
            this.dgvR4.MultiSelect = false;
            this.dgvR4.Name = "dgvR4";
            this.dgvR4.ReadOnly = true;
            this.dgvR4.RowHeadersVisible = false;
            this.dgvR4.RowHeadersWidth = 62;
            this.dgvR4.RowTemplate.Height = 28;
            this.dgvR4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvR4.Size = new System.Drawing.Size(386, 418);
            this.dgvR4.TabIndex = 0;
            // 
            // dgvR5
            // 
            this.dgvR5.AllowUserToAddRows = false;
            this.dgvR5.AllowUserToDeleteRows = false;
            this.dgvR5.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvR5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvR5.Location = new System.Drawing.Point(443, 36);
            this.dgvR5.MultiSelect = false;
            this.dgvR5.Name = "dgvR5";
            this.dgvR5.ReadOnly = true;
            this.dgvR5.RowHeadersVisible = false;
            this.dgvR5.RowHeadersWidth = 62;
            this.dgvR5.RowTemplate.Height = 28;
            this.dgvR5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvR5.Size = new System.Drawing.Size(409, 447);
            this.dgvR5.TabIndex = 0;
            // 
            // chartR4
            // 
            chartArea19.Name = "ChartArea1";
            this.chartR4.ChartAreas.Add(chartArea19);
            legend19.Name = "Legend1";
            this.chartR4.Legends.Add(legend19);
            this.chartR4.Location = new System.Drawing.Point(29, 41);
            this.chartR4.Name = "chartR4";
            series19.ChartArea = "ChartArea1";
            series19.Legend = "Legend1";
            series19.Name = "Series1";
            this.chartR4.Series.Add(series19);
            this.chartR4.Size = new System.Drawing.Size(390, 418);
            this.chartR4.TabIndex = 1;
            this.chartR4.Text = "chart1";
            // 
            // chartR5
            // 
            chartArea20.Name = "ChartArea1";
            this.chartR5.ChartAreas.Add(chartArea20);
            legend20.Name = "Legend1";
            this.chartR5.Legends.Add(legend20);
            this.chartR5.Location = new System.Drawing.Point(18, 128);
            this.chartR5.Name = "chartR5";
            series20.ChartArea = "ChartArea1";
            series20.Legend = "Legend1";
            series20.Name = "Series1";
            this.chartR5.Series.Add(series20);
            this.chartR5.Size = new System.Drawing.Size(394, 355);
            this.chartR5.TabIndex = 1;
            this.chartR5.Text = "chart1";
            // 
            // cboOverview
            // 
            this.cboOverview.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOverview.FormattingEnabled = true;
            this.cboOverview.Items.AddRange(new object[] {
            "Users per role",
            "Pharmacies per area",
            "Reservations per month"});
            this.cboOverview.Location = new System.Drawing.Point(18, 77);
            this.cboOverview.Name = "cboOverview";
            this.cboOverview.Size = new System.Drawing.Size(394, 36);
            this.cboOverview.TabIndex = 2;
            this.cboOverview.SelectedIndexChanged += new System.EventHandler(this.cboOverview_SelectedIndexChanged);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabReports);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MedFind - Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.tabReports.ResumeLayout(false);
            this.tabR1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvR1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartR1)).EndInit();
            this.tabR3.ResumeLayout(false);
            this.tabR4.ResumeLayout(false);
            this.tabR5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartR3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartR4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartR5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabR1;
        private System.Windows.Forms.TabPage tabR3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabR4;
        private System.Windows.Forms.TabPage tabR5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartR1;
        private System.Windows.Forms.DataGridView dgvR1;
        private System.Windows.Forms.DataGridView dgvR3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartR3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartR4;
        private System.Windows.Forms.DataGridView dgvR4;
        private System.Windows.Forms.ComboBox cboOverview;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartR5;
        private System.Windows.Forms.DataGridView dgvR5;
    }
}
