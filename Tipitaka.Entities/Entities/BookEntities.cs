namespace Tipitaka.Entities.Entities
{
    public class BookEntities
    {
        [Key]
        public int ID { get; set; }
        public string BookCode { get; set; }
        public string BookName { get; set; }
        public string Description { get; set; } 
        public int SortOrder { get; set; } 
        public DateTime CreatedAt { get; set; }
    }
}
