using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class LibraryDbContext : DbContext
    {
       
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseSqlServer("Server=Meraj;Database=LibraryManagement_Db;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;");
                }
            }


        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BorrowTransaction> BorrowTransactions { get; set; }
        public DbSet<BorrowedItem> BorrowedItems { get; set; }
        public DbSet<Desk> Desks { get; set; }
        public DbSet<DeskReservation> DeskReservations { get; set; }
        public DbSet<User> Users { get; set; }

    }
}
