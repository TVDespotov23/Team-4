namespace SchoolLibrary.Data.Models;

public class Book
{
    // Уникален идентификатор на книгата
    public int Id { get; set; }

    // Заглавие на книгата
    public string Title { get; set; } = string.Empty;

    // Автор на книгата
    public string Author { get; set; } = string.Empty;

    // Година на издаване
    public int Year { get; set; }

    // Общ брой копия на книгата
    public int TotalCopies { get; set; }

    // Външен ключ към жанра
    public int GenreId { get; set; }

    // Навигационно свойство към жанра
    public Genre Genre { get; set; } = null!;

    // Списък със заеманията на тази книга
    public List<Loan> Loans { get; set; } = new();
}