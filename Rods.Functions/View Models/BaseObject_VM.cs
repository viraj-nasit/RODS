using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSB.RODS.Functions.Models
{
    internal class BaseObject_VM
    {
        public int ID { get; set; }
        public string DESC_ENG { get; set; } = null!;
        public string DESC_FRE { get; set; } = null!;
        public int STATUS { get; set; }
        public DateTime? LAST_UPDATE_DT { get; set; }
        public string? LAST_UPDATE_USER { get; set; }
    }
}
