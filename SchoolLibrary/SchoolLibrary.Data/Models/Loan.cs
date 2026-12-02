namespace SchoolLibrary.Data.Models;

public class Loan
{
    // Уникален идентификатор на заемането
    public int Id { get; set; }

    // Външен ключ към книгата
    public int BookId { get; set; }

    // Навигационно свойство към книгата
    public Book Book { get; set; } = null!;

    // Външен ключ към читателя
    public int ReaderId { get; set; }

    // Навигационно свойство към читателя
    public Reader Reader { get; set; } = null!;

    // Дата на заемане
    public DateTime LoanDate { get; set; }

    // Краен срок за връщане
    public DateTime DueDate { get; set; }

    // Дата на връщане (null означава, че книгата още не е върната)
    public DateTime? ReturnDate { get; set; }
}