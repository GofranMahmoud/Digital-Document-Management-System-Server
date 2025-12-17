using Microsoft.EntityFrameworkCore;
using OnboardingSystem.Domain.Entities.Departments;
using OnboardingSystem.Domain.Entities.Documents;
using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Entities.Notifications;
using OnboardingSystem.Domain.Entities.Roles;
using OnboardingSystem.Domain.Entities.TaskTemplates;
using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Application.Interfaces.Data;

public interface IOnboardingDbContext
{
    DbSet<User> Users { get; set; }
    DbSet<Role> Roles { get; set; }
    DbSet<Department> Departments { get; set; }

    DbSet<TaskTemplate> TaskTemplates { get; set; }
    DbSet<EmployeeTask> EmployeeTasks { get; set; }

    DbSet<Document> Documents { get; set; }
    DbSet<DocumentComment> DocumentComments { get; set; }
    DbSet<Notification> Notifications { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
