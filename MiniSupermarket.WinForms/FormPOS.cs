using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();

        // Khu vực Trái (65%) - Giỏ hàng
        private readonly TextBox txtBarcode = new();
        private readonly Button btnAddBarcode = new();
        private readonly Button btnRemoveItem = new();
        private readonly DataGridView dgvCart = new();

        // Khu vực Phải (35%) - Khách hàng & Thanh toán
        private readonly TextBox txtCustomerPhone = new();
        private readonly Button btnFindCustomer = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();
        private readonly Button btnCheckout = new();
        private readonly Button btnClearCart = new();

        public FormPOS()
        {
            InitializeLayout();
            SetupCartGrid();
            KeyPreview = true;
            KeyDown += FormPOS_KeyDown;
            Load += (_, _) => txtBarcode.Focus();
        }

        private void InitializeLayout()
        {
            Text = "Hệ thống Quầy Bán hàng & Thu ngân (POS)";
            BackColor = Color.FromArgb(244, 245, 247);
            Padding = new Padding(12);
            Font = new Font("Segoe UI", 10f);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Controls.Add(root);

            // ===== KHU VỰC TRÁI: GIỎ HÀNG =====
            var leftCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 8, 0)
            };
            root.Controls.Add(leftCard, 0, 0);

            var leftGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            leftGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            leftCard.Controls.Add(leftGrid);

            var lblCartTitle = new Label
            {
                Text = "GIỎ HÀNG THANH TOÁN",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            leftGrid.Controls.Add(lblCartTitle, 0, 0);

            var barcodeBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 4, 0, 6)
            };
            barcodeBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            barcodeBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            barcodeBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));

            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Font = new Font("Segoe UI", 11f);
            txtBarcode.PlaceholderText = "Quét hoặc nhập mã vạch (vd: 893601234001) rồi nhấn Enter";
            txtBarcode.Margin = new Padding(0, 4, 8, 4);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.Text = "Thêm SP";
            btnAddBarcode.Dock = DockStyle.Fill;
            btnAddBarcode.BackColor = Color.FromArgb(41, 100, 180);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.Margin = new Padding(0, 2, 6, 2);
            btnAddBarcode.Click += async (_, _) => await TriggerAddBarcodeAsync();

            btnRemoveItem.Text = "Xóa dòng";
            btnRemoveItem.Dock = DockStyle.Fill;
            btnRemoveItem.BackColor = Color.FromArgb(100, 116, 139);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.Margin = new Padding(0, 2, 0, 2);
            btnRemoveItem.Click += btnRemoveItem_Click;

            barcodeBar.Controls.Add(txtBarcode, 0, 0);
            barcodeBar.Controls.Add(btnAddBarcode, 1, 0);
            barcodeBar.Controls.Add(btnRemoveItem, 2, 0);
            leftGrid.Controls.Add(barcodeBar, 0, 1);

            dgvCart.Dock = DockStyle.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.FixedSingle;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 48);
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            leftGrid.Controls.Add(dgvCart, 0, 2);

            // ===== KHU VỰC PHẢI: KHÁCH HÀNG & THANH TOÁN =====
            var rightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                Margin = new Padding(8, 0, 0, 0)
            };
            root.Controls.Add(rightCard, 1, 0);

            var rightStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9
            };
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Customer title
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // Phone row
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // Customer name box
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 96)); // Total box
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); // Cash label
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // Cash input
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 68)); // Change box
            rightStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Spacer
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 112)); // Action buttons
            rightCard.Controls.Add(rightStack);

            rightStack.Controls.Add(new Label
            {
                Text = "KHÁCH HÀNG THÀNH VIÊN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 0);

            var phoneBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 4, 0, 4)
            };
            phoneBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            phoneBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));

            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.PlaceholderText = "Nhập SĐT tích điểm...";
            txtCustomerPhone.Margin = new Padding(0, 2, 6, 2);
            txtCustomerPhone.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LookupCustomerAsync();
                }
            };

            btnFindCustomer.Text = "Tra cứu";
            btnFindCustomer.Dock = DockStyle.Fill;
            btnFindCustomer.BackColor = Color.FromArgb(41, 100, 180);
            btnFindCustomer.ForeColor = Color.White;
            btnFindCustomer.FlatStyle = FlatStyle.Flat;
            btnFindCustomer.FlatAppearance.BorderSize = 0;
            btnFindCustomer.Cursor = Cursors.Hand;
            btnFindCustomer.Click += async (_, _) => await LookupCustomerAsync();

            phoneBar.Controls.Add(txtCustomerPhone, 0, 0);
            phoneBar.Controls.Add(btnFindCustomer, 1, 0);
            rightStack.Controls.Add(phoneBar, 0, 1);

            var customerBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(10, 6, 10, 6),
                Margin = new Padding(0, 2, 0, 10)
            };
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.Dock = DockStyle.Fill;
            lblCustomerName.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(30, 41, 59);
            lblCustomerName.TextAlign = ContentAlignment.MiddleLeft;
            customerBox.Controls.Add(lblCustomerName);
            rightStack.Controls.Add(customerBox, 0, 2);

            var totalBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(236, 253, 245),
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 0, 0, 12)
            };
            var lblTotalCaption = new Label
            {
                Text = "TỔNG TIỀN THANH TOÁN",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 101, 52),
                Dock = DockStyle.Top,
                Height = 24
            };
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 24f, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(21, 128, 61);
            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            totalBox.Controls.Add(lblTotalAmount);
            totalBox.Controls.Add(lblTotalCaption);
            rightStack.Controls.Add(totalBox, 0, 3);

            rightStack.Controls.Add(new Label
            {
                Text = "Tiền khách đưa (VNĐ):",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 4);

            txtCashReceived.Dock = DockStyle.Fill;
            txtCashReceived.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.PlaceholderText = "0";
            txtCashReceived.Margin = new Padding(0, 4, 0, 8);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            rightStack.Controls.Add(txtCashReceived, 0, 5);

            var changeBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(10, 6, 10, 6)
            };
            var lblChangeCaption = new Label
            {
                Text = "Tiền thừa trả khách:",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Top,
                Height = 22
            };
            lblChange.Text = "0 đ";
            lblChange.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            lblChange.ForeColor = Color.Black;
            lblChange.Dock = DockStyle.Fill;
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            changeBox.Controls.Add(lblChange);
            changeBox.Controls.Add(lblChangeCaption);
            rightStack.Controls.Add(changeBox, 0, 6);

            var buttonStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            buttonStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            buttonStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.BackColor = Color.FromArgb(21, 128, 61);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Margin = new Padding(0, 0, 0, 8);
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Dock = DockStyle.Fill;
            btnClearCart.BackColor = Color.FromArgb(185, 28, 28);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Click += btnClearCart_Click;

            buttonStack.Controls.Add(btnCheckout, 0, 0);
            buttonStack.Controls.Add(btnClearCart, 0, 1);
            rightStack.Controls.Add(buttonStack, 0, 8);
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                Width = 75
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên Sản Phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 125,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.SuppressKeyPress = true;
                btnCheckout.PerformClick();
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                await TriggerAddBarcodeAsync();
            }
        }

        private async Task TriggerAddBarcodeAsync()
        {
            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
            txtBarcode.Focus();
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

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                using var req = CreateRequest(HttpMethod.Get, $"products/barcode/{Uri.EscapeDataString(barcode)}");
                using var res = await ApiClientService.Client.SendAsync(req);

                if (res.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                res.EnsureSuccessStatusCode();
                var product = await res.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                int desiredQty = (existingItem?.Quantity ?? 0) + 1;
                if (desiredQty > product.StockQuantity)
                {
                    MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }

            try
            {
                using var req = CreateRequest(HttpMethod.Get, $"customers/phone/{Uri.EscapeDataString(phone)}");
                using var res = await ApiClientService.Client.SendAsync(req);

                if (res.StatusCode == HttpStatusCode.NotFound)
                {
                    lblCustomerName.Text = "Không tìm thấy thành viên (Khách vãng lai)";
                    return;
                }

                res.EnsureSuccessStatusCode();
                var customer = await res.Content.ReadFromJsonAsync<CustomerLookupDto>();
                if (customer != null)
                {
                    lblCustomerName.Text = $"{customer.CustomerName} | Hạng: {customer.MembershipRank} ({customer.RewardPoints} điểm)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not CartItemDto item) return;
            _cart.Remove(item);
            UpdateCartDisplay();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ResetCart();
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            string raw = txtCashReceived.Text.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(raw, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            string rawCash = txtCashReceived.Text.Replace(",", "").Replace(".", "").Trim();
            if (!string.IsNullOrEmpty(rawCash) && decimal.TryParse(rawCash, out decimal cashReceived) && cashReceived < total)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            try
            {
                btnCheckout.Enabled = false;
                var orderRequest = new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
                };

                using var req = CreateRequest(HttpMethod.Post, "orders/checkout", orderRequest);
                using var response = await ApiClientService.Client.SendAsync(req);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<CheckoutResponseDto>();
                    string info = result != null
                        ? $"Thanh toán thành công!\nMã hóa đơn: {result.OrderCode}\nTổng tiền: {result.FinalAmount:N0} đ\nĐiểm tích lũy: +{result.RewardPoints}"
                        : "Thanh toán thành công và đã lưu hóa đơn!";
                    MessageBox.Show(info, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetCart();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Thanh toán thất bại từ máy chủ!\n{error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }

        private void ResetCart()
        {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
            txtBarcode.Focus();
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsLowStock { get; set; }
    }

    internal sealed class CustomerLookupDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }

    internal sealed class CheckoutResponseDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }
}
