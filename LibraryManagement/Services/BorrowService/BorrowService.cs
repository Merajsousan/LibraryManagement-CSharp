    using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Utilities.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Services.BorrowingService
{
    public class BorrowService : IBorrowService
    {
        private readonly LibraryDbContext _context;
        private const int _borrowedItemsLimit = 3;
        private const int _borrowDurationDays = 21;
        private const int _penaltyPerDay = 2000;


        public BorrowService(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<BorrowedItem> GetActiveBorrowedItems()
        {
            var activeBorrows = _context.BorrowedItems.Where(b => b.Status != BorrowStatus.Returned)
            .Include(b => b.Book)
            .Include(b => b.BorrowTransaction)
            .ThenInclude(b => b.Member)
            .ToList();

            foreach (var item in activeBorrows)
            {
                item.Status = item.IsOverdue ? BorrowStatus.Overdue : BorrowStatus.Active; 
            }
            _context.SaveChanges();
            return activeBorrows;
        }

        public IEnumerable<BorrowedItem> GetBorrowsHistory()
        {
            var borrowHistory = _context.BorrowedItems.Where(b => b.Status == BorrowStatus.Returned || b.Status == BorrowStatus.Lost)
                .Include(b => b.Book)
                .Include(b => b.BorrowTransaction)
                .ThenInclude(b => b.Member)
                .ToList();
            return borrowHistory;
        }

        public BorrowedItem GetBorrowedItemById(int itemId)
        {
            var borrowedItem = _context.BorrowedItems
                .Include(b => b.BorrowTransaction)
                .ThenInclude(t => t.Member)
                .Include(b => b.Book)
                .FirstOrDefault(b => b.Id == itemId);
            return borrowedItem;
        }

        public bool BorrowBooks(int memberId, List<int> bookIds, DateTime borrowDate, out string message,
            out List<int> unavailableBookIds , out List<int> bookIdsToBorrow)
        {
            message = string.Empty;
            unavailableBookIds = new List<int>();
            bookIdsToBorrow = new List<int>();
            bool memberStatus = CheckMemberStatus(memberId);
            if (!memberStatus)
            {
                message = "This member does not exist or is not approved for book lending!";
                return false;
            }

            if (!bookIds.Any())
            {
                message = "No book has been Selected!";
                return false;
            }

            foreach (var bookId in bookIds)
            {
                bool bookStatus = IsBookAvailable(bookId);
                if (!bookStatus)
                {
                    unavailableBookIds.Add(bookId);
                }
            }

            var availableBookIds = bookIds.Except(unavailableBookIds).ToList();

            if (!availableBookIds.Any())
            {
                message = "Your selected books don't exist or are not available to lend!";
                return false;
            }

            var activeBorrowings = GetMemberActiveBorrowings(memberId);
            int remainingCapacity = _borrowedItemsLimit - activeBorrowings.Count;
            bookIdsToBorrow = availableBookIds.Take(remainingCapacity).ToList();

            var transaction = new BorrowTransaction
            {
                MemberId = memberId,
                TransactionDate = DateTime.Now
            };

            foreach (var bookId in bookIdsToBorrow)
            {
                transaction.BorrowedItems.Add(new BorrowedItem
                {
                    BookId = bookId,
                    BorrowDate = borrowDate,
                    DueDate = borrowDate.AddDays(_borrowDurationDays),
                    Status = BorrowStatus.Active
                });
            }

            _context.BorrowTransactions.Add(transaction);
            _context.SaveChanges();
            message = "Transaction was successfully recorded!";
            return true;
        }

        public bool ReturnBook(int borrowItemId, DateTime returnDate, out string message)
        {
            message = string.Empty;

            var borrowItem = _context.BorrowedItems.Include(i => i.Book)
                .Include(i => i.BorrowTransaction).FirstOrDefault(i => i.Id == borrowItemId);

            if (borrowItem == null)
            {
                message = "This item could not be found!";
                return false;
            }

            if (borrowItem.ReturnDate.HasValue)
            {
                message = "This book has already been returned!";
                return false;
            }

            borrowItem.ReturnDate = returnDate;
            borrowItem.Status = BorrowStatus.Returned;

            if (returnDate > borrowItem.DueDate)
            {
                var daysLate = (returnDate - borrowItem.DueDate).Days;
                double penalty = daysLate * _penaltyPerDay;
                borrowItem.BorrowTransaction.Member.TotalPenalty += penalty;
            }

            _context.SaveChanges();
            message = $"The Book \'{borrowItem.Book.BookTitle}\' has successfully returned in \'{returnDate}\'!";
            return true;
        }

        public List<BorrowedItem> GetMemberActiveBorrowings(int memberId)
        {
            var activeItems = _context.BorrowedItems
                .Where(i => i.BorrowTransaction.MemberId == memberId && i.ReturnDate == null).ToList();
            return activeItems;
        }

        public bool CheckMemberStatus(int memberId)
        {
            var member = _context.Members.Find(memberId);
            if (member == null || !member.IsActive)
                return false;

            var memberBorrowedList = GetMemberActiveBorrowings(memberId);
            if (memberBorrowedList.Count >= _borrowedItemsLimit)
                return false;

            if (member.TotalPenalty > 0)
                return false;

            return true;
        }

        public bool IsBookAvailable(int bookId)
        {
            var book = _context.Books.Include(b => b.BorrowHistory).FirstOrDefault(b => b.BookId == bookId);
            if (book == null || !book.IsAvailable)
                return false;
            else
                return true;
        }

        public bool ExtendBorrow(int borrowItemId, int daysToExtend, out string message)
        {
            var borrowItem = _context.BorrowedItems.Include(i => i.Book)
            .Include(i => i.BorrowTransaction).FirstOrDefault(i => i.Id == borrowItemId);

            if (borrowItem == null)
            {
                message = "Item could not be found!";
                return false;
            }

            borrowItem.DueDate = borrowItem.DueDate.AddDays(daysToExtend);
            _context.SaveChanges();

            message = $"The borrow item \'{borrowItem.Book.BookTitle}\' has successfully extended until {borrowItem.DueDate} for member " +
                $"\'{borrowItem.BorrowTransaction.Member.FullName}\'";
            return true;
        }

    }
}
