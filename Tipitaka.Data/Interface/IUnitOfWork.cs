namespace Tipitaka.Data;
public interface IUnitOfWork : IDisposable
{
    IBooksRepository Books { get; }
    ISectionsRepository Sections { get; }
    IParagraphsRepository Paragraphs { get; }
    ITextsRepository Texts { get; }
    IMappingsRepository Mappings { get; }
    Task<int> CompleteAsync();

}
