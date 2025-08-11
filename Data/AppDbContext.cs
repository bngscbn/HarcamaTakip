using HarcamaTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace HarcamaTakip.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Expense> Expenses { get; set; }
    }
}