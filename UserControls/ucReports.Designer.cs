namespace hotelReservation.UserControls
{
    partial class ucReports
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.lblReportType = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();

            this.grpReport = new System.Windows.Forms.GroupBox();
            this.dgvReport = new System.Windows.Forms.DataGridView();

            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblStaysCap = new System.Windows.Forms.Label();
            this.lblStaysValue = new System.Windows.Forms.Label();
            this.lblNightsCap = new System.Windows.Forms.Label();
            this.lblNightsValue = new System.Windows.Forms.Label();
            this.lblRevenueCap = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.lblAverageCap = new System.Windows.Forms.Label();
            this.lblAverageValue = new System.Windows.Forms.Label();
            this.lblSummaryNote = new System.Windows.Forms.Label();

            this.btnExport = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.grpFilters.SuspendLayout();
            this.grpReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.grpSummary.SuspendLayout();
            this.SuspendLayout();

            // 
            // ucReports
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "ucReports";
            this.Size = new System.Drawing.Size(900, 600);

            // 
            // Header
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.pnlHeader.Location = new System.Drawing.Point(20, 20);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(860, 90);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Reports and Analytics";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 230, 220);
            this.lblSubtitle.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Review revenue and stay activity by period, then export to CSV";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // 
            // Report Settings
            // 
            this.grpFilters.BackColor = System.Drawing.Color.White;
            this.grpFilters.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpFilters.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpFilters.Location = new System.Drawing.Point(20, 130);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(860, 80);
            this.grpFilters.Text = "Report Settings";

            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReportType.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblReportType.Location = new System.Drawing.Point(15, 36);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Text = "Report:";

            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbReportType.Items.AddRange(new object[] {
            "Revenue by Room Type",
            "Revenue by Day",
            "Stays by Status"});
            this.cmbReportType.Location = new System.Drawing.Point(75, 33);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(220, 23);
            this.cmbReportType.SelectedIndex = 0;

            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblFrom.Location = new System.Drawing.Point(320, 36);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "From:";

            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(370, 33);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(150, 23);

            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblTo.Location = new System.Drawing.Point(540, 36);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "To:";

            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(580, 33);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(150, 23);

            this.grpFilters.Controls.Add(this.lblReportType);
            this.grpFilters.Controls.Add(this.cmbReportType);
            this.grpFilters.Controls.Add(this.lblFrom);
            this.grpFilters.Controls.Add(this.dtpFrom);
            this.grpFilters.Controls.Add(this.lblTo);
            this.grpFilters.Controls.Add(this.dtpTo);

            // 
            // Report Results
            // 
            this.grpReport.BackColor = System.Drawing.Color.White;
            this.grpReport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpReport.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpReport.Location = new System.Drawing.Point(20, 220);
            this.grpReport.Name = "grpReport";
            this.grpReport.Size = new System.Drawing.Size(560, 260);
            this.grpReport.Text = "Report Results";

            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReport.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReport.ColumnHeadersHeight = 30;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReport.EnableHeadersVisualStyles = false;
            this.dgvReport.GridColor = System.Drawing.Color.FromArgb(225, 225, 220);
            this.dgvReport.Location = new System.Drawing.Point(15, 30);
            this.dgvReport.MultiSelect = false;
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.RowTemplate.Height = 26;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(530, 215);
            this.dgvReport.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReport.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.dgvReport.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvReport.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvReport.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvReport.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dgvReport.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.dgvReport.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.dgvReport.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvReport.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 246, 242);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();

            this.grpReport.Controls.Add(this.dgvReport);

            // 
            // Summary
            // 
            this.grpSummary.BackColor = System.Drawing.Color.White;
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpSummary.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.grpSummary.Location = new System.Drawing.Point(595, 220);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(285, 260);
            this.grpSummary.Text = "Summary";

            this.lblPeriod.AutoSize = false;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.ForeColor = System.Drawing.Color.FromArgb(45, 55, 50);
            this.lblPeriod.Location = new System.Drawing.Point(15, 36);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(255, 20);
            this.lblPeriod.Text = "Period:";
            this.lblPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStaysCap.AutoSize = false;
            this.lblStaysCap.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblStaysCap.Location = new System.Drawing.Point(15, 76);
            this.lblStaysCap.Name = "lblStaysCap";
            this.lblStaysCap.Size = new System.Drawing.Size(150, 20);
            this.lblStaysCap.Text = "Total Stays";
            this.lblStaysCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStaysValue.AutoSize = false;
            this.lblStaysValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStaysValue.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.lblStaysValue.Location = new System.Drawing.Point(165, 74);
            this.lblStaysValue.Name = "lblStaysValue";
            this.lblStaysValue.Size = new System.Drawing.Size(105, 24);
            this.lblStaysValue.Text = "0";
            this.lblStaysValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblNightsCap.AutoSize = false;
            this.lblNightsCap.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblNightsCap.Location = new System.Drawing.Point(15, 112);
            this.lblNightsCap.Name = "lblNightsCap";
            this.lblNightsCap.Size = new System.Drawing.Size(150, 20);
            this.lblNightsCap.Text = "Room-Nights";
            this.lblNightsCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblNightsValue.AutoSize = false;
            this.lblNightsValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNightsValue.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.lblNightsValue.Location = new System.Drawing.Point(165, 110);
            this.lblNightsValue.Name = "lblNightsValue";
            this.lblNightsValue.Size = new System.Drawing.Size(105, 24);
            this.lblNightsValue.Text = "0";
            this.lblNightsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblRevenueCap.AutoSize = false;
            this.lblRevenueCap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRevenueCap.ForeColor = System.Drawing.Color.FromArgb(196, 156, 84);
            this.lblRevenueCap.Location = new System.Drawing.Point(15, 148);
            this.lblRevenueCap.Name = "lblRevenueCap";
            this.lblRevenueCap.Size = new System.Drawing.Size(150, 20);
            this.lblRevenueCap.Text = "Total Revenue";
            this.lblRevenueCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblRevenueValue.AutoSize = false;
            this.lblRevenueValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevenueValue.ForeColor = System.Drawing.Color.FromArgb(196, 156, 84);
            this.lblRevenueValue.Location = new System.Drawing.Point(165, 146);
            this.lblRevenueValue.Name = "lblRevenueValue";
            this.lblRevenueValue.Size = new System.Drawing.Size(105, 28);
            this.lblRevenueValue.Text = "\u20B10.00";
            this.lblRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblAverageCap.AutoSize = false;
            this.lblAverageCap.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblAverageCap.Location = new System.Drawing.Point(15, 184);
            this.lblAverageCap.Name = "lblAverageCap";
            this.lblAverageCap.Size = new System.Drawing.Size(150, 20);
            this.lblAverageCap.Text = "Average per Stay";
            this.lblAverageCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblAverageValue.AutoSize = false;
            this.lblAverageValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverageValue.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.lblAverageValue.Location = new System.Drawing.Point(165, 182);
            this.lblAverageValue.Name = "lblAverageValue";
            this.lblAverageValue.Size = new System.Drawing.Size(105, 24);
            this.lblAverageValue.Text = "\u20B10.00";
            this.lblAverageValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblSummaryNote.AutoSize = false;
            this.lblSummaryNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSummaryNote.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblSummaryNote.Location = new System.Drawing.Point(15, 220);
            this.lblSummaryNote.Name = "lblSummaryNote";
            this.lblSummaryNote.Size = new System.Drawing.Size(255, 32);
            this.lblSummaryNote.Text = "Stays are counted by check-out date. In-house stays show charges to date.";

            this.grpSummary.Controls.Add(this.lblPeriod);
            this.grpSummary.Controls.Add(this.lblStaysCap);
            this.grpSummary.Controls.Add(this.lblStaysValue);
            this.grpSummary.Controls.Add(this.lblNightsCap);
            this.grpSummary.Controls.Add(this.lblNightsValue);
            this.grpSummary.Controls.Add(this.lblRevenueCap);
            this.grpSummary.Controls.Add(this.lblRevenueValue);
            this.grpSummary.Controls.Add(this.lblAverageCap);
            this.grpSummary.Controls.Add(this.lblAverageValue);
            this.grpSummary.Controls.Add(this.lblSummaryNote);

            // 
            // Export Button
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(235, 232, 224);
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(30, 57, 50);
            this.btnExport.Location = new System.Drawing.Point(670, 500);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 40);
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // 
            // Generate Button
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(0, 98, 65);
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(780, 500);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(100, 40);
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // 
            // Add controls to UserControl
            // 
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.grpReport);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnGenerate);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            this.grpReport.ResumeLayout(false);
            this.grpReport.PerformLayout();
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;

        private System.Windows.Forms.GroupBox grpReport;
        private System.Windows.Forms.DataGridView dgvReport;

        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblStaysCap;
        private System.Windows.Forms.Label lblStaysValue;
        private System.Windows.Forms.Label lblNightsCap;
        private System.Windows.Forms.Label lblNightsValue;
        private System.Windows.Forms.Label lblRevenueCap;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Label lblAverageCap;
        private System.Windows.Forms.Label lblAverageValue;
        private System.Windows.Forms.Label lblSummaryNote;

        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnGenerate;
    }
}