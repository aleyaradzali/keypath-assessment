using EmployeeDirectory.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(100);
            entity.Property(e => e.HireDate).IsRequired();
            entity.Property(e => e.CreatedOn).IsRequired();
            entity.Property(e => e.ModifiedOn).IsRequired();
        });

        // Seed sample data
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, Name = "Sarah Johnson", Email = "sarah.johnson@company.com", Department = "Engineering", Role = "Senior Software Engineer", HireDate = new DateTime(2020, 3, 15), CreatedOn = new DateTime(2020, 3, 15), ModifiedOn = new DateTime(2020, 3, 15) },
            new Employee { Id = 2, Name = "Michael Chen", Email = "michael.chen@company.com", Department = "Engineering", Role = "Software Engineer", HireDate = new DateTime(2021, 6, 1), CreatedOn = new DateTime(2021, 6, 1), ModifiedOn = new DateTime(2021, 6, 1) },
            new Employee { Id = 3, Name = "Emily Rodriguez", Email = "emily.rodriguez@company.com", Department = "Product", Role = "Product Manager", HireDate = new DateTime(2019, 11, 20), CreatedOn = new DateTime(2019, 11, 20), ModifiedOn = new DateTime(2019, 11, 20) },
            new Employee { Id = 4, Name = "David Kim", Email = "david.kim@company.com", Department = "Design", Role = "UI/UX Designer", HireDate = new DateTime(2022, 1, 10), CreatedOn = new DateTime(2022, 1, 10), ModifiedOn = new DateTime(2022, 1, 10) },
            new Employee { Id = 5, Name = "Lisa Thompson", Email = "lisa.thompson@company.com", Department = "HR", Role = "HR Manager", HireDate = new DateTime(2018, 5, 7), CreatedOn = new DateTime(2018, 5, 7), ModifiedOn = new DateTime(2018, 5, 7) },
            new Employee { Id = 6, Name = "James Wilson", Email = "james.wilson@company.com", Department = "Engineering", Role = "DevOps Engineer", HireDate = new DateTime(2021, 9, 14), CreatedOn = new DateTime(2021, 9, 14), ModifiedOn = new DateTime(2021, 9, 14) },
            new Employee { Id = 7, Name = "Amanda Foster", Email = "amanda.foster@company.com", Department = "Marketing", Role = "Marketing Specialist", HireDate = new DateTime(2022, 4, 3), CreatedOn = new DateTime(2022, 4, 3), ModifiedOn = new DateTime(2022, 4, 3) },
            new Employee { Id = 8, Name = "Robert Patel", Email = "robert.patel@company.com", Department = "Finance", Role = "Financial Analyst", HireDate = new DateTime(2020, 8, 22), CreatedOn = new DateTime(2020, 8, 22), ModifiedOn = new DateTime(2020, 8, 22) },
            new Employee { Id = 9, Name = "Natalie Brown", Email = "natalie.brown@company.com", Department = "Product", Role = "Business Analyst", HireDate = new DateTime(2023, 2, 6), CreatedOn = new DateTime(2023, 2, 6), ModifiedOn = new DateTime(2023, 2, 6) },
            new Employee { Id = 10, Name = "Kevin Martinez", Email = "kevin.martinez@company.com", Department = "Engineering", Role = "Junior Software Engineer", HireDate = new DateTime(2023, 7, 17), CreatedOn = new DateTime(2023, 7, 17), ModifiedOn = new DateTime(2023, 7, 17) },
            new Employee { Id = 11, Name = "Olivia Scott", Email = "olivia.scott@company.com", Department = "Design", Role = "Graphic Designer", HireDate = new DateTime(2022, 10, 25), CreatedOn = new DateTime(2022, 10, 25), ModifiedOn = new DateTime(2022, 10, 25) },
            new Employee { Id = 12, Name = "Daniel Lee", Email = "daniel.lee@company.com", Department = "HR", Role = "Recruiter", HireDate = new DateTime(2021, 3, 8), CreatedOn = new DateTime(2021, 3, 8), ModifiedOn = new DateTime(2021, 3, 8) },
            new Employee { Id = 13, Name = "Sophia Wang", Email = "sophia.wang@company.com", Department = "Marketing", Role = "Content Strategist", HireDate = new DateTime(2020, 12, 1), CreatedOn = new DateTime(2020, 12, 1), ModifiedOn = new DateTime(2020, 12, 1) },
            new Employee { Id = 14, Name = "Ethan Harris", Email = "ethan.harris@company.com", Department = "Finance", Role = "Accountant", HireDate = new DateTime(2019, 4, 15), CreatedOn = new DateTime(2019, 4, 15), ModifiedOn = new DateTime(2019, 4, 15) },
            new Employee { Id = 15, Name = "Isabella Clark", Email = "isabella.clark@company.com", Department = "Engineering", Role = "QA Engineer", HireDate = new DateTime(2022, 7, 11), CreatedOn = new DateTime(2022, 7, 11), ModifiedOn = new DateTime(2022, 7, 11) }
        );
    }
}
