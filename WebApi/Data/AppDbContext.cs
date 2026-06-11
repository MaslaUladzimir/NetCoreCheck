using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments => Set<Department>();

        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasIndex(d => d.Name).IsUnique();

                entity.HasMany(d => d.Employees)
                    .WithOne(e => e.Department)
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.LastName);
            });

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Engineering", Location = "Building A" },
                new Department { Id = 2, Name = "Human Resources", Location = "Building B" },
                new Department { Id = 3, Name = "Sales", Location = "Building C" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@example.com", HireDate = new DateTime(2021, 3, 15), DepartmentId = 1 },
                new Employee { Id = 2, FirstName = "Bob", LastName = "Smith", Email = "bob.smith@example.com", HireDate = new DateTime(2020, 7, 1), DepartmentId = 1 },
                new Employee { Id = 3, FirstName = "Carol", LastName = "Williams", Email = "carol.williams@example.com", HireDate = new DateTime(2022, 1, 10), DepartmentId = 2 },
                new Employee { Id = 4, FirstName = "David", LastName = "Brown", Email = "david.brown@example.com", HireDate = new DateTime(2019, 11, 20), DepartmentId = 3 },
                new Employee { Id = 5, FirstName = "Eve", LastName = "Davis", Email = "eve.davis@example.com", HireDate = new DateTime(2023, 5, 5), DepartmentId = 3 }
            );
        }
    }
}
