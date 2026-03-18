using System.Text.RegularExpressions;

namespace Tipitaka.Common
{
    public static class GlobalFunctions
    {
        public static string ConvertToPlainText(string html)
        {
            if (string.IsNullOrEmpty(html)) return "";

            // &nbsp; စသည့် HTML entities များကို ရိုးရိုးစာသားပြောင်းရန်
            string decoded = System.Net.WebUtility.HtmlDecode(html);

            // Tag အားလုံးကို ဖယ်ထုတ်ရန်
            return Regex.Replace(decoded, "<.*?>", string.Empty).Trim();
        }
    }
}
