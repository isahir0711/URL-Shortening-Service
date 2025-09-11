using Microsoft.EntityFrameworkCore;
using ShortURL.Entities;

namespace ShortURL.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.UseIdentityByDefaultColumns();
        }


        public DbSet<SUrl> Urls { get; set; }
    }
}