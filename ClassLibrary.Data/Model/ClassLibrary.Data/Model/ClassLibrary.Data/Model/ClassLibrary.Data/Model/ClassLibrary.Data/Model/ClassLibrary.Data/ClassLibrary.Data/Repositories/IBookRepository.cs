using SchoolLibrary.Data.Model;

namespace SchoolLibrary.Data.Repositories;

public interface IBookRepository
{
    List<BookListItem> GetList(string? search);

    Book? GetById(int id);
}
