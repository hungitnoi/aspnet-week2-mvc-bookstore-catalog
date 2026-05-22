using AspNetWeek2.Mvc.Models;
using AspNetWeek2.Mvc.ViewModels;

namespace AspNetWeek2.Mvc.Services;

public class BookService
{
    // Tạo danh sách dữ liệu mẫu (Mock data) gồm 6 cuốn sách với đầy đủ trạng thái kho
    private readonly List<Book> _books = new()
    {
        new Book
        {
            Id = 1,
            Isbn = "978-604-1-0234-5",
            Title = "Dế Mèn Phiêu Lưu Ký",
            Category = "Văn học Việt Nam",
            Publisher = "NXB Kim Đồng",
            UnitPrice = 55000,
            Quantity = 45,
            MinStock = 10,
            LastUpdatedAt = new DateTime(2025, 5, 20, 8, 30, 0)
        },
        new Book
        {
            Id = 2,
            Isbn = "978-604-56-7891-2",
            Title = "Đắc Nhân Tâm",
            Category = "Kỹ năng sống",
            Publisher = "NXB Tổng Hợp TPHCM",
            UnitPrice = 86000,
            Quantity = 8,
            MinStock = 15,
            LastUpdatedAt = new DateTime(2025, 5, 21, 14, 15, 0)
        },
        new Book
        {
            Id = 3,
            Isbn = "978-604-3-4567-8",
            Title = "Giáo Trình Cấu Trúc Dữ Liệu Và Giải Thuật",
            Category = "Công nghệ thông tin",
            Publisher = "NXB Giáo Dục",
            UnitPrice = 120000,
            Quantity = 0,
            MinStock = 5,
            LastUpdatedAt = new DateTime(2025, 5, 18, 10, 0, 0)
        },
        new Book
        {
            Id = 4,
            Isbn = "978-604-9-1234-5",
            Title = "Thần Thoại Hy Lạp",
            Category = "Văn học thế giới",
            Publisher = "NXB Trẻ",
            UnitPrice = 150000,
            Quantity = 22,
            MinStock = 8,
            LastUpdatedAt = new DateTime(2025, 5, 22, 16, 45, 0)
        },
        new Book
        {
            Id = 5,
            Isbn = "978-604-2-9876-4",
            Title = "Nhà Giả Kim",
            Category = "Tiểu thuyết",
            Publisher = "NXB Hội Nhà Văn",
            UnitPrice = 79000,
            Quantity = 3,
            MinStock = 10,
            LastUpdatedAt = new DateTime(2025, 5, 19, 11, 20, 0)
        },
        new Book
        {
            Id = 6,
            Isbn = "978-604-7-5555-1",
            Title = "Lược Sử Thời Gian",
            Category = "Khoa học vũ trụ",
            Publisher = "NXB Trẻ",
            UnitPrice = 135000,
            Quantity = 12,
            MinStock = 4,
            LastUpdatedAt = new DateTime(2025, 5, 22, 09, 0, 0)
        }
    };

    public List<Book> GetAll()
    {
        return _books;
    }

    public Book? GetById(int id)
    {
        return _books.FirstOrDefault(b => b.Id == id);
    }

    public BookStatsViewModel GetStats()
    {
        var totalBooks = _books.Count;
        var totalQuantity = _books.Sum(b => b.Quantity);
        var totalInventoryValue = _books.Sum(b => b.UnitPrice * b.Quantity);
        var outOfStockCount = _books.Count(b => b.Quantity <= 0);
        var needReorderCount = _books.Count(b => b.Quantity > 0 && b.Quantity <= b.MinStock);

        return new BookStatsViewModel
        {
            TotalBooks = totalBooks,
            TotalQuantity = totalQuantity,
            TotalInventoryValue = totalInventoryValue,
            OutOfStockCount = outOfStockCount,
            NeedReorderCount = needReorderCount
        };
    }
}