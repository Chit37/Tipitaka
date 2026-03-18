namespace Tipitaka.Entities.ViewModels
{
    public class ContentsViewModel
    {
        public string? content_id { get; set; }
        public string? book_id { get; set; }
        public string? book_title_en { get; set; }
        public string? book_title_mm { get; set; }
        public string page_number { get; set; }
        public string paragraph_number { get; set; }
        public string content_detail { get; set; }
    }
}
