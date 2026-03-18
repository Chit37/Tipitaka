namespace Tipitaka.Controllers
{
    public class BooksController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BooksController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index(int? page)
        {
            int pageSize = 10; // တစ်မျက်နှာမှာ ပြလိုတဲ့ အရေအတွက်
            int pageNumber = page ?? 1; // page parameter မပါရင် page 1 လို့ သတ်မှတ်

            var books = await _unitOfWork.Books.GetAllBooks();

            // ToPagedList သို့မဟုတ် ToPagedListAsync ကို သုံးပါ
            var pagedList = await books.ToPagedListAsync(pageNumber, pageSize);

            return View(pagedList);
        }

        public async Task<IActionResult> PDFView(int bookId)
        {
            var data = await _unitOfWork.Books.ReadBook(bookId);
            return View(data);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(BooksViewModel model)
        {
            var b = new BookEntities
            {
                BookCode = model.BookCode,
                BookName = model.BookName,
                Description = model.Description,
                SortOrder = model.SortOrder,
                CreatedAt = DateTime.Now,
            };
            await _unitOfWork.Books.AddAsync(b);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
