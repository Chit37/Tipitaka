
namespace Tipitaka.Entities.Entities
{
    public class SectionEntities
    {
        [Key]
        public int ID { get; set; }
        public int BookId { get; set; }
        public string SectionNo { get; set; } = string.Empty;
        public string SectionTitle { get; set; } = string.Empty;

        public int? ParentSectionId { get; set; }

        public int? SortOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
