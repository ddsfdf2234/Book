using Microsoft.EntityFrameworkCore;
using Book.Models;

namespace Book.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        // УДАЛЕНО: public DbSet<Favorite> Favorites { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка для User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.IdUser);

                entity.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.IdRole)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Настройка для Recipe
            modelBuilder.Entity<Recipe>(entity =>
            {
                entity.HasKey(e => e.IdRecipe);

                entity.HasOne(r => r.Author)
                    .WithMany(a => a.Recipes)
                    .HasForeignKey(r => r.IdAuthor)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Category)
                    .WithMany(c => c.Recipes)
                    .HasForeignKey(r => r.IdCategory)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.User)
                    .WithMany(u => u.Recipes)
                    .HasForeignKey(r => r.IdUser)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // УДАЛЕНА НАСТРОЙКА ДЛЯ Favorite

            // Настройка для Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.IdRole);
            });

            // Настройка для Author
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.IdAuthor);
            });

            // Настройка для Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.IdCategory);
            });
        }
    }
}