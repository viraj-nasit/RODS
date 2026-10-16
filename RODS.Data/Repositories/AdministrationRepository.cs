using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TSB.RODS.Data.Enums;

namespace TSB.RODS.Data
{
    public class AdministrationRepository : IRodsRepository
    {
        private RodsDbContext _db;

        public AdministrationRepository(RodsDbContext _dbContext) {
            this._db = _dbContext;
        }

        public void Dispose()
        {
            _db.Dispose();
        }


        public bool InsertBaseObject(BaseObject obj, LookupTables lookup)
        {
            bool isSaved = false;

            switch (lookup)
            {
                case LookupTables.SubdivisionOwner:
                    SUBD_OWNER_L sUBD_OWNER_L = new SUBD_OWNER_L()
                    {
                        
                    };
                    break;
                case LookupTables.SubdivisionName:
                    break;
                case LookupTables.Station:
                    break;
                case LookupTables.YardOwner:
                    break;
                case LookupTables.TrackOwner:
                    break;
                case LookupTables.RailManufacturer:
                    break;
                case LookupTables.TrainOperator:
                    break;
                case LookupTables.ComponentManufacturer:
                    break;
                case LookupTables.LabName:
                    break;
                case LookupTables.ProductNameUN:
                    break;
                case LookupTables.PartName:
                    break;
                case LookupTables.ReportedBy:
                    break;
                case LookupTables.ReportingCompany:
                    break;
                case LookupTables.TownCity:
                    break;
                case LookupTables.MethodTrainControl:
                    break;
                case LookupTables.RollingStockType:
                    break;
                case LookupTables.VehicleType:
                    break;
                case LookupTables.Province:
                    break;
                case LookupTables.YardName:
                    break;
                default:
                    break;
            }

            return isSaved;
        }

        public bool InsertCITY_TOWN_L(CITY_TOWN_L c)
        {
            bool isSaved = false;

            {
                _db.CITY_TOWN_L.Add(c);
                isSaved = (_db.SaveChanges() != 0);
            }
            return isSaved;
        }



        private dynamic UpdateObject(dynamic obj, BaseObject baseObject)
        {
            obj.DESC_ENG = baseObject.DESC_ENG;
            obj.DESC_FRE = baseObject.DESC_FRE;
            obj.STATUS = baseObject.STATUS;
            obj.LAST_UPDATE_DT = System.DateTime.Now;
            string userName = Environment.UserName;
            obj.LAST_UPDATE_USER = userName[..Math.Min(userName.Length, 10)].ToUpperInvariant();

            return obj;
        }


    }
}
