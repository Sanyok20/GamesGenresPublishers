using Microsoft.EntityFrameworkCore;

namespace Games
{
    public class AppDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            string connectionString = "Server=localhost;Database=AllAboutGames;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Game>(e =>
            {
                e.HasKey(g => g.Id);

                e.Property(g => g.Name)
                .HasMaxLength(50);

                e.Property(g => g.ReleaseDate)
                .HasDefaultValueSql("GETDATE()");

                e.Property(g => g.Mode)
                .HasMaxLength(10);

                e.Property(g => g.Feedbacks)
                .HasMaxLength(100);

                e.Property(g => g.ProgramLanguage)
                .HasMaxLength(10);
            });

            builder.Entity<Genre>(e =>
            {
                e.HasKey(g => g.Id);

                e.Property(g => g.Name)
                .HasMaxLength(50);

                e.Property(g => g.Description)
                .HasMaxLength(100);
            });

            builder.Entity<Publisher>(e =>
            {
                e.HasKey(p => p.Id);

                e.Property(p => p.Name)
                .HasMaxLength(50);

                e.Property(p => p.Country)
                .HasMaxLength(30);

                e.Property(p => p.FoundationYear)
                .HasDefaultValue(2000);

                e.Property(p => p.TheFamousGame)
                .HasMaxLength(50);
            });

            builder.Entity<Game>()
                .HasMany(g => g.Genres)
                .WithMany(g => g.Games);

            builder.Entity<Publisher>()
                .HasMany(p => p.Games)
                .WithOne(g => g.Publisher)
                .HasForeignKey(g => g.PublisherId)
                .IsRequired(false);
        }
    }
}
