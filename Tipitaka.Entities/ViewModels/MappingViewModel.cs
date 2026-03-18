namespace Tipitaka.Entities.ViewModels
{
    public class MappingViewModel
    {
        public int ID { get; set; }
        public string? SourceBookName { get; set; }
        public string? LinkedBookName {  get; set; }
        public int SourceParagraphId { get; set; }
        public string? SourceParaNo {  get; set; }
        public string? LinkedParaNo {  get; set; }
        public int LinkedParagraphId { get; set; }
        public string RelationType { get; set; }
        public string Remark { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
