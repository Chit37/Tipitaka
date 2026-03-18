
using Tipitaka.Entities.ViewModels;

namespace Tipitaka.Data;
internal class BooksRepository : GenericRepository<BookEntities>, IBooksRepository
{
    public BooksRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<BooksViewModel>> GetAllBooks()
    {
        var books = await _context.tbl_books.Select(b => new BooksViewModel
        {
            ID = b.ID,
            BookCode = b.BookCode,
            BookName = b.BookName,
            Description = b.Description,
            SortOrder = b.SortOrder,
            CreatedAt = b.CreatedAt,
        }).OrderBy(x=> x.SortOrder).ToListAsync();
        return books;
    }

    public async Task<IEnumerable<PDFViewModel>> ReadBook(int bookId)
    {
        var query = await (from t in _context.tbl_texts
                       join p in _context.tbl_paragraphs on t.ParagraphId equals p.ID
                       join s in _context.tbl_sections on p.SectionsId equals s.ID
                       join b in _context.tbl_books on p.BookId equals b.ID
                       where p.BookId == bookId
                       orderby t.PageNo, p.SortOrder // စာမျက်နှာနှင့် အစဉ်လိုက်စီခြင်း
                       select new PDFViewModel
                       {
                           BookId = b.ID,
                           ParagraphId = t.ParagraphId,
                           BookName = b.BookName,
                           SectionTitle = s.SectionTitle,
                           ParagraphNo = p.ParagraphNo,
                           TextContent = t.TextContent,
                           PageNo = t.PageNo,
                           TextType = t.TextType,
                           TextLanguage = t.TextLanguage
                       }).ToListAsync();
        return query;
         //var query = await (from t in _context.tbl_texts
         //              join p in _context.tbl_paragraphs on t.ParagraphId equals p.ID
         //              join s in _context.tbl_sections on p.SectionsId equals s.ID
         //              join b in _context.tbl_books on p.BookId equals b.ID
         //              where p.BookId == bookId
         //              orderby t.PageNo, p.SortOrder // စာမျက်နှာနှင့် အစဉ်လိုက်စီခြင်း
         //              select new TextsViewModel
         //              {
         //                  ID = t.ID,
         //                  ParagraphId = t.ParagraphId,
         //                  [cite_start]BookName = b.BookName, [cite: 4]
         //                  [cite_start]SectionTitle = s.SectionTitle, [cite: 18]
         //                  [cite_start]ParagraphNo = p.ParagraphNo, [cite: 32]
         //                  [cite_start]TextContent = t.TextContent, [cite: 47]
         //                  [cite_start]PageNo = t.PageNo, [cite: 48]
         //                  [cite_start]TextType = t.TextType, [cite: 45]
         //                  [cite_start]TextLanguage = t.TextLanguage [cite: 46]
         //              }).ToListAsync();
    }
}
