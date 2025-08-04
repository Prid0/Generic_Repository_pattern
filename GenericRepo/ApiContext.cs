using GenericRepo.Models;
using Microsoft.EntityFrameworkCore;

namespace GenericRepo
{
    public class ApiContext : DbContext
    {
        public ApiContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<users> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
    }
}
