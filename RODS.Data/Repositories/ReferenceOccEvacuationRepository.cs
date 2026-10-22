using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class OccEvacuationRepository
    {
        private RodsDbContext _db;
        private readonly IMapper _mapper;

        #region Constructor
        public OccEvacuationRepository(RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _mapper = mapper;
        }
        #endregion

        #region evacuation
        public async Task<OccEvacuationVm?> GetOccEvacuation(int OCC_ID)
        {
            return _mapper.Map<OccEvacuationVm>(await _db.OCC_EVACUATION.FindAsync(OCC_ID));
        }

        public async Task<IEnumerable<EvacuationAgencyVm>> GetEvacuationAgency(int OCC_ID)
        {
            return _mapper.Map<IEnumerable<EvacuationAgencyVm>>(await _db.EVACUATION_AGENCY.Where(o => o.OCC_ID == OCC_ID).ToListAsync());
        }

        public async Task<bool> UpdateOCC_EVACUATION(OccEvacuationVm evac, ICollection<EvacuationAgencyVm> agencies)
        {
            //Delete existing rows from the Agencies' list:
            var _agencies = _db.EVACUATION_AGENCY.Where(o => o.OCC_ID == evac.OccId);
            if (await _agencies.AnyAsync())
            {
                _db.EVACUATION_AGENCY.RemoveRange(_agencies);
            }

            //Replace with new checked values if any
            if (agencies != null && agencies.Count > 0)
            {
                await _db.EVACUATION_AGENCY.AddRangeAsync(_mapper.Map<IEnumerable<EVACUATION_AGENCY>>(agencies));
            }

            OCC_EVACUATION? oldEvac = await _db.OCC_EVACUATION.FindAsync(evac.OccId);
            OCC_EVACUATION newEvac = _mapper.Map<OCC_EVACUATION>(evac);
            if (oldEvac != null)
            {
                _db.Entry(oldEvac).CurrentValues.SetValues(newEvac);
            }
            else
            {
                await _db.OCC_EVACUATION.AddAsync(newEvac);
            }

            return await _db.SaveChangesAsync() != 0;

        }

        #endregion
    }
}
