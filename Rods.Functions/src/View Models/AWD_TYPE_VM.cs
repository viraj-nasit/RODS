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
    internal class AWD_TYPE_VM
    {
        public int AWD_TYPE_ID { get; set; }

        public string DESC_ENG { get; set; } = null!;

        public string? DESC_FRE { get; set; }

        public string TC_AWD_TYPE { get; set; } = null!;

        public int STATUS { get; set; }

        public string? LAST_UPDATE_USER { get; set; }

        public DateTime? LAST_UPDATE_DT { get; set; }
    }
}
