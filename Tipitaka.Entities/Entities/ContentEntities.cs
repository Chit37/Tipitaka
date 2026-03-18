namespace Tipitaka.Entities.Entities
{
    public class ContentEntities
    {
        [Key]
        public Guid content_id { get; set; }
        public int book_id { get; set; }
        public int page_number { get; set; }
        public int paragraph_number { get; set; }
        public string content_detail { get; set; }
    }
}
