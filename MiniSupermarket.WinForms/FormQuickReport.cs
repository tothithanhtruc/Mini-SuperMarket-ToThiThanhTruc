using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short, Width = 160 };
    private readonly Label orders = new() { Text = "Tổng số hóa đơn: —", AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    private readonly Label revenue = new() { Text = "Tổng doanh thu: —", AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    private readonly Label bestSeller = new() { Text = "Mặt hàng bán chạy nhất: —", AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    public FormQuickReport()
    {
        Text = "Báo cáo nhanh An Lạc"; BackColor = Color.White; Padding = new Padding(24);
        var title = new Label { Text = "BÁO CÁO DOANH THU SIÊU THỊ CHAY AN LẠC", Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoSize = true, Location = new Point(25, 25) };
        var run = new Button { Text = "Xem báo cáo", Location = new Point(210, 82), AutoSize = true }; run.Click += async (_, _) => await LoadReport();
        date.Location = new Point(28, 82);
        var cards = new FlowLayoutPanel { Location = new Point(25, 145), Size = new Size(900, 180), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        foreach (var label in new[] { orders, revenue, bestSeller }) { label.Margin = new Padding(12); label.AutoSize = true; cards.Controls.Add(label); }
        Controls.Add(title); Controls.Add(date); Controls.Add(run); Controls.Add(cards);
    }
    private async Task LoadReport()
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"reports/quick?date={date.Value:yyyy-MM-dd}"); req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            using var res = await ApiClientService.Client.SendAsync(req); res.EnsureSuccessStatusCode();
            var data = await res.Content.ReadFromJsonAsync<ReportDto>() ?? new();
            orders.Text = $"Tổng số hóa đơn: {data.TotalOrders}"; revenue.Text = $"Tổng doanh thu: {data.TotalRevenue:N0} ₫"; bestSeller.Text = $"Mặt hàng bán chạy nhất: {data.BestSeller ?? "Chưa có dữ liệu"}";
        }
        catch (Exception ex) { MessageBox.Show("Không tải được báo cáo: " + ex.Message, "An Lạc"); }
    }
    private sealed class ReportDto { public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public string? BestSeller { get; set; } }
}
