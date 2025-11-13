using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsApp.Domain.Entities;
using NewsApp.Domain.Enums;

namespace NewsApp.Infrastructure.Persistence
{ 
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<News> News { get; set; }
        public DbSet<NewsTranslation> NewsTranslations { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<News>(builder =>
            {
                builder.HasMany(n => n.Translations)
                    .WithOne(n => n.News)
                    .HasForeignKey(x => x.NewsId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<NewsTranslation>(builder =>
            {
                builder.Property(n => n.Language)
                    .HasConversion(
                        l => l.ToString(),
                        l => (AvailableLanguages)Enum.Parse(typeof(AvailableLanguages), l))
                    .IsRequired();
            });
        }
    }
}