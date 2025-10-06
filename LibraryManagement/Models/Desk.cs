using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Desk
    {
        [Key]
        public int DeskId { get; set; }
        [Required(ErrorMessage = "DeskCode is required")]
        public string? DeskCode { get; set; }
        public string ColorCode
        {
            get => Color.ToArgb().ToString();
            set => Color = Color.FromArgb(int.Parse(value));
        }
        [NotMapped]
        public Color Color { get; set; } 
        public bool IsActive { get; set; } 
        public int Capacity { get; set; }
        public string? DeskLocation { get; set; }

        #region Relations
        //public int DeskLocId { get; set; }
        //public DeskLocation DeskLocation { get; set; } = new();
        public List<DeskReservation> DeskReservations { get; set; } = new();
        #endregion
    }
}
