using Microsoft.EntityFrameworkCore;
using WalletFlow.API.Model;

namespace WalletFlow.API
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        // Estas propiedades representan las tablas en tu base de datos
        public DbSet<User> Users => Set<User>();
        public DbSet<Expense> Expenses => Set<Expense>();
    }
}
