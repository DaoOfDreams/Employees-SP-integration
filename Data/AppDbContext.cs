using EmployeeSP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace EmployeeSP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id=1,Name="Navneet",Salary=55000,Department="AI"},
                new Employee { Id = 2, Name = "Navneet", Salary = 55000, Department = "AI" },
                new Employee { Id = 3, Name = "Ujjwal", Salary = 55000, Department = "IT" },
                new Employee { Id = 4, Name = "Bob", Salary = 15000, Department = "HR" },
                new Employee { Id = 5, Name = "Rob", Salary = 49000, Department = "HR" }
                );

        }

    }
}
