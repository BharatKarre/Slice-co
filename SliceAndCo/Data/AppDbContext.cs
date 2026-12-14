using SliceAndCo.Models;
using Microsoft.EntityFrameworkCore;

namespace SliceAndCo.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
    {
        public DbSet<UserModel> Users { get; set; }
        public DbSet<AddressModel> Addresses { get; set; }
    }
}
