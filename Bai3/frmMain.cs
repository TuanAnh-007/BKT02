using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3_SupermarketMDI.Forms
{
    public partial class frmMain : Form
    {
        private string _currentUser;
        private CancellationTokenSource? _backgroundCts;
        private readonly Random _rng = new Random();

        public frmMain(string username = "admin")
        {
            InitializeComponent();
            _currentUser = string.IsNullOrWhiteSpace(username) ? "admin" : username;
        }

        public void SetProgressState(bool visible, int value = 0, int max = 100)
        {
            if (InvokeRequired)
            {
                this.Invoke(() => SetProgressState(visible, value, max));
                return;
            }

            toolStripProgressBar.Visible = visible;
            toolStripProgressBar.Maximum = Math.Max(1, max);
            toolStripProgressBar.Value = Math.Clamp(value, 0, toolStripProgressBar.Maximum);
        }

        public void UpdateSyncStatusSafe(string text)
        {
            if (InvokeRequired)
            {
                this.Invoke(() => lblSyncStatus.Text = text);
                return;
            }

            lblSyncStatus.Text = text;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblLoggedInUser.Text = $"Người dùng: {_currentUser}";
            StartBackgroundSyncLoop();
        }

        private void StartBackgroundSyncLoop()
        {
            _backgroundCts?.Cancel();
            _backgroundCts = new CancellationTokenSource();
            var token = _backgroundCts.Token;

            _ = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token);
                        int newOrders = _rng.Next(1, 9);
                        decimal usdRate = 25350m + _rng.Next(-80, 120);
                        string statusText = $"[{DateTime.Now:HH:mm:ss}] Đơn hàng mới: +{newOrders} | Tỷ giá USD/VND: {usdRate:N0}";

                        UpdateSyncStatusSafe(statusText);

                        foreach (Form child in this.MdiChildren)
                        {
                            if (child is frmAsyncReport reportForm && !reportForm.IsDisposed)
                            {
                                reportForm.AppendLiveSyncLogSafe(statusText, newOrders, usdRate);
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch
                    {
                        // Bỏ qua lỗi tạm thời của vòng lặp nền
                    }
                }
            }, token);
        }

        private T OpenOrActivateMdiChild<T>(Func<T> factory) where T : Form
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T existing && !existing.IsDisposed)
                {
                    if (existing.WindowState == FormWindowState.Minimized)
                    {
                        existing.WindowState = FormWindowState.Normal;
                    }
                    existing.Activate();
                    return existing;
                }
            }

            var created = factory();
            created.MdiParent = this;
            created.Show();
            return created;
        }

        private void mnuQuanLySanPham_Click(object sender, EventArgs e)
        {
            OpenOrActivateMdiChild(() => new frmProductCatalog("Quản lý Danh mục Sản phẩm"));
        }

        private void mnuQuanLyNhapXuat_Click(object sender, EventArgs e)
        {
            OpenOrActivateMdiChild(() => new frmProductCatalog("Quản lý Nhập xuất Kho"));
        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            OpenOrActivateMdiChild(() => new frmAsyncReport());
        }

        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Đăng xuất khỏi tài khoản '{_currentUser}'?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _currentUser = "guest";
                lblLoggedInUser.Text = $"Người dùng: {_currentUser}";
                foreach (Form child in this.MdiChildren)
                {
                    child.Close();
                }
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát hệ thống MDI Siêu thị?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            _backgroundCts?.Cancel();
        }
    }
}
