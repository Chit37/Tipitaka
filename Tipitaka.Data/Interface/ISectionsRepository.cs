namespace Tipitaka.Data
{
    public interface ISectionsRepository : IGenericRepository<SectionEntities>
    {
        Task<List<SectionViewModel>> GetAllSections();
        Task<List<SectionViewModel>> GetSectionsByBookId(int bookId);
        Task<SectionViewModel> GetSectionById(int id);
    }
}
