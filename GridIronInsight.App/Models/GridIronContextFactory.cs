using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GridIronInsight.App.Models
{
    public class GridIronContextFactory : IDesignTimeDbContextFactory<GridIronContext>
    {
        public GridIronContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GridIronContext>();
            optionsBuilder.UseSqlite("Data Source=GridIronInsight.db");

            return new GridIronContext(optionsBuilder.Options);
        }
    }
}