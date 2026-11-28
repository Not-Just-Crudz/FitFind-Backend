using FitFind.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace LockIn.Infra.Context;

public class FitFindDbContextFactory : IDesignTimeDbContextFactory<FitFindDbContext>
{
    public FitFindDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json", optional: false)
            .Build();

        DbContextOptionsBuilder<FitFindDbContext>? optionsBuilder = new DbContextOptionsBuilder<FitFindDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

        return new FitFindDbContext(optionsBuilder.Options);
    }
}
