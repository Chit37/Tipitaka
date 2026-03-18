namespace Tipitaka.Entities.Entities
{
    public class CrossReferencesEntities
    {
        [Key]
        public Guid ref_id { get; set; }
        public Guid pitaka_content_id { get; set; }
        public Guid atthakatha_content_id { get; set; }
        public Guid tika_content_id { get; set; }
    }
}
