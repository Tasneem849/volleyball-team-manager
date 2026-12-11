using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VBOS.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>, IDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        string vbosDirectory = Path.Combine(appDataPath, "VBOS");

        Directory.CreateDirectory(vbosDirectory);

        string dbPath = Path.Combine(vbosDirectory, "vbos.db");

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={dbPath}").Options;

        return new AppDbContext(options);
    }

    public AppDbContext CreateDbContext()
    {
        return CreateDbContext([]);
    }
}
