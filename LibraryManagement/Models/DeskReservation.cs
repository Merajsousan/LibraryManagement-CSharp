using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class DeskReservation
    {
        [Key]
        public int ReservationId { get; set; }
        [Required(ErrorMessage = "ReservationDate is required")]
        public DateTime ReservationDate { get; set; }

        #region Relations
        [ForeignKey("Member")]
        public int MemberId { get; set; }
        public Member Member { get; set; } = new();

        [ForeignKey("Desk")]
        public int DeskId { get; set; }
        public Desk Desk { get; set; } = new();

        #endregion
    }
}
