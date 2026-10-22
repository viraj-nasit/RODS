using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class TrespasserRepository
    {
        private RodsDbContext _db;
        private readonly IMapper _mapper;

        #region Constructor
        public TrespasserRepository(RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _mapper = mapper;
        }
        #endregion
        public async Task<IEnumerable<TrespasserListVm>> GetTrespasserList(int OCC_ID)
        {
            return (await _db.TRESPASSER_LIST.Where(w => w.OCC_ID == OCC_ID).ToListAsync()).Select(c => _mapper.Map<TrespasserListVm>(c));
        }

        public async Task<TrespasserVm> GetTrespasser(int OCC_ID)
        {
            return _mapper.Map<TrespasserVm>(await _db.TRESPASSER.FindAsync(OCC_ID));
        }


        public async Task<bool> UpdateTRESPASSER(TrespasserVm t)
        {
            TRESPASSER? oldTrespasser = await _db.TRESPASSER.FindAsync(t.OccId);
            TRESPASSER newTrespasser = _mapper.Map<TRESPASSER>(t);

            if (oldTrespasser != null)
            {
                _db.Entry(oldTrespasser).CurrentValues.SetValues(newTrespasser);
            }
            else
            {
                await _db.TRESPASSER.AddAsync(newTrespasser);
            }

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> InsertTRESPASSER_LIST(TrespasserListVm tpl)
        {
            bool isSaved = false;

            IEnumerable<TRESPASSER_LIST> list = await _db.TRESPASSER_LIST.Where(w => w.OCC_ID == tpl.OccId).ToListAsync();

            TRESPASSER_LIST newTrespasser = _mapper.Map<TRESPASSER_LIST>(tpl);

            if (list.Count() > 0)
            {
                newTrespasser.TRESPASSER_SEQ = list.Max(seq => seq.TRESPASSER_SEQ) + 1;
            }
            else
            {
                newTrespasser.TRESPASSER_SEQ = 1;
            }

            {
                await _db.TRESPASSER_LIST.AddAsync(newTrespasser);
                isSaved = await _db.SaveChangesAsync() != 0;
            }
            return isSaved;
        }

        public async Task<bool> UpdateTRESPASSER_LIST(TrespasserListVm tpl)
        {
            bool isSaved = false;

            TRESPASSER_LIST? oldTpl = await _db.TRESPASSER_LIST.FindAsync(tpl.OccId, tpl.TrespasserSeq);
            TRESPASSER_LIST trespasserToUpdate = _mapper.Map<TRESPASSER_LIST>(tpl);

            if (oldTpl != null)
            {
                _db.Entry(oldTpl).CurrentValues.SetValues(trespasserToUpdate);
            }
            else
            {
                await _db.TRESPASSER_LIST.AddAsync(trespasserToUpdate);
            }

            isSaved = await _db.SaveChangesAsync() != 0;

            return isSaved;
        }

        public async Task<bool> DeleteTRESPASSER_LIST(int OCC_ID, int TRESPASSER_SEQ)
        {
            bool isSaved = false;

            TRESPASSER_LIST? oldTi = await _db.TRESPASSER_LIST.FindAsync(OCC_ID, TRESPASSER_SEQ);
            if (oldTi != null)
            {
                _db.TRESPASSER_LIST.Remove(oldTi);
                isSaved = await _db.SaveChangesAsync() != 0;
            }

            return isSaved;
        }
    }
}
