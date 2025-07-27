using CA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

public class DBcontextFactory : IDesignTimeDbContextFactory<DBcontext>
{
    public DBcontext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "../CA.Web")))
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<DBcontext>();
        optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));
        return new DBcontext(optionsBuilder.Options);
    }
}
