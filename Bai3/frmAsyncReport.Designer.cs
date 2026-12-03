namespace Bai3_SupermarketMDI.Forms
{
    partial class frmAsyncReport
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnLoadRevenueReport = new System.Windows.Forms.Button();
            this.lblReportStatus = new System.Windows.Forms.Label();
            this.dgvRevenue = new System.Windows.Forms.DataGridView();
            this.grpSyncLog = new System.Windows.Forms.GroupBox();
            this.lstSyncLog = new System.Windows.Forms.ListBox();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).BeginInit();
            this.grpSyncLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblReportStatus);
            this.pnlTop.Controls.Add(this.btnLoadRevenueReport);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 56);
            // 
            // btnLoadRevenueReport
            // 
            this.btnLoadRevenueReport.BackColor = System.Drawing.Color.SeaGreen;
            this.btnLoadRevenueReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadRevenueReport.ForeColor = System.Drawing.Color.White;
            this.btnLoadRevenueReport.Location = new System.Drawing.Point(16, 12);
            this.btnLoadRevenueReport.Name = "btnLoadRevenueReport";
            this.btnLoadRevenueReport.Size = new System.Drawing.Size(210, 32);
            this.btnLoadRevenueReport.Text = "Tải Báo Cáo Doanh Thu";
            this.btnLoadRevenueReport.UseVisualStyleBackColor = false;
            this.btnLoadRevenueReport.Click += new System.EventHandler(this.btnLoadRevenueReport_Click);
            // 
            // lblReportStatus
            // 
            this.lblReportStatus.AutoSize = true;
            this.lblReportStatus.Location = new System.Drawing.Point(242, 20);
            this.lblReportStatus.Name = "lblReportStatus";
            this.lblReportStatus.Text = "Sẵn sàng truy xuất báo cáo bất đồng bộ.";
            // 
            // dgvRevenue
            // 
            this.dgvRevenue.AllowUserToAddRows = false;
            this.dgvRevenue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRevenue.Location = new System.Drawing.Point(0, 56);
            this.dgvRevenue.Name = "dgvRevenue";
            this.dgvRevenue.ReadOnly = true;
            this.dgvRevenue.Size = new System.Drawing.Size(900, 274);
            // 
            // grpSyncLog
            // 
            this.grpSyncLog.Controls.Add(this.lstSyncLog);
            this.grpSyncLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpSyncLog.Location = new System.Drawing.Point(0, 330);
            this.grpSyncLog.Name = "grpSyncLog";
            this.grpSyncLog.Size = new System.Drawing.Size(900, 170);
            this.grpSyncLog.Text = "Nhật ký đồng bộ thời gian thực (Background Thread -> Cross-Thread Safe)";
            // 
            // lstSyncLog
            // 
            this.lstSyncLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSyncLog.FormattingEnabled = true;
            this.lstSyncLog.Location = new System.Drawing.Point(3, 19);
            this.lstSyncLog.Name = "lstSyncLog";
            this.lstSyncLog.Size = new System.Drawing.Size(894, 148);
            // 
            // frmAsyncReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvRevenue);
            this.Controls.Add(this.grpSyncLog);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmAsyncReport";
            this.Text = "Báo cáo Thống kê Doanh thu & Đồng bộ Dữ liệu";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).EndInit();
            this.grpSyncLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnLoadRevenueReport;
        private System.Windows.Forms.Label lblReportStatus;
        private System.Windows.Forms.DataGridView dgvRevenue;
        private System.Windows.Forms.GroupBox grpSyncLog;
        private System.Windows.Forms.ListBox lstSyncLog;
    }
}
