using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace LiberAI.Context;
public class LiberAIContextFactory : IDesignTimeDbContextFactory<LiberAIContext>
{
    public LiberAIContext CreateDbContext(string[] args)
    {
        IConfigurationRoot config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json")
            .Build();
        var connectionString = config.GetConnectionString("LiberAIContext");
        var optionsBuilder = new DbContextOptionsBuilder<LiberAIContext>();
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        return new LiberAIContext(optionsBuilder.Options);
    }
}