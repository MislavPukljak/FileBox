using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using FileBox.Application.Services.Implementations;
using FileBox.Application.Services.Interfaces;

namespace FileBox.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IFolderService, FolderService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        return services;
    }
}