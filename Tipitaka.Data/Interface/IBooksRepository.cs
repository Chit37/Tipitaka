namespace Tipitaka.Data;
public interface IBooksRepository : IGenericRepository<BookEntities>
{
    Task<IEnumerable<BooksViewModel>> GetAllBooks();
    Task<IEnumerable<PDFViewModel>> ReadBook(int bookId);
}
