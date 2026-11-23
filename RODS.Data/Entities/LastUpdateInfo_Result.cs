using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TSB.RODS.Data.Entities;

[Keyless]
public partial class LastUpdateInfo_Result
{
    public string Screen { get; set; }
    public DateTime? LAST_UPDATE_DT { get; set; }
    public string? LAST_UPDATE_USER { get; set; }
}

