using ControllerActionAndValidation.Interfaces;
using ControllerActionAndValidation.Reposotaries;
using ControllerActionAndValidation.Models;

namespace ControllerActionAndValidation.Services
{
    public class BookService : IBookService
    {
        public List<BookViewModel> GetBooks()
        {
           var books= MapForBookToBookViewModel(BookDb.GetAllBooks());
            return books;
        }
        public List<BookViewModel> MapForBookToBookViewModel(List<Book> source)
        {
            List<BookViewModel> BookDbForViewModel = new List<BookViewModel>();
            foreach(var book in source)
            {
                BookViewModel bookViewModel = new();
                bookViewModel.Id = book.Id;
                bookViewModel.Author = book.Author;
                bookViewModel.Price = book.Price;
                bookViewModel.Title = book.Title;
                BookDbForViewModel.Add(bookViewModel);
            }
            return BookDbForViewModel;
        }
        public List<Book> MapForBookViewModelToBook(List<BookViewModel> source)
        {
            List<Book> BookDbForBook = new List<Book>();
            foreach (var book in source)
            {
                Book books = new();
                book.Id = book.Id;
                book.Author = book.Author;
                book.Price = book.Price;
                book.Title = book.Title;
                BookDbForBook.Add(books);
            }
            return BookDbForBook;
        }
        public BookViewModel BookToBookviewModelObject(Book book)
        {
            BookViewModel bookViewModel = new BookViewModel();
            bookViewModel.Id = book.Id;
            bookViewModel.Author = book.Author;
            bookViewModel.Price = book.Price;
            bookViewModel.Title = book.Title;
            return bookViewModel;
        }
        public Book BookViewModelToBook(BookViewModel bookViewModel)
        {
            Book book = new();
            book.Author = bookViewModel.Author;
            book.Price = bookViewModel.Price;
            book.Title = bookViewModel.Title;
            book.Id = bookViewModel.Id;
            return book;
        }
       
    }
}
