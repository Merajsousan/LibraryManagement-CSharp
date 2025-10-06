using LibraryManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Services.BookService
{
    public interface IBookService
    {
        IEnumerable<Book> GetAllBooks();
        IEnumerable<Book> GetAvailableBooks();
        Book GetBookById(int? bookId);
        void AddBook(Book book);
        void UpdateBook(int bookId);
        void RemoveBook(int bookId);
    }
}
