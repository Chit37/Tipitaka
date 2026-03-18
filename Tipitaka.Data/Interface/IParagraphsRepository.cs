namespace Tipitaka.Data
{
    public interface IParagraphsRepository : IGenericRepository<ParagraphEntities>
    {
        Task<List<ParagraphViewModel>> GetParagraphViews();
        Task<List<ParagraphViewModel>> GetParagraphViews(int sectionId);
        Task<List<ParagraphViewModel>> GetParagraphByBookId(int bookId);
    }
}
