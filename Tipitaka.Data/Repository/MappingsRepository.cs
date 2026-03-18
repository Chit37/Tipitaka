
namespace Tipitaka.Data;
internal class MappingsRepository : GenericRepository<MappingModel>, IMappingsRepository
{
    public MappingsRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<MappingViewModel>> GetAll()
    {
        var mappings = await(from m in _context.tbl_paragraph_mappings
                             join p1 in _context.tbl_paragraphs on m.SourceParagraphId equals p1.ID
                             join b1 in _context.tbl_books on p1.BookId equals b1.ID
                             join p2 in _context.tbl_paragraphs on m.LinkedParagraphId equals p2.ID
                             join b2 in _context.tbl_books on p2.BookId equals b2.ID
                             orderby m.ID descending
                             select new MappingViewModel
                             {
                                 ID = m.ID,
                                 SourceBookName = b1.BookName,
                                 SourceParaNo = p1.ParagraphNo,
                                 LinkedBookName = b2.BookName,
                                 LinkedParaNo = p2.ParagraphNo,
                                 RelationType = m.RelationType
                             }).ToListAsync();
        return mappings;
    }

    public async Task<bool> IsMappingExists(int sourceId, int linkedId)
    {
        return await _context.tbl_paragraph_mappings
            .AnyAsync(m => m.SourceParagraphId == sourceId
                        && m.LinkedParagraphId == linkedId);
    }
}
