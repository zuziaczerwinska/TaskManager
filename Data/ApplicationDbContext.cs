using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<Uzytkownik>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Zadanie> Zadania => Set<Zadanie>();
        public DbSet<Kategoria> Kategorie => Set<Kategoria>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Zadanie>()
                .HasOne(z => z.Uzytkownik)
                .WithMany()
                .HasForeignKey(z => z.UzytkownikId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
