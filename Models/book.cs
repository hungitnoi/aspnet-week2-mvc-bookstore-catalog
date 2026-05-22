namespace AspNetWeek2.Mvc.Models;

public class Book
{
    public int Id { get; set; }

    public string Isbn { get; set; } = ""; // Mã chuẩn quốc tế của sách (Thay cho SKU)

    public string Title { get; set; } = ""; // Tên sách (Thay cho Name)

    public string Category { get; set; } = ""; // Thể loại sách

    public string Publisher { get; set; } = ""; // Nhà xuất bản (Thay cho Supplier)

    public decimal UnitPrice { get; set; } // Giá bìa

    public int Quantity { get; set; } // Số lượng trong kho

    public int MinStock { get; set; } // Mức tồn kho tối thiểu

    public DateTime LastUpdatedAt { get; set; } // Ngày cập nhật kho gần nhất
}