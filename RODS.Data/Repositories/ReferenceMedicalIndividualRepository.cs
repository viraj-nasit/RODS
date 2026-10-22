using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;

namespace TSB.RODS.Data.Repositories
{
    public class MedicalIndividualRepository
    {
        private RodsDbContext _db;
        private readonly IMapper _mapper;

        #region Constructor
        public MedicalIndividualRepository(RodsDbContext dbContext, IMapper mapper)
        {
            _db = dbContext;
            _mapper = mapper;
        }
        #endregion

        public async Task<IEnumerable<MedicalIndividualVm>> GetMedicalIndividualList(int OCC_ID)
        {
            return _mapper.Map<IEnumerable<MedicalIndividualVm>>(await _db.MEDICAL_INDIVIDUAL.Where(w => w.OCC_ID == OCC_ID).ToListAsync());
        }

        public async Task<MedicalIndividualVm> GetMedicalIndividual(int OCC_ID, int MEDICAL_INDIVIDUAL_SEQ)
        {
            return _mapper.Map<MedicalIndividualVm>(await _db.MEDICAL_INDIVIDUAL.FindAsync(OCC_ID, MEDICAL_INDIVIDUAL_SEQ));
        }


        public async Task<bool> UpdateMEDICAL_INDIVIDUAL(MedicalIndividualVm mi)
        {
            MEDICAL_INDIVIDUAL? oldMedical = await _db.MEDICAL_INDIVIDUAL.FindAsync(mi.OccId, mi.MedicalIndividualSeq);
            MEDICAL_INDIVIDUAL newMedical = _mapper.Map<MEDICAL_INDIVIDUAL>(mi);

            if (oldMedical != null)
            {
                _db.Entry(oldMedical).CurrentValues.SetValues(newMedical);
            }

            return await _db.SaveChangesAsync() != 0;
        }

        public async Task<bool> InsertMEDICAL_INDIVIDUAL(MedicalIndividualVm mi)
        {
            bool isSaved = false;

            IEnumerable<MEDICAL_INDIVIDUAL> list = await _db.MEDICAL_INDIVIDUAL.Where(w => w.OCC_ID == mi.OccId).ToListAsync();

            MEDICAL_INDIVIDUAL newMedical = _mapper.Map<MEDICAL_INDIVIDUAL>(mi);

            if (list.Count() > 0)
            {
                newMedical.MEDICAL_INDIVIDUAL_SEQ = list.Max(seq => seq.MEDICAL_INDIVIDUAL_SEQ) + 1;
            }
            else
            {
                newMedical.MEDICAL_INDIVIDUAL_SEQ = 1;
            }

            {
                await _db.MEDICAL_INDIVIDUAL.AddAsync(newMedical);
                isSaved = await _db.SaveChangesAsync() != 0;
            }
            return isSaved;
        }

        public async Task<bool> DeleteMEDICAL_INDIVIDUAL(int OCC_ID, int MEDICAL_INDIVIDUAL_SEQ)
        {
            bool isSaved = false;

            MEDICAL_INDIVIDUAL? oldMedical = await _db.MEDICAL_INDIVIDUAL.FindAsync(OCC_ID, MEDICAL_INDIVIDUAL_SEQ);
            if (oldMedical != null)
            {
                _db.MEDICAL_INDIVIDUAL.Remove(oldMedical);
                isSaved = await _db.SaveChangesAsync() != 0;
            }

            return isSaved;
        }
    }
}
