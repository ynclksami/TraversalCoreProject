using Microsoft.EntityFrameworkCore;
using TraversalCoreProjeApi.DAL.Entities;

namespace TraversalCoreProjeApi.DAL.Context
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-46PB1UF\\SQLEXPRESS;database=DbApi;integrated security=true;TrustServerCertificate=True;");
        }
        public DbSet<Visitor> Visitors { get; set; }
    }
}
