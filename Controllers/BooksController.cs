using AspNetWeek2.Mvc.Models;
using AspNetWeek2.Mvc.Services;
using AspNetWeek2.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AspNetWeek2.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    public IActionResult Index()
    {
        var books = _bookService.GetAll().Select(ToListItemViewModel).ToList();
        return View(books);
    }

    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound($"Không tìm thấy sách có id = {id}");
        
        var viewModel = ToDetailViewModel(book);
        return View(viewModel);
    }

    public IActionResult Stats()
    {
        var stats = _bookService.GetStats();
        return View(stats);
    }

    public IActionResult Welcome()
    {
        return Content("Welcome to ASP.NET Core MVC Lab02");
    }

    public IActionResult BookJson()
    {
        var books = _bookService.GetAll().Select(book => new {
            book.Id, book.Isbn, book.Title, book.Category, book.UnitPrice, book.Quantity
        });
        return Json(books);
    }

    public IActionResult GoToList()
    {
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Force404()
    {
        return NotFound("Đây là response 404 demo từ action Force404.");
    }

    private static BookListItemViewModel ToListItemViewModel(Book book)
    {
        return new BookListItemViewModel {
            Id = book.Id, Isbn = book.Isbn, Title = book.Title, Category = book.Category, 
            UnitPrice = book.UnitPrice, Quantity = book.Quantity, MinStock = book.MinStock
        };
    }

    private static BookDetailViewModel ToDetailViewModel(Book book)
    {
        return new BookDetailViewModel {
            Id = book.Id, Isbn = book.Isbn, Title = book.Title, Category = book.Category, 
            Publisher = book.Publisher, UnitPrice = book.UnitPrice, Quantity = book.Quantity, 
            MinStock = book.MinStock, LastUpdatedAt = book.LastUpdatedAt
        };
    }
}