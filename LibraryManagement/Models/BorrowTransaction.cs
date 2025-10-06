using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class BorrowTransaction
    {
        [Key]
        public int TransactionId { get; set; }
        [Required(ErrorMessage = "TransactionDate is required")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public bool IsActive => BorrowedItems.Any(i => i.ReturnDate == null);

        #region Relations
        [ForeignKey("Member")]
        public int MemberId { get; set; }
        public Member? Member { get; set; } 
          
        [Required(ErrorMessage = "There should be at least 1 item to borrow")]
        public List<BorrowedItem> BorrowedItems { get; set; } = new();
        #endregion
    }
}
