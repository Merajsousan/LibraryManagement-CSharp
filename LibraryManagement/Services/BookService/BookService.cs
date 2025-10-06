using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Services.BookService
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _context.Books.Include(b => b.BorrowHistory).ToList();
        }

        public IEnumerable<Book> GetAvailableBooks()
        {
            var books = _context.Books.Include(b => b.BorrowHistory).ToList();
            var availableBooks = books.Where(b => b.IsAvailable).ToList();
            return availableBooks;
        }

        public Book GetBookById(int? bookId)
        {
            if (!bookId.HasValue)
                return null;

            var book = _context.Books.Find(bookId);
            return book;
        }

        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBook(int bookId)
        {
            var book = GetBookById(bookId);
            if (book != null)
            {
                _context.Books.Update(book);
                _context.SaveChanges();
            }
        }

        public void RemoveBook(int bookId)
        {
            var book = GetBookById(bookId);
            if(book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
    }
}
