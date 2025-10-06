using LibraryManagement.Utilities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class User : Person
    {
        //public string? UserName { get; set; }
        [Required]
        public string? EmployeeCode { get; set; }
        [Required]
        public string? Password { get; set; }
        [Required]
        public DateTime HiredDate { get; set; }
        public Role Role { get; set; }


    }
}
