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
    internal class ADJ_LAND_TYPE_VM
    {
        public int ADJ_LAND_TYPE_ID { get; set; }

        public string DESC_ENG { get; set; } = null!;

        public string? DESC_FRE { get; set; }

        public int STATUS { get; set; }

    }
}
