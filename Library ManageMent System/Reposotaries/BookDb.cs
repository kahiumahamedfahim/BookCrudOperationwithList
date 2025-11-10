using ControllerActionAndValidation.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ControllerActionAndValidation.Reposotaries
{
    public  static class BookDb
    {
        private static List<Book> _books = new List<Book>
{
    new Book { Id = 1, Title = "The Silent Patient", Author = "Alex Michaelides", Price = 14.99m },
    new Book { Id = 2, Title = "Atomic Habits", Author = "James Clear", Price = 18.50m },
    new Book { Id = 3, Title = "The Alchemist", Author = "Paulo Coelho", Price = 12.00m },
    new Book { Id = 4, Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 10.99m },
    new Book { Id = 5, Title = "1984", Author = "George Orwell", Price = 9.50m },
    new Book { Id = 6, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 11.99m },
    new Book { Id = 7, Title = "Pride and Prejudice", Author = "Jane Austen", Price = 8.99m },
    new Book { Id = 8, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Price = 10.25m },
    new Book { Id = 9, Title = "The Hobbit", Author = "J.R.R. Tolkien", Price = 15.75m },
    new Book { Id = 10, Title = "Fahrenheit 451", Author = "Ray Bradbury", Price = 9.99m },
    new Book { Id = 11, Title = "The Road", Author = "Cormac McCarthy", Price = 13.50m },
    new Book { Id = 12, Title = "The Book Thief", Author = "Markus Zusak", Price = 14.20m },
    new Book { Id = 13, Title = "Moby-Dick", Author = "Herman Melville", Price = 11.50m },
    new Book { Id = 14, Title = "Brave New World", Author = "Aldous Huxley", Price = 10.40m },
    new Book { Id = 15, Title = "The Kite Runner", Author = "Khaled Hosseini", Price = 13.99m },
    new Book { Id = 16, Title = "The Girl on the Train", Author = "Paula Hawkins", Price = 12.99m },
    new Book { Id = 17, Title = "Gone Girl", Author = "Gillian Flynn", Price = 13.49m },
    new Book { Id = 18, Title = "Sapiens", Author = "Yuval Noah Harari", Price = 19.99m },
    new Book { Id = 19, Title = "Educated", Author = "Tara Westover", Price = 16.75m },
    new Book { Id = 20, Title = "The Subtle Art of Not Giving a F*ck", Author = "Mark Manson", Price = 15.00m }
};
        
    

            // CREATE
            public static void Add(Book book)
            {
                try
                {
                    if (book == null)
                        throw new ArgumentNullException(nameof(book), "Book cannot be null.");

                    _books.Add(book);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error adding book: {ex.Message}");
                    // Optionally: log to a file or rethrow
                }
            }

            // READ
            public static List<Book> GetAllBooks()
            {
                try
                {
                    return _books;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving books: {ex.Message}");
                    return new List<Book>(); // return empty list if error occurs
                }
            }

            // UPDATE
            public static void Update(Book book)
            {
                try
                {
                    var selectedBook = _books.FirstOrDefault(b => b.Id == book.Id);

                    if (selectedBook == null)
                        throw new Exception($"Book with ID {book.Id} not found.");

                    selectedBook.Author = book.Author;
                    selectedBook.Title = book.Title;
                    selectedBook.Price = book.Price;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error updating book: {ex.Message}");
                }
            }

            // DELETE
            public static void Delete(int id)
            {
                try
                {
                    var selectedBook = _books.Find(b => b.Id == id);
                    if (selectedBook == null)
                        throw new Exception($"Book with ID {id} not found.");

                    _books.Remove(selectedBook);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting book: {ex.Message}");
                }
            }
        }

    }

