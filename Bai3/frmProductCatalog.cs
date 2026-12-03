using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Bai3_SupermarketMDI.Models;

namespace Bai3_SupermarketMDI.Forms
{
    public partial class frmProductCatalog : Form
    {
        private readonly BindingList<Product> _items = new BindingList<Product>();
        private readonly BindingSource _bindingSource = new BindingSource();
        private int _nextSeq = 1;
        private bool _suppressSelection = false;

        public frmProductCatalog(string title = "Quản lý Danh mục Sản phẩm")
        {
            InitializeComponent();
            this.Text = title;
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.ProductId),
                HeaderText = "Mã SP",
                FillWeight = 14
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.ProductName),
                HeaderText = "Tên sản phẩm",
                FillWeight = 30
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.Category),
                HeaderText = "Danh mục",
                FillWeight = 18
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.Price),
                HeaderText = "Đơn giá",
                FillWeight = 16
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colQty = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.Quantity),
                HeaderText = "Số lượng",
                FillWeight = 10
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colQty);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Product.ImagePath),
                HeaderText = "Đường dẫn ảnh",
                FillWeight = 12
            });
        }

        private void frmProductCatalog_Load(object sender, EventArgs e)
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Thực phẩm & Đồ uống",
                "Gia dụng siêu thị",
                "Hóa mỹ phẩm",
                "Đồ điện tử gia đình"
            });

            _bindingSource.DataSource = _items;
            dgvProducts.DataSource = _bindingSource;

            _items.Add(new Product
            {
                ProductId = $"ST{_nextSeq++:D3}",
                ProductName = "Sữa tươi tiệt trùng 1L",
                Category = "Thực phẩm & Đồ uống",
                Price = 34000m,
                Quantity = 120,
                ImagePath = "sua_tuoi_1l.png"
            });

            _items.Add(new Product
            {
                ProductId = $"ST{_nextSeq++:D3}",
                ProductName = "Nước giặt đậm đặc 3.6L",
                Category = "Hóa mỹ phẩm",
                Price = 165000m,
                Quantity = 45,
                ImagePath = "nuoc_giat.jpg"
            });

            ClearForm();
        }

        private bool ValidateInput(out decimal price)
        {
            errorProvider1.Clear();
            price = 0;
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Vui lòng nhập tên sản phẩm.");
                ok = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
                ok = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                ok = false;
            }

            return ok;
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh sản phẩm",
                Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtImagePath.Text = ofd.FileName;
                ShowPreviewImage(ofd.FileName);
            }
        }

        private void ShowPreviewImage(string path)
        {
            picProductImage.Image?.Dispose();
            picProductImage.Image = null;

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                using var img = Image.FromStream(fs);
                picProductImage.Image = new Bitmap(img);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            _items.Add(new Product
            {
                ProductId = $"ST{_nextSeq++:D3}",
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = txtImagePath.Text.Trim()
            });

            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product current) return;
            if (!ValidateInput(out decimal price)) return;

            current.ProductName = txtProductName.Text.Trim();
            current.Category = cboCategory.SelectedItem!.ToString()!;
            current.Price = price;
            current.Quantity = (int)numQuantity.Value;
            current.ImagePath = txtImagePath.Text.Trim();

            _bindingSource.ResetCurrentItem();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product current) return;

            var res = MessageBox.Show(
                $"Xóa sản phẩm '{current.ProductName}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                _items.Remove(current);
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            _suppressSelection = true;
            errorProvider1.Clear();
            dgvProducts.ClearSelection();
            txtProductId.Text = $"ST{_nextSeq:D3}";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtImagePath.Clear();
            picProductImage.Image?.Dispose();
            picProductImage.Image = null;
            _suppressSelection = false;
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelection || dgvProducts.SelectedRows.Count == 0) return;

            if (dgvProducts.SelectedRows[0].DataBoundItem is Product p)
            {
                errorProvider1.Clear();
                txtProductId.Text = p.ProductId;
                txtProductName.Text = p.ProductName;
                cboCategory.SelectedItem = p.Category;
                txtPrice.Text = p.Price.ToString("0.##");
                numQuantity.Value = Math.Clamp(p.Quantity, (int)numQuantity.Minimum, (int)numQuantity.Maximum);
                txtImagePath.Text = p.ImagePath;
                ShowPreviewImage(p.ImagePath);
            }
        }
    }
}
