namespace Tipitaka.Entities.ViewModels
{
    public class SectionViewModel
    {
        public int ID { get; set; }

        [Required]
        public int BookId { get; set; }
        public string? BookName {  get; set; }

        [Required]
        [StringLength(50)]
        public string SectionNo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string SectionTitle { get; set; } = string.Empty;

        public int? ParentSectionId { get; set; }

        public int? SortOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
