using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSB.RODS.Data;

namespace TSB.RODS.Data
{
    public class OccurrenceRepository : IRodsRepository
    {
        private RodsDbContext _db;

        public OccurrenceRepository(RodsDbContext dbContext)
        {
            this._db = dbContext;
        }

        public IQueryable<MyOccurrence> GetMyOccurrences(string userId)
        {
            IQueryable<MyOccurrence>? myOccList;

            myOccList = (from occ in _db.OCCURRENCE
                join acc in _db.ACC_INC_TYPE_L on occ.ACC_INC_TYPE_ID equals acc.ACC_INC_TYPE_ID into accocc
                join it in _db.INVESTIGATION_TEAM on occ.OCC_NO equals it.OCC_NO
                where occ.RELEASE_DT != null &&
                    occ.CLOSEOUT_IIC_DT == null
                orderby occ.OCC_DT descending
                from acc in accocc.DefaultIfEmpty()
                select new MyOccurrence
                {
                    OccNo = occ.OCC_NO,
                    AccIncTypeEng = acc.DESC_ENG,
                    AccIncTypeFre = acc.DESC_FRE,
                    OccDate = occ.OCC_DT,
                    ReleasedDate = occ.RELEASE_DT

                }).Distinct();

            return myOccList;
        }

        public IQueryable<MyOccurrence> GetAllUnreleasedOccurrences()
        {

            IQueryable<MyOccurrence>? myOccList;

            myOccList = 
                (from occ in _db.OCCURRENCE
                 join acc in _db.ACC_INC_TYPE_L on occ.ACC_INC_TYPE_ID equals acc.ACC_INC_TYPE_ID into accocc
                 //where occ.RELEASE_DT != null && occ.CLOSEOUT_IIC_DT == null
                 where occ.RELEASE_DT == null && occ.CLOSEOUT_IIC_DT == null //Show All Unreleased (No Released Date, no Closeout Date)
                 orderby occ.OCC_DT descending
                 from acc in accocc.DefaultIfEmpty()
                 select new MyOccurrence
                 {
                     OccNo = occ.OCC_NO,
                     AccIncTypeEng = acc.DESC_ENG,
                     AccIncTypeFre = acc.DESC_FRE,
                     OccDate = occ.OCC_DT,
                     ReleasedDate = occ.RELEASE_DT

                 });

            return myOccList;
        }

        public OCCURRENCE GetOCCURRENCE(string OCC_NO, bool? reload)
        {

            var oCCURRENCE = _db.OCCURRENCE.Where(o => o.OCC_NO == OCC_NO).FirstOrDefault();
            
            if (reload.HasValue && reload.Value == true && oCCURRENCE != null)
                _db.Entry(oCCURRENCE).Reload();
            
            return oCCURRENCE;

        }

        public bool UpdateOCCURRENCE(OCCURRENCE currentOccurrence)
        {
            bool isSaved = false;

            OCCURRENCE oldOccurrence = _db.OCCURRENCE.Find(currentOccurrence.OCC_ID);
            if (oldOccurrence != null)
            {
                _db.Entry(oldOccurrence).CurrentValues.SetValues(currentOccurrence);
                
                INVESTIGATION_TEAM? invTeam = oldOccurrence.INVESTIGATION_TEAM;
                if (invTeam != null) {
                    _db.Entry<INVESTIGATION_TEAM>(invTeam).CurrentValues.SetValues(currentOccurrence.INVESTIGATION_TEAM);
                }
                
                isSaved = (_db.SaveChanges() != 0);
            }

            return isSaved;
        }

        public void Dispose()
        {
            this._db.Dispose();
        }
    }
}
