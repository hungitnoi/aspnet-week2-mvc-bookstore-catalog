namespace AspNetWeek2.Mvc.ViewModels;

public class BookListItemViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }

    // Tự động định dạng giá tiền dạng hiển thị
    public string PriceText => $"{UnitPrice:N0} VND";

    // Tính tổng giá trị tồn kho của đầu sách này
    public decimal InventoryValue => UnitPrice * Quantity;
    public string InventoryValueText => $"{InventoryValue:N0} VND";

    // Logic xử lý trạng thái kho hàng
    public string StockStatus
    {
        get
        {
            if (Quantity <= 0) return "Hết hàng";
            if (Quantity <= MinStock) return "Cần nhập thêm";
            return "Còn hàng";
        }
    }

    // Trả về class CSS tương ứng để hiển thị màu sắc badge (nhãn)
    public string StockStatusClass
    {
        get
        {
            if (Quantity <= 0) return "badge badge-danger";
            if (Quantity <= MinStock) return "badge badge-warning";
            return "badge badge-success";
        }
    }
}