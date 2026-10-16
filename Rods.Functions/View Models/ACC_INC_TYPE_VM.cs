using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSB.RODS.Functions.Models
{
    internal class ACC_INC_TYPE_VM
    {
        public int ACC_INC_TYPE_ID { get; set; }

        public string DESC_ENG { get; set; } = null!;

        public string? DESC_FRE { get; set; }

        public int STATUS { get; set; }

        public int STATS_CATEGORY_ID { get; set; }
    }
}
