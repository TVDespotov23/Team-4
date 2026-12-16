using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Model;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(g => g.Name).IsUnique();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(100);

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Books_TotalCopies",
                    "[TotalCopies] >= 1"));

            entity.HasOne(b => b.Genre)
                .WithMany(g => g.Books)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.Property(r => r.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.LastName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.Grade)
                .IsRequired()
                .HasMaxLength(5);

            entity.Property(r => r.Email)
                .HasMaxLength(256);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Loans_DueDate",
                    "[DueDate] >= [LoanDate]"));

            entity.HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);

            entity.HasOne(l => l.Reader)
                .WithMany(r => r.Loans)
                .HasForeignKey(l => l.ReaderId);
        });

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Fantasy" },
            new Genre { Id = 2, Name = "Science Fiction" },
            new Genre { Id = 3, Name = "Mystery" },
            new Genre { Id = 4, Name = "History" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "The Hobbit", Author = "J.R.R. Tolkien", Year = 1937, TotalCopies = 1, GenreId = 1 },
            new Book { Id = 2, Title = "Dune", Author = "Frank Herbert", Year = 1965, TotalCopies = 3, GenreId = 2 },
            new Book { Id = 3, Title = "1984", Author = "George Orwell", Year = 1949, TotalCopies = 4, GenreId = 2 },
            new Book { Id = 4, Title = "The Da Vinci Code", Author = "Dan Brown", Year = 2003, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 5, Title = "Dracula", Author = "Bram Stoker", Year = 1897, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 6, Title = "The Shining", Author = "Stephen King", Year = 1977, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 7, Title = "The Book Thief", Author = "Markus Zusak", Year = 2005, TotalCopies = 3, GenreId = 4 },
            new Book { Id = 8, Title = "Foundation", Author = "Isaac Asimov", Year = 1951, TotalCopies = 2, GenreId = 2 },
            new Book { Id = 9, Title = "Sherlock Holmes", Author = "Arthur Conan Doyle", Year = 1892, TotalCopies = 4, GenreId = 3 },
            new Book { Id = 10, Title = "The Guns of August", Author = "Barbara Tuchman", Year = 1962, TotalCopies = 2, GenreId = 4 }
        );

        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Ivan", LastName = "Petrov", Grade = "11A", Email = "ivan@example.com" },
            new Reader { Id = 2, FirstName = "Maria", LastName = "Ivanova", Grade = "10B", Email = "maria@example.com" },
            new Reader { Id = 3, FirstName = "Georgi", LastName = "Dimitrov", Grade = "11A", Email = null },
            new Reader { Id = 4, FirstName = "Elena", LastName = "Georgieva", Grade = "12A", Email = "elena@example.com" },
            new Reader { Id = 5, FirstName = "Nikolay", LastName = "Stoyanov", Grade = "10A", Email = null }
        );

        modelBuilder.Entity<Loan>().HasData(
            new Loan
            {
                Id = 1,
                BookId = 1,
                ReaderId = 1,
                LoanDate = new DateTime(2026, 12, 1),
                DueDate = new DateTime(2026, 12, 20),
                ReturnDate = null
            },
            new Loan
            {
                Id = 2,
                BookId = 2,
                ReaderId = 2,
                LoanDate = new DateTime(2026, 11, 1),
                DueDate = new DateTime(2026, 11, 15),
                ReturnDate = null
            },
            new Loan
            {
                Id = 3,
                BookId = 3,
                ReaderId = 3,
                LoanDate = new DateTime(2026, 10, 1),
                DueDate = new DateTime(2026, 10, 15),
                ReturnDate = new DateTime(2026, 10, 12)
            }
        );
    }
}
