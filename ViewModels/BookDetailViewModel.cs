namespace AspNetWeek2.Mvc.ViewModels;

public class BookDetailViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Publisher { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    public string PriceText => $"{UnitPrice:N0} VND";
    public decimal InventoryValue => UnitPrice * Quantity;
    public string InventoryValueText => $"{InventoryValue:N0} VND";
    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");

    public string StockStatus
    {
        get
        {
            if (Quantity <= 0) return "Hết hàng";
            if (Quantity <= MinStock) return "Cần nhập thêm";
            return "Còn hàng";
        }
    }

    // Đưa ra gợi ý nhập hàng chi tiết cho nhân viên kho
    public string ReorderSuggestion
    {
        get
        {
            if (Quantity <= 0) return "Cần nhập sách ngay vì tiêu đề này đã hết hàng.";
            if (Quantity <= MinStock) return $"Nên nhập thêm. Tồn kho hiện tại chỉ còn {Quantity} cuốn, mức tối thiểu là {MinStock}.";
            return "Tồn kho đang ổn định, chưa cần nhập thêm.";
        }
    }
}