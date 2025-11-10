 using ControllerActionAndValidation.Interfaces;
using ControllerActionAndValidation.Models;
using ControllerActionAndValidation.Reposotaries;
using Microsoft.AspNetCore.Mvc;
using ControllerActionAndValidation.Services;

namespace Library_Mangment_System.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Books()
        {
            try
            {
                var books = _bookService.GetBooks();
                return View(books);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading books: {ex.Message}");
                ViewBag.ErrorMessage = "Something went wrong while loading books.";
                return View(new List<BookViewModel>());
            }
        }

        public IActionResult Edit(int BookId)
        {
            try
            {
                var allBooks = BookDb.GetAllBooks();
                var selectedBook = allBooks.Find(b => b.Id == BookId);

                if (selectedBook == null)
                {
                    ViewBag.ErrorMessage = "Book not found.";
                    return RedirectToAction("Books");
                }

                var selectedBookViewModel = _bookService.BookToBookviewModelObject(selectedBook);
                return View(selectedBookViewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading book for edit: {ex.Message}");
                ViewBag.ErrorMessage = "An error occurred while trying to edit the book.";
                return RedirectToAction("Books");
            }
        }

        [HttpPost]
        public IActionResult Update(BookViewModel bookViewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var book = _bookService.BookViewModelToBook(bookViewModel);
                    BookDb.Update(book);
                    return RedirectToAction("Books");
                }

                ViewBag.ErrorMessage = "Invalid data provided.";
                return View(bookViewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating book: {ex.Message}");
                ViewBag.ErrorMessage = "An error occurred while updating the book.";
                return View(bookViewModel);
            }
        }

        [HttpGet]
        public IActionResult AddBook()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var count = _bookService.GetBooks().Count;
                    book.Id = count + 1;
                    BookDb.Add(book);
                    return RedirectToAction("Books");
                }

                ViewBag.ErrorMessage = "Please fill all required fields correctly.";
                return View(book);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding book: {ex.Message}");
                ViewBag.ErrorMessage = "An unexpected error occurred while adding the book.";
                return View(book);
            }
        }
        public IActionResult Delete(int BookId)
        {
            BookDb.Delete(BookId);
            return RedirectToAction("Books");
        }
    }

}
