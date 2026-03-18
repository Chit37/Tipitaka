
namespace Tipitaka.Entities.Entities
{
    public class MappingModel
    {
        [Key]
        public int ID { get; set; }
        public int SourceParagraphId { get; set; }
        public int LinkedParagraphId {  get; set; }
        public string RelationType { get; set; }
        public string Remark { get; set; }
        public DateTime CreatedAt {  get; set; }
    }
}
