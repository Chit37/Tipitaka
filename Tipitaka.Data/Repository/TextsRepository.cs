
namespace Tipitaka.Data
{
    internal class TextsRepository : GenericRepository<TextsEntities>, ITextsRepository
    {
        public TextsRepository(AppDbContext context) : base(context)
        {
        }

        public Task<List<TextsViewModel>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<TextsViewModel> GetByParagraphId(int paragraphId)
        {
            var result = await (from t in _context.tbl_texts
                                join p in _context.tbl_paragraphs on t.ParagraphId equals p.ID
                                where t.ParagraphId == paragraphId
                                select new TextsViewModel
                                {
                                    ID = t.ID,
                                    ParagraphId = t.ParagraphId,
                                    ParagraphNo = p.ParagraphNo,
                                    TextType = t.TextType,
                                    TextLanguage = t.TextLanguage,
                                    TextContent = t.TextContent,
                                    PageNo = t.PageNo
                                }).FirstOrDefaultAsync();
            return result;
        }
    }
}
