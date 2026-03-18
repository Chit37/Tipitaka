namespace Tipitaka.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<BookEntities> tbl_books { get; set; }
        public DbSet<SectionEntities> tbl_sections { get; set; }
        public DbSet<ParagraphEntities> tbl_paragraphs {  get; set; }
        public DbSet<TextsEntities> tbl_texts { get; set; }
        
        public DbSet<MappingModel> tbl_paragraph_mappings {  get; set; }

    }
}
