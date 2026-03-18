
namespace Tipitaka.Data.Repository
{
    internal class SectionsRepository : GenericRepository<SectionEntities>, ISectionsRepository
    {
        public SectionsRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<SectionViewModel>> GetAllSections()
        {
            var result = await (from sect in _context.tbl_sections
                                join b in _context.tbl_books on sect.BookId equals b.ID
                                select new SectionViewModel
                                {
                                    ID = sect.ID,
                                    BookId = b.ID,
                                    BookName = b.BookName,
                                    SectionNo = sect.SectionNo,
                                    SectionTitle = sect.SectionTitle,
                                    ParentSectionId = sect.ParentSectionId,
                                    SortOrder = sect.SortOrder,
                                    CreatedAt = sect.CreatedAt,
                                }).ToListAsync();
            return result;
        }

        public Task<SectionViewModel> GetSectionById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<SectionViewModel>> GetSectionsByBookId(int bookId)
        {
            throw new NotImplementedException();
        }
    }
}
