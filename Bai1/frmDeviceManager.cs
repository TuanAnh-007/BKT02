using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using DeviceManagerApp.Models;

namespace bai1
{
    public partial class frmDeviceManager : Form
    {
        private BindingList<Device> _deviceList = new BindingList<Device>();
        private BindingSource _bindingSource = new BindingSource();
        private bool _isAddingNew = false;

        public frmDeviceManager()
        {
            InitializeComponent();
        }

        private void frmDeviceManager_Load(object sender, EventArgs e)
        {
            InitializeCategories();
            SetupDataGridView();
            LoadSampleData();
            SetupDataBinding();
        }

        private void InitializeCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.AddRange(new string[]
            {
                "Laptop & PC",
                "Điện thoại & Tablet",
                "Thiết bị âm thanh",
                "Phụ kiện công nghệ",
                "Thiết bị mạng"
            });
            cboCategory.SelectedIndex = -1;
        }

        // Cấu hình cột DataGridView hoàn toàn bằng code
        private void SetupDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.Columns.Clear();

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã Thiết Bị",
                DataPropertyName = nameof(Device.DeviceId),
                FillWeight = 15
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên Thiết Bị",
                DataPropertyName = nameof(Device.DeviceName),
                FillWeight = 32
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại Thiết Bị",
                DataPropertyName = nameof(Device.Category),
                FillWeight = 23
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn Giá (VNĐ)",
                DataPropertyName = nameof(Device.Price),
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn Kho",
                DataPropertyName = nameof(Device.Quantity),
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
        }

        private void LoadSampleData()
        {
            _deviceList.Add(new Device { DeviceId = "TB001", DeviceName = "MacBook Pro 14 M3", Category = "Laptop & PC", Price = 42990000, Quantity = 12 });
            _deviceList.Add(new Device { DeviceId = "TB002", DeviceName = "iPhone 15 Pro Max", Category = "Điện thoại & Tablet", Price = 31490000, Quantity = 25 });
            _deviceList.Add(new Device { DeviceId = "TB003", DeviceName = "Tai nghe Sony WH-1000XM5", Category = "Thiết bị âm thanh", Price = 7490000, Quantity = 18 });
        }

        // Thiết lập Data Binding 2 chiều qua BindingSource
        private void SetupDataBinding()
        {
            _bindingSource.DataSource = _deviceList;
            dgvDevices.DataSource = _bindingSource;

            BindControlsToSource();
        }

        private void BindControlsToSource()
        {
            ClearControlBindings();

            txtDeviceId.DataBindings.Add("Text", _bindingSource, nameof(Device.DeviceId), true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, nameof(Device.DeviceName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(Device.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(Device.Price), true, DataSourceUpdateMode.Never, "0", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(Device.Quantity), true, DataSourceUpdateMode.Never);
        }

        private void ClearControlBindings()
        {
            txtDeviceId.DataBindings.Clear();
            txtDeviceName.DataBindings.Clear();
            cboCategory.DataBindings.Clear();
            txtPrice.DataBindings.Clear();
            numQuantity.DataBindings.Clear();
        }

        // Validation sử dụng ErrorProvider
        private bool ValidateInput(out decimal parsedPrice)
        {
            errorProvider.Clear();
            bool isValid = true;
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem == null)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Replace(",", "").Replace(".", "").Trim();
            if (!decimal.TryParse(rawPrice, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private string GenerateNextDeviceId()
        {
            if (_deviceList.Count == 0) return "TB001";

            int maxNumber = _deviceList
                .Select(d => int.TryParse(d.DeviceId.Replace("TB", ""), out int num) ? num : 0)
                .Max();

            return $"TB{(maxNumber + 1):D3}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Nếu đang ở trạng thái xem item cũ, nhấn Thêm mới lần 1 để chuẩn bị form nhập mới
            if (!_isAddingNew)
            {
                _isAddingNew = true;
                ClearControlBindings();
                errorProvider.Clear();

                txtDeviceId.Text = GenerateNextDeviceId();
                txtDeviceName.Clear();
                cboCategory.SelectedIndex = -1;
                txtPrice.Text = "0";
                numQuantity.Value = 1;
                txtDeviceName.Focus();

                btnAdd.Text = "Lưu mới";
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                return;
            }

            // Nhấn lần 2 để xác nhận thêm vào BindingList<T>
            if (!ValidateInput(out decimal price)) return;

            var newDevice = new Device
            {
                DeviceId = txtDeviceId.Text,
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _deviceList.Add(newDevice);
            _isAddingNew = false;

            btnAdd.Text = "Thêm mới";
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            BindControlsToSource();
            _bindingSource.Position = _deviceList.IndexOf(newDevice);
            MessageBox.Show("Thêm thiết bị mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device currentDevice)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            currentDevice.DeviceName = txtDeviceName.Text.Trim();
            currentDevice.Category = cboCategory.SelectedItem!.ToString()!;
            currentDevice.Price = price;
            currentDevice.Quantity = (int)numQuantity.Value;

            _bindingSource.ResetCurrentItem();
            MessageBox.Show("Cập nhật thông tin thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device currentDevice)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị '{currentDevice.DeviceName}' ({currentDevice.DeviceId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _deviceList.Remove(currentDevice);
                errorProvider.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            _isAddingNew = false;
            btnAdd.Text = "Thêm mới";
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            BindControlsToSource();
            if (_deviceList.Count > 0)
            {
                _bindingSource.Position = 0;
            }
            else
            {
                txtDeviceId.Text = GenerateNextDeviceId();
                txtDeviceName.Clear();
                cboCategory.SelectedIndex = -1;
                txtPrice.Clear();
                numQuantity.Value = 0;
            }
        }
    }
}