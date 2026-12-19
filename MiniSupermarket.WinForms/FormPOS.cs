using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly List<CartRow> cart = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false };
    private readonly TextBox barcode = new() { Width = 300, PlaceholderText = "Quét hoặc nhập mã vạch, nhấn Enter" };
    private readonly Label total = new() { Text = "Tổng: 0 ₫", Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = true, ForeColor = Color.DarkGreen };
    public FormPOS()
    {
        Text = "Quầy bán hàng An Lạc"; Padding = new Padding(16); BackColor = Color.White; KeyPreview = true;
        var title = new Label { Text = "QUẦY BÁN HÀNG THỰC PHẨM CHAY AN LẠC", Font = new Font("Segoe UI", 17, FontStyle.Bold), Dock = DockStyle.Top, Height = 48 };
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52 };
        barcode.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AddBarcode(); } };
        var add = new Button { Text = "Thêm sản phẩm", AutoSize = true }; add.Click += async (_, _) => await AddBarcode();
        var clear = new Button { Text = "Hủy giỏ hàng", AutoSize = true }; clear.Click += (_, _) => { cart.Clear(); RefreshCart(); };
        top.Controls.Add(barcode); top.Controls.Add(add); top.Controls.Add(clear);
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft };
        var checkout = new Button { Text = "THANH TOÁN (F9)", AutoSize = true, BackColor = Color.ForestGreen, ForeColor = Color.White };
        checkout.Click += (_, _) => MessageBox.Show("Chức năng ghi nhận hóa đơn sẽ được hoàn thiện cùng API thanh toán. Giỏ hàng hiện đã tính tổng.", "An Lạc", MessageBoxButtons.OK, MessageBoxIcon.Information);
        bottom.Controls.Add(checkout); bottom.Controls.Add(total);
        Controls.Add(grid); Controls.Add(bottom); Controls.Add(top); Controls.Add(title);
    }
    private async Task AddBarcode()
    {
        var code = barcode.Text.Trim(); if (code.Length == 0) return;
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "products/with-category"); req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            using var res = await ApiClientService.Client.SendAsync(req); res.EnsureSuccessStatusCode();
            var products = await res.Content.ReadFromJsonAsync<List<ProductRow>>() ?? new();
            var p = products.FirstOrDefault(x => x.Barcode.Equals(code, StringComparison.OrdinalIgnoreCase));
            if (p == null) { MessageBox.Show("Không tìm thấy mã vạch này.", "An Lạc"); return; }
            if (p.StockQuantity < 1) { MessageBox.Show("Sản phẩm đã hết hàng.", "An Lạc"); return; }
            var existing = cart.FirstOrDefault(x => x.Barcode == p.Barcode);
            if (existing == null) cart.Add(new CartRow { Barcode = p.Barcode, ProductName = p.ProductName, UnitPrice = p.Price, Quantity = 1 }); else existing.Quantity++;
            RefreshCart(); barcode.Clear(); barcode.Focus();
        }
        catch (Exception ex) { MessageBox.Show("Không thể tra cứu sản phẩm: " + ex.Message, "An Lạc"); }
    }
    private void RefreshCart() { grid.DataSource = null; grid.DataSource = cart.Select(x => new { x.Barcode, x.ProductName, x.UnitPrice, x.Quantity, Amount = x.UnitPrice * x.Quantity }).ToList(); total.Text = $"Tổng: {cart.Sum(x => x.UnitPrice * x.Quantity):N0} ₫"; }
    private sealed class CartRow { public string Barcode { get; set; } = ""; public string ProductName { get; set; } = ""; public decimal UnitPrice { get; set; } public int Quantity { get; set; } }
    private sealed class ProductRow { public string Barcode { get; set; } = ""; public string ProductName { get; set; } = ""; public decimal Price { get; set; } public int StockQuantity { get; set; } }
}
