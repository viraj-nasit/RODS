using System.Globalization;

namespace TSB.RODS.Data.Utilities
{
    public class Localization
    {
        public Localization() { }

        public void SetUserLanguage(string userLang)
        {
            if (!string.IsNullOrEmpty(userLang.Trim()) && userLang.ToUpper().StartsWith("F"))
                CultureInfo.CurrentUICulture = new CultureInfo("fr-CA");
            else
                CultureInfo.CurrentUICulture = new CultureInfo("en-US");
        }
    }
}
