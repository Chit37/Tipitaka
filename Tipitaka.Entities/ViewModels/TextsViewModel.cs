namespace Tipitaka.Entities.ViewModels
{
    public class TextsViewModel
    {
        public int ID { get; set; }
        public int ParagraphId { get; set; }
        public string? ParagraphNo { get; set; } // Display purpose
        public string TextType { get; set; }
        public string TextLanguage { get; set; }
        public string TextContent { get; set; }
        public string? PlainTextContent {  get; set; }
        public int PageNo { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
