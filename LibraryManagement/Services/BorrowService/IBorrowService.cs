using LibraryManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Services.BorrowingService
{
    public interface IBorrowService
    {
        IEnumerable<BorrowedItem> GetActiveBorrowedItems();
        IEnumerable<BorrowedItem> GetBorrowsHistory();
        BorrowedItem GetBorrowedItemById(int itemId);
        bool BorrowBooks(int memberId,List<int> bookIds ,DateTime borrowDate, out string message , out List<int> unavailableBookIds , out List<int> bookIdsToBorrow);
        bool ReturnBook(int borrowItemId ,DateTime returnDate ,out string message);
        List<BorrowedItem> GetMemberActiveBorrowings(int memberId);
        bool CheckMemberStatus(int memberId);
        bool IsBookAvailable(int bookId);
        bool ExtendBorrow(int borrowItemId , int daysToExtend, out string message);
    }
}
