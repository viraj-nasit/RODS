using TSB.RODS.Data;

namespace TSB.RODS.Data.Repositories
{
    public partial class TracksRepository
    {
        private RodsDbContext _db;

        #region Constructor
        public TracksRepository(RodsDbContext dbContext)
        {
            _db = dbContext;
        }
        #endregion

        public bool UpdateTRACK_GEOMETRY(TRACK_GEOMETRY tg)
        {
            bool isUpdated = false;

            TRACK_GEOMETRY oldTg = _db.TRACK_GEOMETRY.Find(tg.OCC_ID);

            if (oldTg != null)
            {

                _db.Entry(oldTg).CurrentValues.SetValues(tg);
            }
            else
            {
                _db.TRACK_GEOMETRY.Add(tg);
            }

            isUpdated = _db.SaveChanges() > 0;

            return isUpdated;
        }

        public Task<TRACK_GEOMETRY?> GetTRACK_GEOMETRY(int OCC_ID)
        {
            return GetGeometryRecordAsync(OCC_ID);
        }

        public bool UpdateRAIL(RAIL RAIL)
        {
            bool isUpdated = false;

            RAIL oldRail = _db.RAIL.Find(RAIL.OCC_ID);

            if (oldRail != null)
            {

                _db.Entry(oldRail).CurrentValues.SetValues(RAIL);
            }
            else
            {
                _db.RAIL.Add(RAIL);
            }

            isUpdated = _db.SaveChanges() > 0;

            return isUpdated;
        }
        public RAIL GetRAIL(int OCC_ID)
        {
            return _db.RAIL.Find(OCC_ID);
        }
        public bool UpdateTIE_PLATE(TIE_PLATE tp)
        {
            bool isUpdated = false;

            TIE_PLATE oldTp = _db.TIE_PLATE.Find(tp.OCC_ID);

            if (oldTp != null)
            {
                // Existing API callers may omit the new values when editing other fields.
                // Preserve those values only while their corresponding Legacy field is unchanged.
                if (tp.TIE_PLATE_SIZE_VALUE is null && tp.TIE_PLATE_SIZE == oldTp.TIE_PLATE_SIZE)
                {
                    tp.TIE_PLATE_SIZE_VALUE = oldTp.TIE_PLATE_SIZE_VALUE;
                    tp.TIE_PLATE_SIZE_SOURCE = oldTp.TIE_PLATE_SIZE_SOURCE;
                }
                if (tp.GUARD_RAIL_GAUGE_VALUE is null && tp.GUARD_RAIL_GAUGE == oldTp.GUARD_RAIL_GAUGE)
                {
                    tp.GUARD_RAIL_GAUGE_VALUE = oldTp.GUARD_RAIL_GAUGE_VALUE;
                    tp.GUARD_RAIL_GAUGE_SOURCE = oldTp.GUARD_RAIL_GAUGE_SOURCE;
                }
                if (tp.RAIL_WT_VALUE is null && tp.RAIL_WT == oldTp.RAIL_WT)
                {
                    tp.RAIL_WT_VALUE = oldTp.RAIL_WT_VALUE;
                    tp.RAIL_WT_SOURCE = oldTp.RAIL_WT_SOURCE;
                }
                if (tp.TURNOUT_NO_TEXT is null && tp.TURNOUT_NO == oldTp.TURNOUT_NO)
                {
                    tp.TURNOUT_NO_TEXT = oldTp.TURNOUT_NO_TEXT;
                    tp.TURNOUT_NO_SOURCE = oldTp.TURNOUT_NO_SOURCE;
                }
                _db.Entry(oldTp).CurrentValues.SetValues(tp);
            }
            else
            {
                _db.TIE_PLATE.Add(tp);
            }

            isUpdated = _db.SaveChanges() > 0;

            return isUpdated;
        }
        public TIE_PLATE GetTIE_PLATE(int OCC_ID)
        {
            return _db.TIE_PLATE.Find(OCC_ID);
        }
        public bool UpdateTRACK(TRACK track)
        {
            bool isUpdated = false;

            TRACK oldTrack = _db.TRACK.Find(track.OCC_ID);

            if (oldTrack != null)
            {

                _db.Entry(oldTrack).CurrentValues.SetValues(track);
            }
            else
            {
                _db.TRACK.Add(track);
            }

            isUpdated = _db.SaveChanges() > 0;

            return isUpdated;
        }
        public TRACK GetTRACK(int OCC_ID)
        {
            return _db.TRACK.Find(OCC_ID);
        }

        public bool UpdateTRACK_INSPECT(TRACK_INSPECT ti)
        {
            bool isUpdated = false;

            TRACK_INSPECT oldTi = _db.TRACK_INSPECT.Find(ti.OCC_ID, ti.TRACK_INSPECT_SEQ);

            if (oldTi != null)
            {

                _db.Entry(oldTi).CurrentValues.SetValues(ti);
            }
            else
            {
                _db.TRACK_INSPECT.Add(ti);
            }

            isUpdated = _db.SaveChanges() > 0;

            return isUpdated;
        }

        public bool DeleteTRACK_INSPECT(TRACK_INSPECT ti)
        {
            bool isSaved = false;

            TRACK_INSPECT oldTi = _db.TRACK_INSPECT.Find(ti.OCC_ID, ti.TRACK_INSPECT_SEQ);
            if (oldTi != null)
            {
                _db.TRACK_INSPECT.Remove(oldTi);
                isSaved = _db.SaveChanges() != 0;
            }

            return isSaved;
        }

        public TRACK_INSPECT GetTRACK_INSPECT(int OCC_ID, int TRACK_INSPECT_SEQ)
        {
            return _db.TRACK_INSPECT.Find(OCC_ID, TRACK_INSPECT_SEQ);
        }
    }
}
