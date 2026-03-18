using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Tipitaka.Controllers
{
    public class MappingsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MappingsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            var result = await _unitOfWork.Mappings.GetAll();
            return View(result);
        }
        public async Task<IActionResult> Create()
        {
            // Dropdown မှာ ပြဖို့ စာအုပ်စာရင်းကို ယူပါတယ်
            var books = await _unitOfWork.Books.GetAllAsync();
            ViewBag.Books = books;

            return View();
        }
        // ၃။ Mapping ကို သိမ်းဆည်းသည့် Method (Ajax POST)
        [HttpPost]
        public async Task<JsonResult> SaveMapping([FromBody] MappingViewModel model)
        {
            try
            {
                if (model.SourceParagraphId == 0 || model.LinkedParagraphId == 0)
                {
                    return Json(new { success = false, message = "အချက်အလက် မပြည့်စုံပါ။" });
                }

                // Repository method ကို အသုံးပြု၍ စစ်ဆေးခြင်း
                var exists = await _unitOfWork.Mappings.IsMappingExists(model.SourceParagraphId, model.LinkedParagraphId);

                if (exists)
                {
                    return Json(new { success = false, message = "ဒီအပိုဒ်နှစ်ခုဟာ ချိတ်ဆက်ပြီးသား ဖြစ်နေပါတယ်။" });
                }

                var newMapping = new MappingModel
                {
                    SourceParagraphId = model.SourceParagraphId,
                    LinkedParagraphId = model.LinkedParagraphId,
                    RelationType = model.RelationType,
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.Mappings.AddAsync(newMapping);
                await _unitOfWork.CompleteAsync();

                return Json(new { success = true, message = "အောင်မြင်စွာ သိမ်းဆည်းပြီးပါပြီ။" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}
