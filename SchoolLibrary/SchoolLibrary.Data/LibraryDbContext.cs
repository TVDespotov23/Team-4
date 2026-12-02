using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Reader> Readers { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Правила за Genre
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.HasIndex(g => g.Name)
                  .IsUnique();
        });

        // Правила за Book
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(b => b.Author)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.ToTable(t => t.HasCheckConstraint("CK_Book_TotalCopies", "[TotalCopies] >= 1"));

            // Жанр, в който има книги, не може да бъде изтрит
            entity.HasOne(b => b.Genre)
                  .WithMany(g => g.Books)
                  .HasForeignKey(b => b.GenreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Правила за Reader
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

        // Правила за Loan
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Loan_DueDate", "[DueDate] >= [LoanDate]"));
        });

        // Начални данни: 4 жанра
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Класика" },
            new Genre { Id = 2, Name = "Фентъзи" },
            new Genre { Id = 3, Name = "Научна фантастика" },
            new Genre { Id = 4, Name = "История" }
        );

        // Начални данни: 10 книги (книга Id = 5 има само 1 копие и то е заето)
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 2, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 2, GenreId = 1 },
            new Book { Id = 3, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, TotalCopies = 2, GenreId = 1 },
            new Book { Id = 4, Title = "Хари Потър и Философският камък", Author = "Дж. К. Роулинг", Year = 1997, TotalCopies = 4, GenreId = 2 },
            new Book { Id = 5, Title = "Властелинът на пръстените", Author = "Дж. Р. Р. Толкин", Year = 1954, TotalCopies = 1, GenreId = 2 },
            new Book { Id = 6, Title = "Хобит", Author = "Дж. Р. Р. Толкин", Year = 1937, TotalCopies = 3, GenreId = 2 },
            new Book { Id = 7, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 8, Title = "Фондацията", Author = "Айзък Азимов", Year = 1951, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 9, Title = "1984", Author = "Джордж Оруел", Year = 1949, TotalCopies = 3, GenreId = 3 },
            new Book { Id = 10, Title = "История славянобългарска", Author = "Паисий Хилендарски", Year = 1762, TotalCopies = 2, GenreId = 4 }
        );

        // Начални данни: 5 читатели
        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Иван", LastName = "Петров", Grade = "10А", Email = "ivan.petrov@school.bg" },
            new Reader { Id = 2, FirstName = "Мария", LastName = "Георгиева", Grade = "11Б", Email = "maria.g@school.bg" },
            new Reader { Id = 3, FirstName = "Георги", LastName = "Димитров", Grade = "9В", Email = null },
            new Reader { Id = 4, FirstName = "Елена", LastName = "Николова", Grade = "12А", Email = "elena.n@school.bg" },
            new Reader { Id = 5, FirstName = "Александър", LastName = "Стоянов", Grade = "8Б", Email = null }
        );

        // Начални данни: 3 заемания (активно, просрочено, върнато)
        modelBuilder.Entity<Loan>().HasData(
            new Loan
            {
                Id = 1,
                BookId = 5,
                ReaderId = 1,
                LoanDate = new DateTime(2026, 11, 25),
                DueDate = new DateTime(2026, 12, 15),
                ReturnDate = null
            },
            new Loan
            {
                Id = 2,
                BookId = 1,
                ReaderId = 2,
                LoanDate = new DateTime(2026, 10, 10),
                DueDate = new DateTime(2026, 10, 25),
                ReturnDate = null
            },
            new Loan
            {
                Id = 3,
                BookId = 4,
                ReaderId = 3,
                LoanDate = new DateTime(2026, 11, 1),
                DueDate = new DateTime(2026, 11, 15),
                ReturnDate = new DateTime(2026, 11, 12)
            }
        );
    }
}