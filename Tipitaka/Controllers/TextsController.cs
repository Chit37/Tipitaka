using System.Text.RegularExpressions;

namespace Tipitaka.Controllers
{
    public class TextsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public TextsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create(int paragraphId)
        {
            var model = new TextsViewModel();
            // ၁။ ရှိပြီးသား Text ဒေတာ ရှိမရှိ အရင်စစ်မယ်
            var paratext = await _unitOfWork.Texts.GetByParagraphId(paragraphId);
            string? displayParagraphNo = "";

            if (paratext != null)
            {
                displayParagraphNo = paratext.ParagraphNo;
                model.ID = paratext.ID;
                model.ParagraphId = paragraphId;
                model.ParagraphNo = paratext.ParagraphNo; // Model ထဲကိုပါ တစ်ခါတည်း ထည့်ပေးလိုက်ခြင်း
                model.TextLanguage = paratext.TextLanguage;
                model.TextType = paratext.TextType;
                model.TextContent = paratext.TextContent;
                
                model.PageNo = paratext.PageNo;
            }
            else
            {
                // မရှိရင် Paragraph Table ကနေ သွားယူမယ်
                var para = await _unitOfWork.Paragraphs.GetByIdAsync(paragraphId);
                if (para == null) return NotFound(); // Paragraph ID လုံးဝမရှိရင် Error ပြမယ်

                displayParagraphNo = para.ParagraphNo;

                model.ParagraphId = paragraphId;
                model.ParagraphNo = displayParagraphNo; // Model ထဲကိုပါ တစ်ခါတည်း ထည့်ပေးလိုက်ခြင်း
                model.TextLanguage = "Pali";
                model.TextType = "Mula";
            }

            // View မှာ ပြဖို့အတွက် သိမ်းထားမယ်
            ViewBag.ParagraphNo = displayParagraphNo;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TextsViewModel model)
        {
            if (ModelState.IsValid)
            {
                // ၁။ ViewModel မှ Entity သို့ ပြောင်းလဲခြင်း
                var textEntity = new TextsEntities
                {
                    ID = model.ID,
                    ParagraphId = model.ParagraphId,
                    TextType = model.TextType,
                    TextLanguage = model.TextLanguage,
                    TextContent = model.TextContent, // Summernote မှ HTML စာသားများ
                                                     // HTML Tag များကို ဖယ်ထုတ်ပြီး Plain Text ပြောင်းခြင်း
                    PlainTextContent = Regex.Replace(model.TextContent, "<.*?>", string.Empty),
                    PageNo = model.PageNo,
                    CreateAt = DateTime.Now
                };

                //Insert or Update
                if(model.ID != 0) await _unitOfWork.Texts.UpdateAsync(textEntity);
                else await _unitOfWork.Texts.AddAsync(textEntity);
                await _unitOfWork.CompleteAsync();

                // ၃။ သိမ်းပြီးလျှင် မူလကြည့်လက်စ Paragraph List သို့ ပြန်သွားရန်
                // စနစ်တကျဖြစ်အောင် အဲ့ဒီ Paragraph ရဲ့ SectionId ကို ယူပါမယ်
                var para = await _unitOfWork.Paragraphs.GetByIdAsync(model.ParagraphId);

                TempData["Success"] = "စာသားများကို အောင်မြင်စွာ သိမ်းဆည်းပြီးပါပြီ။";

                return RedirectToAction("Index", "Paragraphs", new { sectionId = para?.SectionsId });
            }

            // Validation Error ရှိပါက မူလ page ကို data ပြန်ပြပါ
            ViewBag.ParagraphNo = model.ParagraphNo;
            return View(model);
        }
    }
}
