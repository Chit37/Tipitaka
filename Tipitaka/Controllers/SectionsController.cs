using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Tipitaka.Controllers
{
    public class SectionsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SectionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index(int? bookId, int? page)
        {
            int pageSize = 15; // တစ်မျက်နှာမှာ Section ၁၅ ခုပြပါမယ်
            int pageNumber = page ?? 1;

            // Filter အတွက် စာအုပ်စာရင်းကို Dropdown ပို့ပေးရန်
            ViewBag.Books = await _unitOfWork.Books.GetAllAsync();
            ViewBag.SelectedBookId = bookId; // လက်ရှိရွေးထားတာကို သိဖို့

            // Book Table နဲ့ပါ Join ပြီး SortOrder အလိုက် စီပါမယ်
            var sections = await _unitOfWork.Sections.GetAllSections();

            if (bookId.HasValue)
            {
                sections = (List<SectionViewModel>)sections.Where(s => s.BookId == bookId.Value);
            }

            var pagedList = await sections.ToPagedListAsync(pageNumber, pageSize);

            return View(pagedList);
        }
        public async Task<IActionResult> Create()
        {
            // စာအုပ်စာရင်းကို Dropdown အတွက် ပို့ပေးခြင်း
            ViewBag.BookList = new SelectList(await _unitOfWork.Books.GetAllAsync(), "ID", "BookName");

            // Parent Section အတွက် (ဥပမာ- အခန်းကြီးအောက်မှာ အခန်းခွဲရှိတာမျိုးအတွက်)
            ViewBag.ParentSections = new SelectList(await _unitOfWork.Sections.GetAllAsync(), "ID", "SectionTitle");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(SectionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var s = new SectionEntities
                {
                    BookId = model.BookId,
                    SectionNo = model.SectionNo,
                    SectionTitle = model.SectionTitle,
                    ParentSectionId = model.ParentSectionId,
                    SortOrder = model.SortOrder,
                    CreatedAt = DateTime.Now,
                };
                await _unitOfWork.Sections.AddAsync(s);
                await _unitOfWork.CompleteAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
