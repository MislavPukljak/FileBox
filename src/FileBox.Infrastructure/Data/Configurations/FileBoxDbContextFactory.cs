using FileBox.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FileBox.Infrastructure.Data.Configurations;

public class FileBoxDbContextFactory : IDesignTimeDbContextFactory<FileBoxDbContext>
{
    public FileBoxDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<FileBoxDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        optionsBuilder.UseNpgsql(connectionString,
            b => b.MigrationsAssembly("FileBox.Infrastructure"));

        return new FileBoxDbContext(optionsBuilder.Options);
    }
}
