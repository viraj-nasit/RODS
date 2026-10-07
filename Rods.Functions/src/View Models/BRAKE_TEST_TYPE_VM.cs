using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSB.RODS.Functions.Models
{
    internal class BRAKE_TEST_TYPE_VM
    {
        public int BRAKE_TEST_TYPE_ID { get; set; }

        public string DESC_ENG { get; set; } = null!;

        public string? DESC_FRE { get; set; }

        public int STATUS { get; set; }
    }
}
