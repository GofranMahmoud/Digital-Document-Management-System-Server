using Microsoft.EntityFrameworkCore;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Domain.Entities.Departments;
using OnboardingSystem.Domain.Entities.Documents;
using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Entities.Notifications;
using OnboardingSystem.Domain.Entities.Roles;
using OnboardingSystem.Domain.Entities.TaskTemplates;
using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Infrastructure.Database;

public class OnboardingDbContext : DbContext, IOnboardingDbContext
{

    public OnboardingDbContext()
    {
    }
    public OnboardingDbContext(DbContextOptions<OnboardingDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;

    public DbSet<TaskTemplate> TaskTemplates { get; set; } = null!;
    public DbSet<EmployeeTask> EmployeeTasks { get; set; } = null!;

    public DbSet<Document> Documents { get; set; } = null!;
    public DbSet<DocumentComment> DocumentComments { get; set; } = null!;

    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUserAndRoles(modelBuilder);
        ConfigureDepartments(modelBuilder);
        ConfigureTasks(modelBuilder);
        ConfigureDocuments(modelBuilder);
        ConfigureDocumentComments(modelBuilder);
        ConfigureNotifications(modelBuilder);
    }

    private static void ConfigureUserAndRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Role>()
            .HasData(
                new Role { Id = 1, Name = "HR", Description = "HR staff" },
                new Role { Id = 2, Name = "Employee", Description = "Employee" },
                new Role { Id = 3, Name = "Admin", Description = "System administrator" }
            );

        modelBuilder.Entity<User>().HasData(
        new User
        {
            Id = 1,
            FirstName = "HR",
            SecondName = "",
            ThirdName = "",
            LastName = "HR",
            Email = "hr@gmail.com",
            PhoneNumber = "123",
            PasswordHash = "AQAAAAIAAYagAAAAEDk7KgHE7w/4V6Pypl0hvQ8HCVsddbENHpVXazNheXenhN6Glv+u0BQ1KQwgI+/9bg==",
            RoleId = 1,
            IsActive = true,
            IsFirstLogin = true,
            CreatedAt = new DateTime(2025, 12, 15)
        },
        new User
        {
            Id = 2,
            FirstName = "Admin",
            SecondName = "",
            ThirdName = "",
            LastName = "Admin",
            Email = "admin@gmail.com",
            PhoneNumber = "111",
            PasswordHash = "AQAAAAIAAYagAAAAEET++3PZJJ5798gpwqI9LvpSq56832+JXoZXfZx1iwXt2AUlo87/HDnn9nPXsNfXZw==",
            RoleId = 3,
            IsActive = true,
            IsFirstLogin = true,
            CreatedAt = new DateTime(2025, 12, 15)
        },
         new User
        {
        Id = 3,
        FirstName = "Employee",
        SecondName = "",
        ThirdName = "",
        LastName = "Employee",
        Email = "employee@gmail.com",
        PhoneNumber = "222",
        PasswordHash = "AQAAAAIAAYagAAAAEHrXN6HaARKDoQdTzT95WdWhhqg0T66FrxhZExTrnEI8OAezxxwvGsrk9wdVZ2kQFA==",
        RoleId = 2,
        IsActive = true,
        IsFirstLogin = true,
        CreatedAt = new DateTime(2025, 12, 15)
         }
        );

    }

    private static void ConfigureDepartments(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>()
            .HasMany(d => d.Employees)
            .WithOne(u => u.Department)
            .HasForeignKey(u => u.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureTasks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmployeeTask>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EmployeeTask>()
            .HasOne(t => t.TaskTemplate)
            .WithMany(tt => tt.EmployeeTasks)
            .HasForeignKey(t => t.TaskTemplateId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureDocuments(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>()
            .HasOne(d => d.EmployeeTask)
            .WithMany(t => t.Documents)
            .HasForeignKey(d => d.EmployeeTaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureDocumentComments(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DocumentComment>()
            .HasOne(dc => dc.Document)
            .WithMany(d => d.Comments)
            .HasForeignKey(dc => dc.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DocumentComment>()
            .HasOne(dc => dc.CommentedByUser)
            .WithMany()
            .HasForeignKey(dc => dc.CommentedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureNotifications(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.RecipientUser)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.RecipientUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}