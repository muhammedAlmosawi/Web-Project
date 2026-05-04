using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebProject2.Models;

namespace WebProject2.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
		public DbSet<Employee> Employees { get; set; }
		public DbSet<Department> Departments { get; set; }
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<WebProject2.Models.Employee> Employee { get; set; } = default!;
    }
}
