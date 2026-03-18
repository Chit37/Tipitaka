
namespace Tipitaka.Entities.ViewModels
{
    public class BooksViewModel
    {
        public int ID { get; set; }
        [Display(Name = "Book Code")]
        public string BookCode { get; set; }

        [Required(ErrorMessage = "Book Name is required")]
        [Display(Name = "Book Name")]
        public string BookName { get; set; }
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }
        [Display(Name = "Sort Order")]
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
