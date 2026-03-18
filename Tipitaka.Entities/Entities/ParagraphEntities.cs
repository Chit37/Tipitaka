
namespace Tipitaka.Entities.Entities
{
    public class ParagraphEntities
    {
        [Key]
        public int ID { get; set; }

        public int BookId { get; set; }

        public int SectionsId { get; set; }

        public string ParagraphNo { get; set; }

        public bool IsIntro { get; set; }
        public int SortOrder { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
