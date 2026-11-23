using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSB.RODS.Data.Entities;

namespace TSB.RODS.Data;

public partial class RodsDbContext 
{
    public virtual DbSet<LastUpdateInfo_Result> Get_LastUpdateInfo_Result { get; set; } = null!;
    public async Task<List<LastUpdateInfo_Result>> Get_LastUpdateInfo(string occNo, string lang, CancellationToken cancellationToken = default)
    {
        return await Get_LastUpdateInfo_Result
            .FromSqlInterpolated($"EXECUTE dbo.Get_LastUpdateInfo {occNo}, {lang}")
            .ToListAsync(cancellationToken);
    }
}
