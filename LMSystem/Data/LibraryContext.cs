using Microsoft.EntityFrameworkCore;
using LMSystem.Models;

namespace LMSystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<BorrowRecord> BorrowRecords { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.ISBN)
                .IsUnique();

            modelBuilder.Entity<BorrowRecord>()
                .HasOne(br => br.Book)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            var seedDate = new DateTime(2026, 1, 1);

            // Default admin account -> username: admin / password: Admin@123
            // (Password is stored as a SHA-256 hash, never in plain text.)
            modelBuilder.Entity<Admin>().HasData(new Admin
            {
                AdminId = 1,
                Username = "admin",
                PasswordHash = "E86F78A8A3CAF0B60D8E74E5942AA6D86DC150CD3C03338AEF25B7D2D7E3ACC7",
                FullName = "Library Administrator"
            });

            // Sample catalog so the app is populated on first run.
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    ISBN = "978-0735211292",
                    Category = "Self Help",
                    Publisher = "Avery",
                    PublishedDate = new DateTime(2018, 10, 16),
                    Description = "An easy and proven way to build good habits and break bad ones.",
                    ImageUrl = null,
                    IsAvailable = true,
                    CreatedAt = seedDate
                },
                new Book
                {
                    BookId = 2,
                    Title = "Deep Work",
                    Author = "Cal Newport",
                    ISBN = "978-1455586691",
                    Category = "Productivity",
                    Publisher = "Grand Central Publishing",
                    PublishedDate = new DateTime(2016, 1, 5),
                    Description = "Rules for focused success in a distracted world.",
                    ImageUrl = null,
                    IsAvailable = true,
                    CreatedAt = seedDate
                },
                new Book
                {
                    BookId = 3,
                    Title = "The Pragmatic Programmer",
                    Author = "Andrew Hunt and David Thomas",
                    ISBN = "978-0201616224",
                    Category = "Technology",
                    Publisher = "Addison-Wesley",
                    PublishedDate = new DateTime(2021, 10, 30),
                    Description = "Your journey to mastery, covering timeless, practical programming wisdom.",
                    ImageUrl = null,
                    IsAvailable = true,
                    CreatedAt = seedDate
                },
                new Book
                {
                    BookId = 4,
                    Title = "Ikigai: The Japanese Secret to a Long and Happy Life",
                    Author = "Hector Garcia",
                    ISBN = "978-0143130727",
                    Category = "Self Help",
                    Publisher = "Penguin Life",
                    PublishedDate = new DateTime(2017, 5, 2),
                    Description = "A guide to finding purpose and happiness in everyday life.",
                    ImageUrl = null,
                    IsAvailable = true,
                    CreatedAt = seedDate
                },
                new Book
                {
                    BookId = 5,
                    Title = "The Alchemist",
                    Author = "Paulo Coelho",
                    ISBN = "978-0061122415",
                    Category = "Fiction",
                    Publisher = "HarperOne",
                    PublishedDate = new DateTime(1998, 4, 1),
                    Description = "A shepherd boy's journey to find his personal legend.",
                    ImageUrl = null,
                    IsAvailable = true,
                    CreatedAt = seedDate
                },
                new Book
                {
                    BookId = 6,
                    Title = "Think and Grow Rich",
                    Author = "Napoleon Hill",
                    ISBN = "978-1585424339",
                    Category = "Self Help",
                    Publisher = "TarcherPerigee",
                    PublishedDate = new DateTime(1937, 1, 1),
                    Description = "Classic principles for achieving personal success.",
                    ImageUrl = null,
                    IsAvailable = true,
                    CreatedAt = seedDate
                }
            );
        }
    }
}
