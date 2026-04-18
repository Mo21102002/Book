using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Book.DPContext
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Models.Books> Books { get; set; }
        public DbSet<Models.Author> Authors { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=EF01G01; Trusted_Connection=True; TrustServerCertificate=True;");
        }
    }
}
