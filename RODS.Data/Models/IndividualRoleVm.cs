using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TSB.RODS.Data.Models
{
    public class IndividualRoleVm
    {
        public int IndividualRoleId { get; set; }
        public string DescEng { get; set; } = null!;
        public string? DescFre { get; set; }
        public string CategoryEng { get; set; } = null!;
        public string? CategoryFre { get; set; }
        public int Status { get; set; }
        public string? LastUpdateUser { get; set; }
        public DateTime? LastUpdateDt { get; set; }
    }
}