namespace Tipitaka.Data
{
    public interface IMappingsRepository : IGenericRepository<MappingModel>
    {
        Task<List<MappingViewModel>> GetAll();
        Task<bool> IsMappingExists(int sourceId, int linkedId);
    }
}
