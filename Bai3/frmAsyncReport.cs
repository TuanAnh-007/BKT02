using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3_SupermarketMDI.Forms
{
    public partial class frmAsyncReport : Form
    {
        private sealed class RevenueRow
        {
            public string Branch { get; set; } = string.Empty;
            public int OrdersCount { get; set; }
            public decimal GrossRevenue { get; set; }
            public decimal NetProfit { get; set; }
        }

        private bool _isLoadingReport = false;

        public frmAsyncReport()
        {
            InitializeComponent();
        }

        private async void btnLoadRevenueReport_Click(object sender, EventArgs e)
        {
            if (_isLoadingReport) return;

            _isLoadingReport = true;
            btnLoadRevenueReport.Enabled = false;
            lblReportStatus.Text = "Đang xử lý báo cáo doanh thu nặng trên thread phụ...";

            frmMain? parentMain = this.MdiParent as frmMain;
            parentMain?.SetProgressState(true, 15, 100);

            try
            {
                var reportData = await Task.Run(() => ComputeHeavyRevenueReport(parentMain));

                dgvRevenue.DataSource = reportData;
                if (dgvRevenue.Columns[nameof(RevenueRow.GrossRevenue)] != null)
                {
                    dgvRevenue.Columns[nameof(RevenueRow.GrossRevenue)].DefaultCellStyle.Format = "N0";
                }
                if (dgvRevenue.Columns[nameof(RevenueRow.NetProfit)] != null)
                {
                    dgvRevenue.Columns[nameof(RevenueRow.NetProfit)].DefaultCellStyle.Format = "N0";
                }

                parentMain?.SetProgressState(true, 100, 100);
                lblReportStatus.Text = $"Hoàn tất tải báo cáo lúc {DateTime.Now:HH:mm:ss}. Giao diện vẫn phản hồi mượt mà!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblReportStatus.Text = "Đã xảy ra lỗi khi tải báo cáo.";
            }
            finally
            {
                await Task.Delay(400);
                parentMain?.SetProgressState(false, 0, 100);
                btnLoadRevenueReport.Enabled = true;
                _isLoadingReport = false;
            }
        }

        private List<RevenueRow> ComputeHeavyRevenueReport(frmMain? parentMain)
        {
            string[] branches =
            {
                "Siêu thị Cầu Giấy",
                "Siêu thị Bắc Từ Liêm",
                "Siêu thị Hoàng Mai",
                "Siêu thị Đống Đa",
                "Siêu thị Thanh Xuân"
            };

            var rows = new List<RevenueRow>();
            int totalSteps = 40;

            for (int step = 1; step <= totalSteps; step++)
            {
                // Mô phỏng tác vụ tính toán nặng trên background thread (tổng thời gian ~4 giây)
                double acc = 0;
                for (int i = 0; i < 650_000; i++)
                {
                    acc += Math.Sqrt((i % 97) + 1) * 1.0001;
                }

                Thread.Sleep(100);

                int progress = 15 + (int)((step / (double)totalSteps) * 85);
                parentMain?.SetProgressState(true, progress, 100);
            }

            var rng = new Random(2026);
            foreach (var branch in branches)
            {
                int orders = rng.Next(420, 1250);
                decimal gross = orders * rng.Next(185_000, 340_000);
                decimal net = Math.Round(gross * 0.24m, 0);

                rows.Add(new RevenueRow
                {
                    Branch = branch,
                    OrdersCount = orders,
                    GrossRevenue = gross,
                    NetProfit = net
                });
            }

            return rows;
        }

        public void AppendLiveSyncLogSafe(string message, int newOrders, decimal usdRate)
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.Invoke(() => AppendLiveSyncLogSafe(message, newOrders, usdRate));
                return;
            }

            string entry = $"{message} (Đơn: {newOrders}, Tỷ giá: {usdRate:N0})";
            lstSyncLog.Items.Insert(0, entry);
            if (lstSyncLog.Items.Count > 100)
            {
                lstSyncLog.Items.RemoveAt(lstSyncLog.Items.Count - 1);
            }
        }
    }
}
