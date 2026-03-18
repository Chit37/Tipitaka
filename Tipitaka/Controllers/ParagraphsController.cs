using Microsoft.EntityFrameworkCore;

namespace Tipitaka.Controllers
{
    public class ParagraphsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ParagraphsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index(int? sectionId, int? page)
        {
            SystemCommon.pageNumber = page ?? 1;

            var result = _unitOfWork.Paragraphs.GetParagraphViews().Result.AsQueryable();

            // အကယ်၍ Section ID ပါလာခဲ့လျှင် ထို Section တစ်ခုတည်းကိုပဲ Filter လုပ်မည်
            if (sectionId.HasValue)
            {
                result = result.Where(p => p.SectionsId == sectionId.Value);
                ViewBag.CurrentSectionId = sectionId;

                // UI မှာ ဘယ် Section ထဲရောက်နေလဲ သိအောင် Title ဆွဲထုတ်ခြင်း
                var section = await _unitOfWork.Sections.GetByIdAsync((int)sectionId);
                ViewBag.CurrentBookId = section?.BookId;
                ViewBag.SectionTitle = section?.SectionTitle;
            }

            var pagedList = await result
                .OrderBy(p => p.SortOrder)
                .ToPagedListAsync(SystemCommon.pageNumber, SystemCommon.pageSize);

            return View(pagedList);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ParagraphViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Entity သို့ ပြောင်းလဲသိမ်းဆည်းခြင်း
                var paragraph = new ParagraphEntities
                {
                    BookId = model.BookId,
                    SectionsId = model.SectionsId,
                    ParagraphNo = model.ParagraphNo,
                    IsIntro = model.IsIntro,
                    SortOrder = model.SortOrder,
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.Paragraphs.AddAsync(paragraph);
                await _unitOfWork.CompleteAsync();

                // လက်ရှိကြည့်နေတဲ့ Section Index ဆီကိုပဲ ပြန်သွားရန်
                return RedirectToAction(nameof(Index), new { sectionId = model.SectionsId, page = 1 });
            }

            // Error ရှိရင်လည်း Index ကိုပဲ ပြန်သွားပါ (သို့မဟုတ် Error handling လုပ်ပါ)
            return RedirectToAction(nameof(Index), new { sectionId = model.SectionsId });
        }

        [HttpGet]
        public async Task<JsonResult> GetParagraphsByBook(int bookId)
        {
            // ၁။ Repository ကနေ data ကို await လုပ်ပြီး လှမ်းယူမယ်
            var result = await _unitOfWork.Paragraphs.GetParagraphByBookId(bookId);

            // ၂။ ရလာတဲ့ result ကို Json format နဲ့ ပြန်ပို့မယ်
            // (JavaScript ဘက်မှာ camelCase နဲ့ ရချင်ရင် new JsonSerializerOptions { PropertyNamingPolicy = null } စတာတွေ ထည့်လို့ရပါတယ်)
            return Json(result);
        }
    }
}
