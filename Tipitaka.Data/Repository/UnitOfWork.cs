using Tipitaka.Data.Repository;

namespace Tipitaka.Data;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Books = new BooksRepository(_context);
        Sections = new SectionsRepository(_context);
        Paragraphs = new ParagraphsRepository(_context);
        Texts = new TextsRepository(_context);
        Mappings = new MappingsRepository(_context);
    }

    public IBooksRepository Books { get; private set; }
    public ISectionsRepository Sections { get; private set; }
    public IParagraphsRepository Paragraphs { get; private set; }
    public ITextsRepository Texts { get; private set; }
    public IMappingsRepository Mappings { get; private set; }
    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

}
