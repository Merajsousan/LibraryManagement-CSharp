using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Member : Person
    {
        [Required]
        public string? MembershipNumber { get; set; }
        [Required]
        public DateTime MembershipDate { get; set; }
        [Required]
        public DateTime? ExpiryDate { get; set; }

        [ConcurrencyCheck]
        public double TotalPenalty { get; set; } = 0;       

        public bool IsActive => ExpiryDate >= DateTime.Now;
        public string MemberInfo => FullName + " -- " + MembershipNumber;


        #region Relations
        public List<BorrowTransaction> Borrowings { get; set; } = new();
        public List<DeskReservation> DeskReservations { get; set; } = new();
        #endregion
    }
}
