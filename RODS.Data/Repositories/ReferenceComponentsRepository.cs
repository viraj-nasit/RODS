using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public partial class ComponentsRepository
    {
        private RodsDbContext _db;
        private readonly IMapper _mapper;

        #region Constructor
        public ComponentsRepository(RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _mapper = mapper;
        }
        #endregion

        #region component
        public async Task<IEnumerable<ComponentVm>> GetComponents(int OCC_ID)
        {
            return (await _db.COMPONENT.Where(w => w.OCC_ID == OCC_ID).ToListAsync()).Select(c => _mapper.Map<ComponentVm>(c));
        }
        public async Task<ComponentVm?> GetComponent(int OCC_ID, int COMPONENT_SEQ)
        {
            return _mapper.Map<ComponentVm>(await _db.COMPONENT.FindAsync(OCC_ID, COMPONENT_SEQ));
        }

        public async Task<bool> InsertCOMPONENT(ComponentVm c)
        {
            IEnumerable<ComponentVm> components = await GetComponents(c.OccId);

            if (components.Count() > 0)
            {
                c.ComponentSeq = components.Max(c => c.ComponentSeq) + 1;
            }
            else
            {
                c.ComponentSeq = 1;
            }

            await _db.COMPONENT.AddAsync(_mapper.Map<COMPONENT>(c));

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> UpdateCOMPONENT(ComponentVm c)
        {

            bool isSaved = false;

            {
                COMPONENT? oldComponent = await _db.COMPONENT.FindAsync(c.OccId, c.ComponentSeq);
                if (oldComponent != null)
                {
                    _db.Entry(oldComponent).CurrentValues.SetValues(_mapper.Map<COMPONENT>(c));
                    isSaved = await _db.SaveChangesAsync() != 0;
                }
            }
            return isSaved;
        }

        public async Task<bool> DeleteCOMPONENT(int OCC_ID, int COMPONENT_SEQ)
        {
            bool isSaved = false;

            {
                COMPONENT? cToDelete = await _db.COMPONENT.FindAsync(OCC_ID, COMPONENT_SEQ);
                if (cToDelete != null)
                {
                    _db.COMPONENT.Remove(cToDelete);
                    isSaved = await _db.SaveChangesAsync() != 0;
                }
            }
            return isSaved;
        }
        #endregion
    }
}
