namespace Tipitaka.Data
{
    public interface ITextsRepository : IGenericRepository<TextsEntities>
    {
        Task<List<TextsViewModel>> GetAll();
        Task<TextsViewModel> GetByParagraphId(int paragraphId);
    }
}
