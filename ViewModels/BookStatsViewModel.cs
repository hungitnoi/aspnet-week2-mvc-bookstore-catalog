namespace AspNetWeek2.Mvc.ViewModels;

public class BookStatsViewModel
{
    public int TotalBooks { get; set; } // Tổng số đầu sách khác nhau
    public int TotalQuantity { get; set; } // Tổng số cuốn sách trong kho
    public decimal TotalInventoryValue { get; set; } // Tổng vốn hàng tồn kho
    public int OutOfStockCount { get; set; } // Số đầu sách đã hết
    public int NeedReorderCount { get; set; } // Số đầu sách cần nhập gấp

    public string TotalInventoryValueText => $"{TotalInventoryValue:N0} VND";
}