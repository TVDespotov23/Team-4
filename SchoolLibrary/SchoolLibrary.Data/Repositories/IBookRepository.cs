using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

// Интерфейс, определящ какви методи трябва да има всяко хранилище за книги
public interface IBookRepository
{
    // Връща списък с книги за визуализация (с възможност за търсене)
    List<BookListItem> GetList(string? search);

    // Намира и връща книга по нейното ID (или null, ако не съществува)
    Book? GetById(int id);
}