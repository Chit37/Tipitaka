

namespace Tipitaka.Data
{
    internal class ParagraphsRepository : GenericRepository<ParagraphEntities>, IParagraphsRepository
    {
        public ParagraphsRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<ParagraphViewModel>> GetParagraphByBookId(int bookId)
        {
            var paragraphs = await(from p in _context.tbl_paragraphs
                                   join b in _context.tbl_books on p.BookId equals b.ID
                                   join s in _context.tbl_sections on p.SectionsId equals s.ID
                                   where p.BookId == bookId
                                   orderby p.SortOrder
                                   select new ParagraphViewModel
                                   {
                                       ID = p.ID,
                                       BookId = p.BookId,
                                       BookName = b.BookName,
                                       SectionsId = p.SectionsId,
                                       SectionTitle = s.SectionTitle,
                                       ParagraphNo = p.ParagraphNo,
                                       IsIntro = p.IsIntro,
                                       SortOrder = p.SortOrder,
                                       CreatedAt = p.CreatedAt,
                                   }).ToListAsync();
            return paragraphs;
        }

        public async Task<List<ParagraphViewModel>> GetParagraphViews(int sectionId)
        {
            var result = await(from p in _context.tbl_paragraphs
                               join b in _context.tbl_books on p.BookId equals b.ID
                               join s in _context.tbl_sections on p.SectionsId equals s.ID
                               select new ParagraphViewModel
                               {
                                   ID = p.ID,
                                   BookId = b.ID,
                                   BookName = b.BookName,
                                   SectionsId = p.SectionsId,
                                   SectionTitle = s.SectionTitle,
                                   ParagraphNo = p.ParagraphNo,
                                   IsIntro = p.IsIntro,
                                   SortOrder = p.SortOrder,
                                   CreatedAt = p.CreatedAt,
                               }).ToListAsync();
            return result;
        }

        public async Task<List<ParagraphViewModel>> GetParagraphViews()
        {
            var result = await (from p in _context.tbl_paragraphs
                                join b in _context.tbl_books on p.BookId equals b.ID
                                join s in _context.tbl_sections on p.SectionsId equals s.ID
                                select new ParagraphViewModel
                                {
                                    ID = p.ID,
                                    BookId = b.ID,
                                    BookName = b.BookName,
                                    SectionsId = p.SectionsId,
                                    SectionTitle = s.SectionTitle,
                                    ParagraphNo = p.ParagraphNo,
                                    IsIntro = p.IsIntro,
                                    SortOrder = p.SortOrder,
                                    CreatedAt = p.CreatedAt,
                                }).ToListAsync();
            return result;
        }
    }
}
