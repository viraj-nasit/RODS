using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSB.RODS.Data;

namespace TSB.RODS.Data
{
    /***
     * Helper class holding language, culture and lookup table column name 
     * based on current culture.
     * */
    public class UserLanguage : Enumeration
    {
        public UserLanguage(int id, string name, string isoCode, string lookupTableLang) : base(id, name) {
            this.IsoCode = isoCode;
            this.LookupTableLanguage = lookupTableLang;
        }

        public static UserLanguage Eng => new(1, "English", "en-CA", "DESC_EN");
        public static UserLanguage Fra => new(2, "Français", "fr-CA", "DESC_FR");

        public string LookupTableLanguage { get; set; }
        public string IsoCode { get; set;}

    }
}
