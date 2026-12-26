using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ABPCourse.Demo1.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class Demo1DbContextFactory : IDesignTimeDbContextFactory<Demo1DbContext>
{
    public Demo1DbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        Demo1EfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<Demo1DbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new Demo1DbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ABPCourse.Demo1.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
