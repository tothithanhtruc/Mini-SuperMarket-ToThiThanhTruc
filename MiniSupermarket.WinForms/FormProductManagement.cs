using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormProductManagement : Form
    {
        // Thanh tìm kiếm & lọc trên cùng
        private readonly TextBox txtSearchBarcode = new();
        private readonly ComboBox cboFilterCategory = new();
        private readonly Button btnSearch = new();
        private readonly Label lblStatus = new();

        // Khu vực bảng (Trái 68%)
        private readonly DataGridView dgvProducts = new();

        // Khu vực chi tiết (Phải 32%)
        private readonly TextBox txtId = new();
        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtProductName = new();
        private readonly NumericUpDown nudPrice = new();
        private readonly NumericUpDown nudStock = new();
        private readonly ComboBox cboCategory = new();
        private readonly Button btnLoad = new();
        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();

        private bool _isLoadingCategories = false;

        public FormProductManagement()
        {
            InitializeLayout();
            SetupProductGrid();
            Load += FormProductManagement_Load;
        }

        private void InitializeLayout()
        {
            Text = "Quản lý Thông tin Sản phẩm & Kho hàng";
            BackColor = Color.FromArgb(244, 245, 247);
            Padding = new Padding(12);
            Font = new Font("Segoe UI", 10f);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Controls.Add(root);

            // ===== THANH TÌM KIẾM & LỌC =====
            var topCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 0, 10)
            };
            root.Controls.Add(topCard, 0, 0);

            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            topBar.Controls.Add(new Label { Text = "Mã vạch / Tên:", AutoSize = true, Margin = new Padding(0, 7, 6, 0) });
            txtSearchBarcode.Width = 230;
            txtSearchBarcode.PlaceholderText = "Nhập mã vạch hoặc tên sản phẩm...";
            txtSearchBarcode.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadProductsAsync();
                }
            };
            topBar.Controls.Add(txtSearchBarcode);

            topBar.Controls.Add(new Label { Text = "Nhóm hàng:", AutoSize = true, Margin = new Padding(14, 7, 6, 0) });
            cboFilterCategory.Width = 220;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.SelectedIndexChanged += async (_, _) =>
            {
                if (!_isLoadingCategories)
                    await LoadProductsAsync();
            };
            topBar.Controls.Add(cboFilterCategory);

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Size = new Size(100, 30);
            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Margin = new Padding(12, 1, 0, 0);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += async (_, _) => await LoadProductsAsync();
            topBar.Controls.Add(btnSearch);

            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Margin = new Padding(14, 7, 0, 0);
            topBar.Controls.Add(lblStatus);

            topCard.Controls.Add(topBar);

            // ===== PHẦN NỘI DUNG: TRÁI (68%) - PHẢI (32%) =====
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(split, 0, 1);

            // Bảng sản phẩm
            var gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 8, 0)
            };
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.FixedSingle;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.ColumnHeadersHeight = 36;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 48);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            gridCard.Controls.Add(dgvProducts);
            split.Controls.Add(gridCard, 0, 0);

            // Panel chi tiết sản phẩm
            var detailCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                Margin = new Padding(8, 0, 0, 0)
            };
            split.Controls.Add(detailCard, 1, 0);

            var detailLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 15
            };
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Heading
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // ID label
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // ID input
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Barcode label
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Barcode input
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Name label
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Name input
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Price label
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Price input
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Stock label
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Stock input
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Category label
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); // Category input
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Spacer
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88)); // Buttons
            detailCard.Controls.Add(detailLayout);

            detailLayout.Controls.Add(new Label
            {
                Text = "CHI TIẾT SẢN PHẨM",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                Dock = DockStyle.Fill
            }, 0, 0);

            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(241, 245, 249);
            txtId.Dock = DockStyle.Fill;

            txtBarcode.Dock = DockStyle.Fill;
            txtProductName.Dock = DockStyle.Fill;

            nudPrice.Dock = DockStyle.Fill;
            nudPrice.Maximum = 100_000_000;
            nudPrice.ThousandsSeparator = true;
            nudPrice.DecimalPlaces = 0;

            nudStock.Dock = DockStyle.Fill;
            nudStock.Maximum = 1_000_000;
            nudStock.ThousandsSeparator = true;

            cboCategory.Dock = DockStyle.Fill;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            detailLayout.Controls.Add(MakeFieldLabel("Mã sản phẩm (ID):"), 0, 1);
            detailLayout.Controls.Add(txtId, 0, 2);
            detailLayout.Controls.Add(MakeFieldLabel("Mã vạch (Barcode):"), 0, 3);
            detailLayout.Controls.Add(txtBarcode, 0, 4);
            detailLayout.Controls.Add(MakeFieldLabel("Tên sản phẩm:"), 0, 5);
            detailLayout.Controls.Add(txtProductName, 0, 6);
            detailLayout.Controls.Add(MakeFieldLabel("Đơn giá (VNĐ):"), 0, 7);
            detailLayout.Controls.Add(nudPrice, 0, 8);
            detailLayout.Controls.Add(MakeFieldLabel("Số lượng tồn kho:"), 0, 9);
            detailLayout.Controls.Add(nudStock, 0, 10);
            detailLayout.Controls.Add(MakeFieldLabel("Danh mục nhóm hàng:"), 0, 11);
            detailLayout.Controls.Add(cboCategory, 0, 12);

            var btnGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            StyleActionButton(btnLoad, "Tải lại", Color.FromArgb(100, 116, 139));
            StyleActionButton(btnAdd, "Thêm mới", Color.FromArgb(21, 128, 61));
            StyleActionButton(btnUpdate, "Cập nhật", Color.FromArgb(41, 100, 180));
            StyleActionButton(btnDelete, "Xóa SP", Color.FromArgb(185, 28, 28));

            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            btnGrid.Controls.Add(btnAdd, 0, 0);
            btnGrid.Controls.Add(btnUpdate, 1, 0);
            btnGrid.Controls.Add(btnDelete, 0, 1);
            btnGrid.Controls.Add(btnLoad, 1, 1);
            detailLayout.Controls.Add(btnGrid, 0, 14);
        }

        private static Label MakeFieldLabel(string text) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        private static void StyleActionButton(Button btn, string text, Color backColor)
        {
            btn.Text = text;
            btn.Dock = DockStyle.Fill;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Margin = new Padding(3);
            btn.Cursor = Cursors.Hand;
        }

        private void SetupProductGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "ID", Width = 50 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", DataPropertyName = "Barcode", HeaderText = "Mã vạch", Width = 125 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                DataPropertyName = "Price",
                HeaderText = "Đơn giá",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StockQuantity",
                DataPropertyName = "StockQuantity",
                HeaderText = "Tồn kho",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Nhóm hàng", Width = 160 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryId", DataPropertyName = "CategoryId", Visible = false });
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            ApplyRolePermissions();
            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private static bool CanManageProducts()
        {
            return string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(SessionManager.CurrentRole, "Warehouse", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyRolePermissions()
        {
            bool canEdit = CanManageProducts();
            if (canEdit) return;

            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            Color disabledColor = Color.FromArgb(148, 163, 184);
            btnAdd.BackColor = disabledColor;
            btnUpdate.BackColor = disabledColor;
            btnDelete.BackColor = disabledColor;
            btnAdd.Cursor = Cursors.Default;
            btnUpdate.Cursor = Cursors.Default;
            btnDelete.Cursor = Cursors.Default;

            txtBarcode.ReadOnly = true;
            txtProductName.ReadOnly = true;
            txtBarcode.BackColor = Color.FromArgb(241, 245, 249);
            txtProductName.BackColor = Color.FromArgb(241, 245, 249);
            nudPrice.Enabled = false;
            nudStock.Enabled = false;
            cboCategory.Enabled = false;

            Text = "Tra cứu Sản phẩm (Chỉ xem)";
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string endpoint, object? body = null)
        {
            var req = new HttpRequestMessage(method, endpoint);
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            if (body != null)
            {
                req.Content = JsonContent.Create(body);
            }
            return req;
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                _isLoadingCategories = true;
                using var req = CreateRequest(HttpMethod.Get, "categories");
                using var res = await ApiClientService.Client.SendAsync(req);
                res.EnsureSuccessStatusCode();

                var categories = await res.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new();

                // Combo chi tiết
                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                // Combo lọc trên cùng (thêm mục "Tất cả danh mục")
                var filterList = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "Tất cả danh mục" } };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingCategories = false;
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var queryParts = new List<string>();
                string keyword = txtSearchBarcode.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    queryParts.Add("keyword=" + Uri.EscapeDataString(keyword));
                }

                if (cboFilterCategory.SelectedValue is int catId && catId > 0)
                {
                    queryParts.Add("categoryId=" + catId);
                }

                string endpoint = "products" + (queryParts.Count > 0 ? "?" + string.Join("&", queryParts) : string.Empty);

                using var req = CreateRequest(HttpMethod.Get, endpoint);
                using var res = await ApiClientService.Client.SendAsync(req);
                res.EnsureSuccessStatusCode();

                var products = await res.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new();
                dgvProducts.DataSource = products;

                int lowStockCount = products.FindAll(p => p.StockQuantity <= 20).Count;
                string statusText = lowStockCount > 0
                    ? $"{products.Count} sản phẩm ({lowStockCount} sắp hết hàng)"
                    : $"{products.Count} sản phẩm";
                lblStatus.Text = CanManageProducts() ? statusText : $"{statusText} • Chỉ xem";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductDto product) return;
            if (product.StockQuantity <= 20)
            {
                e.CellStyle!.BackColor = Color.FromArgb(254, 243, 199);
                e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductDto product) return;

            txtId.Text = product.ProductId.ToString();
            txtBarcode.Text = product.Barcode;
            txtProductName.Text = product.ProductName;
            nudPrice.Value = Math.Clamp(product.Price, nudPrice.Minimum, nudPrice.Maximum);
            nudStock.Value = Math.Clamp(product.StockQuantity, nudStock.Minimum, nudStock.Maximum);
            cboCategory.SelectedValue = product.CategoryId;
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            ClearInputs();
            await LoadProductsAsync();
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!CanManageProducts())
            {
                MessageBox.Show("Bạn chỉ có quyền xem và tìm kiếm sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboCategory.SelectedValue is not int categoryId || categoryId <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newProd = new
                {
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = nudPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    CategoryId = categoryId
                };

                using var req = CreateRequest(HttpMethod.Post, "products", newProd);
                using var res = await ApiClientService.Client.SendAsync(req);

                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else if (res.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show("Mã vạch sản phẩm đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (res.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Bạn không có quyền thêm sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    MessageBox.Show("Thêm sản phẩm thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!CanManageProducts())
            {
                MessageBox.Show("Bạn chỉ có quyền xem và tìm kiếm sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboCategory.SelectedValue is not int categoryId || categoryId <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updateProd = new
                {
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = nudPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    CategoryId = categoryId
                };

                using var req = CreateRequest(HttpMethod.Put, $"products/{id}", updateProd);
                using var res = await ApiClientService.Client.SendAsync(req);

                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else if (res.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show("Mã vạch đã thuộc sản phẩm khác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (res.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Bạn không có quyền cập nhật sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!CanManageProducts())
            {
                MessageBox.Show("Bạn chỉ có quyền xem và tìm kiếm sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var req = CreateRequest(HttpMethod.Delete, $"products/{id}");
                using var res = await ApiClientService.Client.SendAsync(req);

                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else if (res.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show("Không thể xóa sản phẩm đã phát sinh hóa đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (res.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Bạn không có quyền xóa sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại: " + await res.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        }
    }
}
