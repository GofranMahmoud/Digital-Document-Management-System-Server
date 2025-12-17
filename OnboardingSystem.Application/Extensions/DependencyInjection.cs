using Microsoft.Extensions.DependencyInjection;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Application.Mapping;
using OnboardingSystem.Application.Services;

namespace OnboardingSystem.Application.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // --- Mapping ---
            services.AddSingleton<IDepartmentMapping, DepartmentMapping>();
            services.AddSingleton<IRoleMapping, RoleMapping>();
            services.AddSingleton<ITaskTemplateMapping, TaskTemplateMapping>();
            services.AddSingleton<IEmployeeTaskMapping, EmployeeTaskMapping>();
            services.AddSingleton<IDocumentMapping, DocumentMapping>();
            services.AddSingleton<INotificationMapping, NotificationMapping>();
            services.AddSingleton<IUserMapping, UserMapping>();

            // --- Services ---
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IEmployeeTaskService, EmployeeTaskService>();
            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<ITaskTemplateService, TaskTemplateService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDocumentCommentService, DocumentCommentService>();
            services.AddScoped<IPdfGenerationService, PdfGenerationService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IReportingService, ReportingService>();

            return services;
        }
    }

}

