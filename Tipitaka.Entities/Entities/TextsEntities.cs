namespace Tipitaka.Entities.Entities
{
    public class TextsEntities
    {
        [Key]
        public int ID { get; set; }
        public int ParagraphId { get; set; }

        public string TextType { get; set; }
        public string TextLanguage { get; set; }
        public string TextContent { get; set; }
        public string PlainTextContent { get; set; }
        public int PageNo { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
