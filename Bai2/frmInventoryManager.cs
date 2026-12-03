using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using InventoryManagerApp.Models;

namespace InventoryManagerApp.Forms
{
    public partial class frmInventoryManager : Form
    {
        private readonly BindingList<Product> _products = new BindingList<Product>();
        private readonly BindingSource _bindingSource = new BindingSource();
        private int _nextId = 1;
        private bool _isInternalChange = false;

        public frmInventoryManager()
        {
            InitializeComponent();
            InitializeToolStripIcons();
            ConfigureDataGridView();
        }

        private void InitializeToolStripIcons()
        {
            tsbOpen.Image = SystemIcons.Application.ToBitmap();
            tsbSave.Image = SystemIcons.Shield.ToBitmap();
            tsbImport.Image = SystemIcons.Information.ToBitmap();
            tsbExport.Image = SystemIcons.Question.ToBitmap();
            tsbExit.Image = SystemIcons.Error.ToBitmap();
        }

        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.ProductId),
                HeaderText = "Mã SP",
                Name = "colProductId",
                FillWeight = 12
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.ProductName),
                HeaderText = "Tên sản phẩm",
                Name = "colProductName",
                FillWeight = 28
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.Category),
                HeaderText = "Danh mục",
                Name = "colCategory",
                FillWeight = 16
            });

            var priceCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.Price),
                HeaderText = "Đơn giá (VNĐ)",
                Name = "colPrice",
                FillWeight = 16
            };
            priceCol.DefaultCellStyle.Format = "N0";
            priceCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(priceCol);

            var qtyCol = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.Quantity),
                HeaderText = "Tồn kho",
                Name = "colQuantity",
                FillWeight = 10
            };
            qtyCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(qtyCol);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.ImagePath),
                HeaderText = "Đường dẫn ảnh",
                Name = "colImagePath",
                FillWeight = 18
            });
        }

        private void frmInventoryManager_Load(object sender, EventArgs e)
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Điện thoại & Tablet",
                "Laptop & PC",
                "Linh kiện điện tử",
                "Thiết bị mạng",
                "Phụ kiện công nghệ"
            });

            _bindingSource.DataSource = _products;
            dgvProducts.DataSource = _bindingSource;
            _products.ListChanged += Products_ListChanged;

            SeedSampleData();
            UpdateStatusStrip();
            UpdateClock();
            ClearInputs();
        }

        private void SeedSampleData()
        {
            _products.Add(new Product
            {
                ProductId = GenerateNextId(),
                ProductName = "Laptop Dell XPS 13",
                Category = "Laptop & PC",
                Price = 28500000m,
                Quantity = 10,
                ImagePath = "dell_xps13.jpg"
            });

            _products.Add(new Product
            {
                ProductId = GenerateNextId(),
                ProductName = "Router Wi-Fi 6 ASUS AX3000",
                Category = "Thiết bị mạng",
                Price = 2450000m,
                Quantity = 25,
                ImagePath = "asus_ax3000.png"
            });
        }

        private string GenerateNextId()
        {
            return $"SP{_nextId++:D3}";
        }

        private void Products_ListChanged(object? sender, ListChangedEventArgs e)
        {
            UpdateStatusStrip();
        }

        private void UpdateStatusStrip()
        {
            int totalQty = _products.Sum(p => p.Quantity);
            decimal totalVal = _products.Sum(p => p.TotalValue);

            lblTotalQuantity.Text = $"Tổng số lượng tồn: {totalQty:N0}";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalVal:N0} VNĐ";
        }

        private void UpdateClock()
        {
            lblCurrentTime.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private bool ValidateInputs(out decimal price)
        {
            errorProvider1.Clear();
            bool isValid = true;
            price = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn danh mục sản phẩm.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh sản phẩm";
                ofd.Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtImagePath.Text = ofd.FileName;
                    LoadImageSafely(ofd.FileName);
                }
            }
        }

        private void LoadImageSafely(string path)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        picProductImage.Image?.Dispose();
                        picProductImage.Image = new Bitmap(img);
                    }
                }
                else
                {
                    picProductImage.Image?.Dispose();
                    picProductImage.Image = null;
                }
            }
            catch
            {
                picProductImage.Image?.Dispose();
                picProductImage.Image = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price)) return;

            var product = new Product
            {
                ProductId = GenerateNextId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = txtImagePath.Text.Trim()
            };

            _products.Add(product);
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product current)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal price)) return;

            current.ProductName = txtProductName.Text.Trim();
            current.Category = cboCategory.SelectedItem!.ToString()!;
            current.Price = price;
            current.Quantity = (int)numQuantity.Value;
            current.ImagePath = txtImagePath.Text.Trim();

            _bindingSource.ResetCurrentItem();
            UpdateStatusStrip();
            MessageBox.Show("Cập nhật sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product current)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm '{current.ProductName}' ({current.ProductId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _products.Remove(current);
                ClearInputs();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            _isInternalChange = true;
            errorProvider1.Clear();
            dgvProducts.ClearSelection();
            txtProductId.Text = $"SP{_nextId:D3}";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtImagePath.Clear();
            picProductImage.Image?.Dispose();
            picProductImage.Image = null;
            _isInternalChange = false;
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (_isInternalChange || dgvProducts.SelectedRows.Count == 0) return;

            if (dgvProducts.SelectedRows[0].DataBoundItem is Product selected)
            {
                errorProvider1.Clear();
                txtProductId.Text = selected.ProductId;
                txtProductName.Text = selected.ProductName;
                cboCategory.SelectedItem = selected.Category;
                txtPrice.Text = selected.Price.ToString("0.##");
                numQuantity.Value = Math.Clamp(selected.Quantity, (int)numQuantity.Minimum, (int)numQuantity.Maximum);
                txtImagePath.Text = selected.ImagePath;
                LoadImageSafely(selected.ImagePath);
            }
        }

        private void mnuOpenFile_Click(object sender, EventArgs e)
        {
            ImportFromCsv();
        }

        private void mnuSaveReport_Click(object sender, EventArgs e)
        {
            ExportToCsv(isSummaryReport: true);
        }

        private void mnuImportCsv_Click(object sender, EventArgs e)
        {
            ImportFromCsv();
        }

        private void mnuExportCsv_Click(object sender, EventArgs e)
        {
            ExportToCsv(isSummaryReport: false);
        }

        private void ExportToCsv(bool isSummaryReport)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = isSummaryReport ? "Lưu báo cáo tổng hợp kho" : "Xuất dữ liệu sản phẩm ra CSV";
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = isSummaryReport
                    ? $"BaoCaoKho_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                    : $"DanhSachSanPham_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("ProductId,ProductName,Category,Price,Quantity,TotalValue,ImagePath");

                        foreach (var p in _products)
                        {
                            sb.AppendLine(string.Join(",",
                                EscapeCsv(p.ProductId),
                                EscapeCsv(p.ProductName),
                                EscapeCsv(p.Category),
                                p.Price.ToString(CultureInfo.InvariantCulture),
                                p.Quantity.ToString(CultureInfo.InvariantCulture),
                                p.TotalValue.ToString(CultureInfo.InvariantCulture),
                                EscapeCsv(p.ImagePath)));
                        }

                        if (isSummaryReport)
                        {
                            sb.AppendLine();
                            sb.AppendLine($"TongSoLuong,{_products.Sum(p => p.Quantity)}");
                            sb.AppendLine($"TongGiaTriKho,{_products.Sum(p => p.TotalValue).ToString(CultureInfo.InvariantCulture)}");
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                        MessageBox.Show("Xuất file CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ImportFromCsv()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file CSV để nhập dữ liệu";
                ofd.Filter = "CSV Files (*.csv)|*.csv";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        if (lines.Length <= 1)
                        {
                            MessageBox.Show("File CSV không có dữ liệu hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var importedList = new List<Product>();
                        int maxNumericId = 0;

                        for (int i = 1; i < lines.Length; i++)
                        {
                            string line = lines[i].Trim();
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            if (line.StartsWith("TongSoLuong", StringComparison.OrdinalIgnoreCase) ||
                                line.StartsWith("TongGiaTriKho", StringComparison.OrdinalIgnoreCase))
                                break;

                            var parts = ParseCsvLine(line);
                            if (parts.Count < 5) continue;

                            string id = parts[0].Trim();
                            string name = parts[1].Trim();
                            string category = parts[2].Trim();

                            if (!decimal.TryParse(parts[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                                continue;
                            if (!int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty))
                                continue;

                            string imgPath = parts.Count >= 7 ? parts[6].Trim() : (parts.Count == 6 ? parts[5].Trim() : string.Empty);

                            if (!string.IsNullOrWhiteSpace(category) && !cboCategory.Items.Contains(category))
                            {
                                cboCategory.Items.Add(category);
                            }

                            importedList.Add(new Product
                            {
                                ProductId = string.IsNullOrWhiteSpace(id) ? $"SP{importedList.Count + 1:D3}" : id,
                                ProductName = name,
                                Category = category,
                                Price = price,
                                Quantity = qty,
                                ImagePath = imgPath
                            });

                            if (id.StartsWith("SP", StringComparison.OrdinalIgnoreCase) &&
                                int.TryParse(id.Substring(2), out int numId) && numId > maxNumericId)
                            {
                                maxNumericId = numId;
                            }
                        }

                        _products.RaiseListChangedEvents = false;
                        _products.Clear();
                        foreach (var item in importedList)
                        {
                            _products.Add(item);
                        }
                        _products.RaiseListChangedEvents = true;
                        _products.ResetBindings();

                        _nextId = Math.Max(maxNumericId + 1, _products.Count + 1);
                        UpdateStatusStrip();
                        ClearInputs();

                        MessageBox.Show($"Đã nhập thành công {importedList.Count} sản phẩm từ CSV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi đọc file CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }

        private static List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if ((c == ',' || c == ';') && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            result.Add(current.ToString());
            return result;
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình Quản lý Kho không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
