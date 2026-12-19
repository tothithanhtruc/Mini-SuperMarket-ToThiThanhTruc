using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormProductManagement : Form
{
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
    private readonly TextBox search = new() { Width = 260, PlaceholderText = "Tìm theo tên hoặc mã vạch" };
    private readonly Label status = new() { AutoSize = true, ForeColor = Color.DimGray };
    public FormProductManagement()
    {
        Text = "Sản phẩm và kho hàng An Lạc"; BackColor = Color.White; Padding = new Padding(18);
        var title = new Label { Text = "QUẢN LÝ SẢN PHẨM & KHO HÀNG", Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoSize = true, Dock = DockStyle.Top, Height = 48 };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, FlowDirection = FlowDirection.LeftToRight };
        var load = new Button { Text = "Tải danh sách", AutoSize = true };
        load.Click += async (_, _) => await LoadProducts();
        bar.Controls.Add(search); bar.Controls.Add(load); bar.Controls.Add(status);
        Controls.Add(grid); Controls.Add(bar); Controls.Add(title);
        Load += async (_, _) => await LoadProducts();
    }
    private async Task LoadProducts()
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "products/with-category");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            using var response = await ApiClientService.Client.SendAsync(request); response.EnsureSuccessStatusCode();
            var products = await response.Content.ReadFromJsonAsync<List<ProductRow>>() ?? new();
            var keyword = search.Text.Trim();
            grid.DataSource = products.Where(p => string.IsNullOrEmpty(keyword) || p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase) || p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            status.Text = $"{grid.Rows.Count} sản phẩm";
        }
        catch (Exception ex) { MessageBox.Show("Không tải được sản phẩm: " + ex.Message, "An Lạc", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private sealed class ProductRow { public int ProductId { get; set; } public string Barcode { get; set; } = ""; public string ProductName { get; set; } = ""; public decimal Price { get; set; } public int StockQuantity { get; set; } public string CategoryName { get; set; } = ""; }
}
