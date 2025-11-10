using ControllerActionAndValidation.Models;

namespace ControllerActionAndValidation.Interfaces
{
    public interface IBookService
    {
        public List<BookViewModel> GetBooks();
        public List<BookViewModel> MapForBookToBookViewModel(List<Book> source);
        public BookViewModel BookToBookviewModelObject(Book book);
        public Book BookViewModelToBook(BookViewModel bookViewModel);
    }
}

