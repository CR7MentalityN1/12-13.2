using LibraryApp.Models;

namespace LibraryApp.Services
{
    public class LibraryService
    {
        public void BorrowBook(Book book)
        {
            if (book.IsAvailable)
            {
                book.IsAvailable = false;
                System.Console.WriteLine($"Вы взяли книгу: {book.Title}");
            }
            else
            {
                System.Console.WriteLine($"Книга {book.Title} уже занята.");
            }
        }
    }
} 