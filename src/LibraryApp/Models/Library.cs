using System.Collections.Generic;

namespace LibraryApp.Models
{
    public class Library
    {
        public List<Book> Books { get; set; } = new List<Book>();

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void ShowAllBooks()
        {
            foreach (var book in Books)
            {
                book.DisplayInfo();
            }
        }
    }
}