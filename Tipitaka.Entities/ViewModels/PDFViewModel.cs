namespace Tipitaka.Entities.ViewModels
{
    public class PDFViewModel
    {
        public int BookId { get; set; }
        public string? BookName { get; set; }
        public int SectionId { get; set; }
        public string? SectionTitle { get; set; }
        public int ParagraphId { get; set; }
        public string? ParagraphNo { get; set; } // Display purpose
        public string TextType { get; set; }
        public string TextLanguage { get; set; }
        public string TextContent { get; set; }
        public int PageNo { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
