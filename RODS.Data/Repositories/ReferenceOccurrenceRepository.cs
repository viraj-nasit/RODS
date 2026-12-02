using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TSB.RODS.Data.Core;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.OpenAPIs.CASS;
using TSB.RODS.Data.OpenAPIs.TimeReporting;
using TSB.RODS.Data.OpenAPIs.WMM;
using static TSB.RODS.Data.Enumerations.Enums;


namespace TSB.RODS.Data.Repositories
{
    public class OccurrenceRepository
    {
        private RodsDbContext _db;
        private readonly ILogger<OccurrenceRepository> _logger;
        private readonly IMapper _mapper;
        private readonly IWMMServiceClient _wmmServiceClient;
        private readonly ICassServiceClient _cassServiceClient;
        private readonly ITimeReportingServiceClient _timeReportingServiceClient;


        public OccurrenceRepository(ILoggerFactory loggerFactory, RodsDbContext dbContext, IMapper mapper, IWMMServiceClient wmmServiceClient, ICassServiceClient cassServiceClient, ITimeReportingServiceClient timeReportingServiceClient)
        {
            _db = dbContext;
            _logger = loggerFactory.CreateLogger<OccurrenceRepository>();
            _mapper = mapper;
            _wmmServiceClient = wmmServiceClient;
            _cassServiceClient = cassServiceClient;
            _timeReportingServiceClient = timeReportingServiceClient;
        }

        // Keep the legacy visibility rule; filtering and paging stay in SQL.
        public async Task<OccurrenceSearchPageVm> SearchOccurrencesAsync(
            OccurrenceSearch criteria, RodsUserClass userClass, int page, int pageSize,
            string sortBy, bool descending, string language, CancellationToken cancellationToken)
        {
            var query = VisibleOccurrences(userClass);
            var number = criteria.OCC_NO?.Trim().ToUpperInvariant();
            if (!string.IsNullOrEmpty(number))
            {
                if (number.Contains('*'))
                {
                    var pattern = number.Replace("\\", "\\\\").Replace("%", "\\%")
                        .Replace("_", "\\_").Replace("[", "\\[").Replace("*", "%");
                    query = query.Where(o => EF.Functions.Like(o.OCC_NO.ToUpper(), pattern, "\\"));
                }
                else query = query.Where(o => o.OCC_NO.ToUpper() == number);
            }
            if (criteria.OCC_DT.HasValue)
            {
                var date = criteria.OCC_DT.Value.Date;
                query = query.Where(o => o.OCC_DT.Date == date);
            }
            else
            {
                if (criteria.DT_FROM.HasValue)
                {
                    var from = criteria.DT_FROM.Value.Date;
                    query = query.Where(o => o.OCC_DT >= from);
                }
                if (criteria.DT_TO.HasValue)
                {
                    var to = criteria.DT_TO.Value.Date;
                    query = query.Where(o => o.OCC_DT.Date <= to);
                }
            }
            if (criteria.CLASS_ID.HasValue) query = query.Where(o => o.CLASS_ID == criteria.CLASS_ID);
            if (criteria.OCC_TYPE_ID.HasValue) query = query.Where(o => o.OCC_TYPE_ID == criteria.OCC_TYPE_ID);
            if (criteria.ACC_INC_TYPE_ID.HasValue) query = query.Where(o => o.ACC_INC_TYPE_ID == criteria.ACC_INC_TYPE_ID);
            if (criteria.SUBD_OWNER_ID.HasValue) query = query.Where(o => o.SUBD_OWNER_ID == criteria.SUBD_OWNER_ID);
            if (criteria.SUBD_NAME_ID.HasValue) query = query.Where(o => o.SUBD_NAME_ID == criteria.SUBD_NAME_ID);
            if (criteria.SUBD_MILEAGE.HasValue) query = query.Where(o => o.SUBD_MILEAGE == criteria.SUBD_MILEAGE);
            if (criteria.PROVINCE_ID.HasValue) query = query.Where(o => o.PROVINCE_ID == criteria.PROVINCE_ID);
            if (criteria.CITY_TOWN_ID.HasValue) query = query.Where(o => o.CITY_TOWN_ID == criteria.CITY_TOWN_ID);

            var count = await query.CountAsync(cancellationToken);
            var rows = query.Select(o => new OccurrenceSearchRowVm
            {
                OccNo = o.OCC_NO,
                OccDate = o.OCC_DT,
                ReleasedDate = o.RELEASE_DT,
                AccIncTypeEng = o.ACC_INC_TYPE == null ? "" : o.ACC_INC_TYPE.DESC_ENG,
                AccIncTypeFre = o.ACC_INC_TYPE == null ? "" : o.ACC_INC_TYPE.DESC_FRE ?? o.ACC_INC_TYPE.DESC_ENG,
                OccClassEng = o.CLASS == null ? "" : o.CLASS.DESC_ENG,
                OccClassFre = o.CLASS == null ? "" : o.CLASS.DESC_FRE ?? o.CLASS.DESC_ENG,
                ProvinceEng = o.PROVINCE == null ? "" : o.PROVINCE.DESC_ENG,
                ProvinceFre = o.PROVINCE == null ? "" : o.PROVINCE.DESC_FRE ?? o.PROVINCE.DESC_ENG
            });
            var offset = (page - 1) * pageSize;
            return new OccurrenceSearchPageVm
            {
                Items = await OrderOccurrences(rows, sortBy, descending, language)
                    .Skip(offset).Take(pageSize).ToListAsync(cancellationToken),
                TotalCount = count
            };
        }

        private IQueryable<OCCURRENCE> VisibleOccurrences(RodsUserClass userClass)
        {
            var query = _db.OCCURRENCE.AsNoTracking();
            return userClass switch
            {
                RodsUserClass.RODS_ADMIN => query,
                RodsUserClass.RODS_USERS => query.Where(o => o.RELEASE_DT != null),
                _ => query.Where(o => false)
            };
        }

        private static IOrderedQueryable<OccurrenceSearchRowVm> OrderOccurrences(
            IQueryable<OccurrenceSearchRowVm> rows, string sortBy, bool descending, string language)
        {
            IOrderedQueryable<OccurrenceSearchRowVm> ordered = sortBy switch
            {
                "occNo" => descending ? rows.OrderByDescending(o => o.OccNo) : rows.OrderBy(o => o.OccNo),
                "releasedDate" => descending ? rows.OrderByDescending(o => o.ReleasedDate) : rows.OrderBy(o => o.ReleasedDate),
                "accIncType" when language == "fr" => descending ? rows.OrderByDescending(o => o.AccIncTypeFre) : rows.OrderBy(o => o.AccIncTypeFre),
                "accIncType" => descending ? rows.OrderByDescending(o => o.AccIncTypeEng) : rows.OrderBy(o => o.AccIncTypeEng),
                "occClass" when language == "fr" => descending ? rows.OrderByDescending(o => o.OccClassFre) : rows.OrderBy(o => o.OccClassFre),
                "occClass" => descending ? rows.OrderByDescending(o => o.OccClassEng) : rows.OrderBy(o => o.OccClassEng),
                "province" when language == "fr" => descending ? rows.OrderByDescending(o => o.ProvinceFre) : rows.OrderBy(o => o.ProvinceFre),
                "province" => descending ? rows.OrderByDescending(o => o.ProvinceEng) : rows.OrderBy(o => o.ProvinceEng),
                _ => descending ? rows.OrderByDescending(o => o.OccDate) : rows.OrderBy(o => o.OccDate)
            };
            return ordered.ThenBy(o => o.OccNo);
        }

        public async Task<CreateOccurrenceResponseVm?> CreateOccurrenceOccServiceAsync(CreateOccurrenceRequestVm occVM)
        {

            if (occVM == null)
            {
                return null;
            }

            string regionForOccNo = !string.IsNullOrEmpty(occVM.RegionOccDisplay)
                ? occVM.RegionOccDisplay : occVM.RegionOccDisplay;

            string OccNo = await GetNextAvailableOccurrenceNo(occVM.OccDate, regionForOccNo, occVM.LastUsedWmmOccNo);

            if (string.IsNullOrEmpty(OccNo))
            {
                return null;
            }

            OCCURRENCE occ = occVM.ToEntity();

            occ.OCC_ID = await _db.OCCURRENCE.MaxAsync(o => o.OCC_ID) + 1;

            occ.OCC_NO = OccNo;
            occ.OCC_DT = occVM.OccDate;
            occ.OCC_TIME = Convert.ToInt32(occVM.OccDate.Hour.ToString("D2") + occVM.OccDate.Minute.ToString("D2"));
            occ.OCC_YEAR = occVM.OccDate.Year;
            occ.OCC_TYPE_ID = 1;

            if (!string.IsNullOrEmpty(occVM.TimeZoneDisplay))
            {
                TIMEZONE_L? tz = await _db.TIMEZONE_L.FirstOrDefaultAsync(t => t.STATUS == 0 && t.DESC_ENG.Contains(occVM.TimeZoneDisplay));

                if (tz != null)
                    occ.TIMEZONE_ID = tz.TIMEZONE_ID;
            }

            if (!string.IsNullOrEmpty(occVM.ClassDisplay))
            {
                CLASS_L? occClass = await _db.CLASS_L.FirstOrDefaultAsync(c => c.STATUS == 0 && c.DESC_ENG.Contains(occVM.ClassDisplay));

                if (occClass != null)
                    occ.CLASS_ID = occClass.CLASS_ID;
            }

            if (!string.IsNullOrEmpty(occVM.RegionOccDisplay))
            {
                REGION_L? regionOcc = await _db.REGION_L.FirstOrDefaultAsync(r => r.STATUS == 0 && r.DESC_ENG.Contains(occVM.RegionOccDisplay));

                if (regionOcc != null)
                    occ.REGION_OCC_ID = regionOcc.REGION_ID;
            }

            if (!string.IsNullOrEmpty(occVM.WorkspaceUrl))
                occ.WS_URL = occVM.WorkspaceUrl;

            occ.ENTRY_DT = DateTime.Now;
            occ.LAST_UPDATE_DT = occVM.LastUpdatedDate == null ? DateTime.Now : occVM.LastUpdatedDate;
            occ.LAST_UPDATE_USER = string.IsNullOrEmpty(occVM.LastUpdatedUser) ? "RODS" : occVM.LastUpdatedUser;

            await _db.OCCURRENCE.AddAsync(occ);
            await _db.SaveChangesAsync();

            occVM.ModalOccId = occ.OCC_ID;

            INVESTIGATION_TEAM investTeam = new INVESTIGATION_TEAM
            {
                OCC_ID = occ.OCC_ID,
                OCC_NO = occ.OCC_NO
            };

            if (!string.IsNullOrEmpty(occVM.RegionRespDisplay))
            {
                REGION_L? regionResp = await _db.REGION_L.FirstOrDefaultAsync(r => r.STATUS == 0 && r.DESC_ENG.Contains(occVM.RegionRespDisplay));

                if (regionResp != null)
                    investTeam.REGION_ID = regionResp.REGION_ID;
            }

            await _db.INVESTIGATION_TEAM.AddAsync(investTeam);
            await _db.SaveChangesAsync();

            return new CreateOccurrenceResponseVm
            {
                OccNo = occ.OCC_NO,
                ModalOccID = occVM.ModalOccId
            };

        }
        public async Task<IEnumerable<MyOccurrence>> GetMyOccurrences(string userId, bool isAdmin)
        {
            List<MyOccurrence>? myOccList = await (from occ in _db.OCCURRENCE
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

                                                   }).Distinct().ToListAsync();


            IEnumerable<RODS.Data.OpenAPIs.CASS.IndividualInvestigation> userInvestigationList =
                await _cassServiceClient.RetrieveIndividualInvestigationsAsync("RODS", int.Parse(userId), false, null);

            List<MyOccurrence> myOccs = (from occ in myOccList
                                         join inv in userInvestigationList on occ.OccNo equals inv.OccNo
                                         select occ
                                              ).ToList();

            if (isAdmin)
            {
                List<MyOccurrence> unreleasedOccs = await GetAllUnreleasedOccurrences().ToListAsync();
                myOccs.AddRange(unreleasedOccs);
            }

            return myOccs.GroupBy(o => o.OccNo).Select(x => x.First()).ToList();
        }

        public async Task<MyOccurrencesPage> GetMyOccurrencesPage(
            int cassIndividualId, bool isAdmin, int page, int pageSize,
            string sortBy, bool descending, bool french, CancellationToken cancellationToken)
        {
            var investigations = await _cassServiceClient.RetrieveIndividualInvestigationsAsync(
                "RODS", cassIndividualId, false, null, cancellationToken);
            var occurrenceNumbers = investigations
                .Where(investigation => investigation.OccNo != null)
                .Select(investigation => investigation.OccNo)
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            var query = _db.OCCURRENCE.AsNoTracking()
                .Where(occ => occ.CLOSEOUT_IIC_DT == null &&
                    ((occ.RELEASE_DT != null &&
                        occurrenceNumbers.Contains(EF.Functions.Collate(occ.OCC_NO, "Latin1_General_100_BIN2")) &&
                        _db.INVESTIGATION_TEAM.Any(team => team.OCC_NO == occ.OCC_NO)) ||
                     (isAdmin && occ.RELEASE_DT == null)))
                .Select(occ => new MyOccurrence
                {
                    OccNo = occ.OCC_NO,
                    AccIncTypeEng = occ.ACC_INC_TYPE == null ? null! : occ.ACC_INC_TYPE.DESC_ENG,
                    AccIncTypeFre = occ.ACC_INC_TYPE == null ? null! : occ.ACC_INC_TYPE.DESC_FRE,
                    OccDate = occ.OCC_DT,
                    ReleasedDate = occ.RELEASE_DT
                });

            var totalItems = await query.CountAsync(cancellationToken);
            IOrderedQueryable<MyOccurrence> ordered = (sortBy, descending) switch
            {
                ("occNo", false) => query.OrderBy(occ => occ.OccNo),
                ("occNo", true) => query.OrderByDescending(occ => occ.OccNo),
                ("type", false) => query.OrderBy(occ => (french ? occ.AccIncTypeFre : occ.AccIncTypeEng) ?? ""),
                ("type", true) => query.OrderByDescending(occ => (french ? occ.AccIncTypeFre : occ.AccIncTypeEng) ?? ""),
                ("occDate", false) => query.OrderBy(occ => occ.OccDate),
                ("occDate", true) => query.OrderByDescending(occ => occ.OccDate),
                ("releasedDate", false) => query.OrderBy(occ => occ.ReleasedDate),
                ("releasedDate", true) => query.OrderByDescending(occ => occ.ReleasedDate),
                _ => throw new ArgumentOutOfRangeException(nameof(sortBy))
            };

            var items = await ordered.ThenBy(occ => occ.OccNo)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return new MyOccurrencesPage { Items = items, TotalItems = totalItems };
        }

        public async Task<List<LastUpdateInfo>> GetLastUpdateInfoAsync(
            string oCC_NO, string lang, CancellationToken cancellationToken = default)
        {
            var updates = await _db.Get_LastUpdateInfo(oCC_NO, lang, cancellationToken);
            return updates.Select(l => new LastUpdateInfo
            {
                LastUpdateDate = l.LAST_UPDATE_DT,
                LastUpdateUser = l.LAST_UPDATE_USER,
                ScreenName = l.Screen,
                TimeZone = "(EST)"
            }).ToList();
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
        public async Task<bool> InsertContributingCauseCode(ContributingCauseCodesVm ccc)
        {
            bool isSaved = false;

            CONTRIBUTING_CAUSE_CODES cccdb = ccc.ToEntity();
            if (_db.Entry(cccdb).State != EntityState.Detached)
            {
                _db.Entry(cccdb).State = EntityState.Added;
            }
            else
            {
                await _db.CONTRIBUTING_CAUSE_CODES.AddAsync(cccdb);
            }

            isSaved = await _db.SaveChangesAsync() != 0;

            return isSaved;
        }
        public async Task<bool> DeleteContributingCauseCode(int occ_id, int cause_code_id)
        {
            bool isSaved = false;

            CONTRIBUTING_CAUSE_CODES? cToDelete = await _db.CONTRIBUTING_CAUSE_CODES.FindAsync(occ_id, cause_code_id);
            if (cToDelete != null)
            {
                _db.CONTRIBUTING_CAUSE_CODES.Remove(cToDelete);
                isSaved = await _db.SaveChangesAsync() != 0;
            }

            return isSaved;
        }
        public async Task<CITY_TOWN_L?> GetCityById(int cityId)
        {
            return await _db.CITY_TOWN_L.Where(c => c.CITY_TOWN_ID == cityId).FirstOrDefaultAsync();
        }

        public async Task<OccurrenceVm?> GetOccurrenceAsync(
            string OCC_NO, RodsUserClass? userClass = null, CancellationToken cancellationToken = default)
        {
            var query = userClass.HasValue ? VisibleOccurrences(userClass.Value) : _db.OCCURRENCE;
            var normalized = OCC_NO.ToUpperInvariant();
            return _mapper.Map<OccurrenceVm>(await query
                .FirstOrDefaultAsync(o => o.OCC_NO.ToUpper() == normalized, cancellationToken));
        }

        public async Task<OccurrenceVm?> GetOccurrenceAsync(int occId) => _mapper.Map<OccurrenceVm>(await _db.OCCURRENCE.FindAsync(occId));

        public async Task<List<int>> GetContributingCauseIdsAsync(int occId, CancellationToken cancellationToken) =>
            await _db.CONTRIBUTING_CAUSE_CODES.AsNoTracking().Where(c => c.OCC_ID == occId)
                .OrderBy(c => c.CAUSE_CODE_ID).Select(c => c.CAUSE_CODE_ID).ToListAsync(cancellationToken);

        public async System.Threading.Tasks.Task UpdateOccurrenceOverviewAsync(
            int occId, UpdateOccurrenceOverviewRequest input, string user, bool requireOpen, CancellationToken cancellationToken)
        {
            var occurrence = await _db.OCCURRENCE.FirstOrDefaultAsync(o => o.OCC_ID == occId, cancellationToken)
                ?? throw new KeyNotFoundException("Occurrence not found.");
            if (requireOpen && occurrence.CLOSEOUT_IIC_DT < DateTime.Now)
                throw new UnauthorizedAccessException();

            ValidateOccurrenceOverviewValues(input);
            await ValidateOccurrenceOverviewLookupsAsync(occurrence, input, cancellationToken);
            await UpdateOverviewCausesAsync(occurrence, input, cancellationToken);
            await RemoveInapplicableOverviewDetailsAsync(
                occurrence, input.AccIncTypeId, input.SubdNameId, input.SubdMileage, cancellationToken);

            if (input.SubdOwnerId.HasValue)
                occurrence.SUBD_OWNER_ABBREV_ENG = await _db.SUBD_OWNER_L
                    .Where(x => x.SUBD_OWNER_ID == input.SubdOwnerId)
                    .Select(x => x.SUBD_OWNER_ABBREV_ENG).SingleAsync(cancellationToken);

            _mapper.Map(input, occurrence);
            occurrence.COLLISION_TYPE_ID = input.AccIncTypeId is 29 or 31 or 33 or 49 || input.AfterDerailInd == 1
                ? input.CollisionTypeId : null;
            occurrence.LAST_UPDATE_DT = DateTime.Now;
            occurrence.LAST_UPDATE_USER = user;
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async System.Threading.Tasks.Task UpdateClosedOccurrenceTypesAsync(
            int occId, UpdateClosedOccurrenceTypesRequest input, string user, CancellationToken cancellationToken)
        {
            var occurrence = await _db.OCCURRENCE.FirstOrDefaultAsync(o => o.OCC_ID == occId, cancellationToken)
                ?? throw new KeyNotFoundException("Occurrence not found.");
            if (occurrence.CLOSEOUT_IIC_DT is null || occurrence.CLOSEOUT_IIC_DT >= DateTime.Now)
                throw new UnauthorizedAccessException();
            await ValidateOverviewTypesAsync(occurrence, input.OccTypeId, input.AccIncTypeId, cancellationToken);
            if (occurrence.ACC_INC_TYPE_ID != input.AccIncTypeId)
                await RemoveInapplicableOverviewDetailsAsync(
                    occurrence, input.AccIncTypeId, occurrence.SUBD_NAME_ID, occurrence.SUBD_MILEAGE, cancellationToken);
            occurrence.OCC_TYPE_ID = input.OccTypeId;
            occurrence.ACC_INC_TYPE_ID = input.AccIncTypeId;
            occurrence.LAST_UPDATE_DT = DateTime.Now;
            occurrence.LAST_UPDATE_USER = user;
            await _db.SaveChangesAsync(cancellationToken);
        }

        private async System.Threading.Tasks.Task UpdateOverviewCausesAsync(
            OCCURRENCE occurrence, UpdateOccurrenceOverviewRequest input, CancellationToken cancellationToken)
        {
            var change = input.ContributingCauseChange;
            if (change != null && !change.AddCauseCodeId.HasValue && !change.RemoveCauseCodeId.HasValue)
                throw new ArgumentException("A contributing cause change is required.");

            var causeIdsToValidate = new List<int>();
            if (input.PrimeRwyCauseCodeId.HasValue && input.PrimeRwyCauseCodeId != occurrence.PRIME_RWY_CAUSE_CODE_ID)
                causeIdsToValidate.Add(input.PrimeRwyCauseCodeId.Value);
            if (change?.AddCauseCodeId is int addedId)
                causeIdsToValidate.Add(addedId);

            var distinctIds = causeIdsToValidate.Distinct().ToArray();
            if (distinctIds.Length > 0)
            {
                var validIds = await (from child in _db.CAUSE_CODE_L
                    join parent in _db.CAUSE_CODE_L on child.CAUSE_CODE_PARENT_ID equals parent.CAUSE_CODE_ID
                    join root in _db.CAUSE_CODE_L on parent.CAUSE_CODE_PARENT_ID equals root.CAUSE_CODE_ID
                    where root.CAUSE_CODE_PARENT_ID == null && distinctIds.Contains(child.CAUSE_CODE_ID)
                    select child.CAUSE_CODE_ID).Distinct().ToListAsync(cancellationToken);
                if (validIds.Count != distinctIds.Length)
                    throw new ArgumentException("Select a third-level cause code.");
            }

            if (change?.AddCauseCodeId != null && change.AddCauseCodeId == input.PrimeRwyCauseCodeId)
                throw new ArgumentException("Primary and contributing causes must be different.");
            if (input.PrimeRwyCauseCodeId.HasValue &&
                await _db.CONTRIBUTING_CAUSE_CODES.AnyAsync(
                    c => c.OCC_ID == occurrence.OCC_ID && c.CAUSE_CODE_ID == input.PrimeRwyCauseCodeId &&
                         c.CAUSE_CODE_ID != (change == null ? null : change.RemoveCauseCodeId), cancellationToken))
                throw new ArgumentException("Primary and contributing causes must be different.");

            if (change == null) return;
            CONTRIBUTING_CAUSE_CODES? removed = null;
            if (change.RemoveCauseCodeId.HasValue)
            {
                removed = await _db.CONTRIBUTING_CAUSE_CODES.FirstOrDefaultAsync(
                    c => c.OCC_ID == occurrence.OCC_ID && c.CAUSE_CODE_ID == change.RemoveCauseCodeId, cancellationToken)
                    ?? throw new ArgumentException("The contributing cause no longer exists.");
            }
            if (change.AddCauseCodeId.HasValue && change.AddCauseCodeId != change.RemoveCauseCodeId &&
                await _db.CONTRIBUTING_CAUSE_CODES.AnyAsync(
                    c => c.OCC_ID == occurrence.OCC_ID && c.CAUSE_CODE_ID == change.AddCauseCodeId, cancellationToken))
                throw new ArgumentException("The contributing cause already exists.");
            if (change.AddCauseCodeId == change.RemoveCauseCodeId) return;
            if (removed != null) _db.CONTRIBUTING_CAUSE_CODES.Remove(removed);
            if (change.AddCauseCodeId.HasValue)
                _db.CONTRIBUTING_CAUSE_CODES.Add(new CONTRIBUTING_CAUSE_CODES {
                    OCC_ID = occurrence.OCC_ID, OCC_NO = occurrence.OCC_NO, CAUSE_CODE_ID = change.AddCauseCodeId.Value
                });
        }

        private static void ValidateOccurrenceOverviewValues(UpdateOccurrenceOverviewRequest input)
        {
            static bool InvalidMileage(decimal? value) =>
                value is < 0 or > 999.99m || (value.HasValue && decimal.Round(value.Value, 2) != value);

            var indicators = new[] { input.FraReportableInd, input.CollisionRiskInd, input.AfterDerailInd,
                input.FireInd, input.ExplosionInd, input.EvacuationInd, input.FuelLostInd, input.InjuriesInd,
                input.DgReleasedNotFromDgCarsInd, input.RunawayRollingStockInd, input.WlDerailInd,
                input.WlSecurementInd, input.WlSwitchingWithoutAirInd, input.WlLossOfControlInd,
                input.DgCarsInvolvedInd, input.DgReleasedCarInd, input.DerailedRsInd };
            if ((input.OccTypeId != 2 && !input.AccIncTypeId.HasValue) ||
                !input.ActivityTypeId.HasValue || !input.NoTrainInvolved.HasValue ||
                !input.SubdOwnerId.HasValue || !input.SubdNameId.HasValue || !input.SubdMileage.HasValue ||
                !input.ProvinceId.HasValue || !input.PlaceId.HasValue || !input.CityTownId.HasValue ||
                !input.TotRsInvolved.HasValue ||
                (input.AccIncTypeId is 29 or 31 or 33 or 49 && !input.CollisionTypeId.HasValue))
                throw new ArgumentException("Required occurrence overview fields are missing.");
            if (indicators.Any(value => value is not (null or 0 or 1)) ||
                input.NoTrainInvolved is < 0 or > 9 ||
                input.SpurName?.Length > 30 ||
                InvalidMileage(input.SubdMileage) ||
                InvalidMileage(input.SpurMileage) ||
                input.TotRsInvolved is < 0 or > 999 ||
                input.TotDgCarsInvolved is < 0 or > 99 ||
                input.TotDgReleasedCar is < 0 or > 99 ||
                input.TotDerailedRs is < 0 or > 999)
                throw new ArgumentException("Occurrence overview contains invalid values.");
        }

        private async System.Threading.Tasks.Task ValidateOccurrenceOverviewLookupsAsync(
            OCCURRENCE occurrence, UpdateOccurrenceOverviewRequest input, CancellationToken cancellationToken)
        {
            await ValidateOverviewTypesAsync(occurrence, input.OccTypeId, input.AccIncTypeId, cancellationToken);

            if ((input.SubdOwnerId.HasValue && !await _db.SUBD_OWNER_L.AnyAsync(
                    x => x.SUBD_OWNER_ID == input.SubdOwnerId &&
                        (x.STATUS == 0 || x.SUBD_OWNER_ID == occurrence.SUBD_OWNER_ID), cancellationToken)) ||
                (input.SubdNameId.HasValue && !await _db.SUBD_NAME_L.AnyAsync(
                    x => x.SUBD_NAME_ID == input.SubdNameId && x.SUBD_OWNER_ID == input.SubdOwnerId &&
                        (x.STATUS == 0 || x.SUBD_NAME_ID == occurrence.SUBD_NAME_ID), cancellationToken)))
                throw new ArgumentException("An occurrence lookup selection is invalid.");

            if ((input.ActivityTypeId.HasValue && !await _db.ACTIVITY_TYPE_L.AnyAsync(
                    x => x.ACTIVITY_TYPE_ID == input.ActivityTypeId &&
                        (x.STATUS == 0 || x.ACTIVITY_TYPE_ID == occurrence.ACTIVITY_TYPE_ID), cancellationToken)) ||
                (input.CollisionTypeId.HasValue && !await _db.COLLISION_TYPE_L.AnyAsync(
                    x => x.COLLISION_TYPE_ID == input.CollisionTypeId &&
                        (x.STATUS == 0 || x.COLLISION_TYPE_ID == occurrence.COLLISION_TYPE_ID), cancellationToken)))
                throw new ArgumentException("An occurrence lookup selection is invalid.");

            if ((input.ProvinceId.HasValue && !await _db.PROVINCE_L.AnyAsync(
                    x => x.PROVINCE_ID == input.ProvinceId &&
                        (x.STATUS == 0 || x.PROVINCE_ID == occurrence.PROVINCE_ID), cancellationToken)) ||
                (input.PlaceId.HasValue && !await _db.STATION_L.AnyAsync(
                    x => x.STATION_ID == input.PlaceId && x.PROVINCE_ID == input.ProvinceId &&
                        (x.STATUS == 0 || x.STATION_ID == occurrence.PLACE_ID), cancellationToken)) ||
                (input.CityTownId.HasValue && !await _db.CITY_TOWN_L.AnyAsync(
                    x => x.CITY_TOWN_ID == input.CityTownId && x.PROVINCE_ID == input.ProvinceId &&
                        (x.STATUS == 0 || x.CITY_TOWN_ID == occurrence.CITY_TOWN_ID), cancellationToken)))
                throw new ArgumentException("An occurrence lookup selection is invalid.");
        }

        private async System.Threading.Tasks.Task ValidateOverviewTypesAsync(
            OCCURRENCE occurrence, int occTypeId, int? accIncTypeId, CancellationToken cancellationToken)
        {
            if (!await _db.OCC_TYPE_L.AnyAsync(x => x.OCC_TYPE_ID == occTypeId &&
                    (x.STATUS == 0 || x.OCC_TYPE_ID == occurrence.OCC_TYPE_ID), cancellationToken) ||
                (occTypeId != 2 && !accIncTypeId.HasValue) ||
                (accIncTypeId.HasValue && (occTypeId == 2 ||
                    !(await GetAccIncByOccTypeAsync(occTypeId)).Any(x =>
                        x.AccIncTypeId == accIncTypeId &&
                        (x.Status == 0 || x.AccIncTypeId == occurrence.ACC_INC_TYPE_ID)))))
                throw new ArgumentException("An occurrence lookup selection is invalid.");
        }

        private async System.Threading.Tasks.Task RemoveInapplicableOverviewDetailsAsync(
            OCCURRENCE occurrence, int? accIncTypeId, int? subdNameId, decimal? subdMileage, CancellationToken cancellationToken)
        {
            var occId = occurrence.OCC_ID;
            var subdivisionChanged = occurrence.SUBD_NAME_ID != subdNameId || occurrence.SUBD_MILEAGE != subdMileage;
            var crossing = await _db.CROSSING.FirstOrDefaultAsync(x => x.OCC_ID == occId, cancellationToken);
            var isCrossing = accIncTypeId == 15;
            var isPrivateOrFarm = crossing?.XING_TYPE_ID == (int)CrossingType.Private ||
                crossing?.XING_TYPE_ID == (int)CrossingType.Farm;
            if (!isCrossing || (subdivisionChanged && !isPrivateOrFarm))
            {
                if (crossing != null) _db.CROSSING.Remove(crossing);
                var awd = await _db.AWD.FirstOrDefaultAsync(x => x.OCC_ID == occId, cancellationToken);
                if (awd != null) _db.AWD.Remove(awd);
            }
            if (!isCrossing)
            {
                var vehicle = await _db.CROSSING_VEHICLE.FirstOrDefaultAsync(x => x.OCC_ID == occId, cancellationToken);
                if (vehicle != null) _db.CROSSING_VEHICLE.Remove(vehicle);
            }
            if (accIncTypeId != 23)
            {
                var trespasser = await _db.TRESPASSER.FirstOrDefaultAsync(x => x.OCC_ID == occId, cancellationToken);
                if (trespasser != null) _db.TRESPASSER.Remove(trespasser);
                var people = await _db.TRESPASSER_LIST.Where(x => x.OCC_ID == occId).ToListAsync(cancellationToken);
                _db.TRESPASSER_LIST.RemoveRange(people);
            }
        }

        public async Task<string?> GetOccurrenceSymmaryByNo(string? occNo)
        {
            if (string.IsNullOrWhiteSpace(occNo)) return null;
            return await _db.OCCURRENCE
                .Where(o => o.OCC_NO == occNo)
                .Select(o => o.INITIAL_SUMMARY)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateOccurrenceOccServiceAsync(OccurrenceVm occVM)
        {
            OCCURRENCE? occDB = await _db.OCCURRENCE.FirstOrDefaultAsync(o => o.OCC_ID == occVM.OccId);

            if (occDB == null) return false;

            try
            {
                occDB.OCC_DT = (DateTime)occVM.OccDt;
                occDB.CLOSEOUT_IIC_DT = occVM.CloseoutIicDt;

                occDB.OCC_TIME = occVM.OccTime;

                CLASS_L? occClassEng = await _db.CLASS_L.FirstOrDefaultAsync(c => c.STATUS == 0 && c.DESC_ENG.Contains(occVM.OccClassDisplayEng));
                if (occClassEng != null)
                {
                    occDB.CLASS_ID = occClassEng.CLASS_ID;
                }

                TIMEZONE_L? tzEng = await _db.TIMEZONE_L.FirstOrDefaultAsync(t => t.STATUS == 0 && t.DESC_ENG.Contains(occVM.TimeZoneDisplayEng));
                if (tzEng != null)
                {
                    occDB.TIMEZONE_ID = tzEng.TIMEZONE_ID;
                }

                if (!string.IsNullOrEmpty(occVM.WsUrl))
                {
                    occDB.WS_URL = occVM.WsUrl;
                }

                occDB.LAST_UPDATE_USER = (string.IsNullOrEmpty(occVM.LastUpdateUser)) ? "RODS" : occVM.LastUpdateUser.ToUpper();
                occDB.LAST_UPDATE_DT = (occVM.LastUpdateDt == null) ? DateTime.Now : occVM.LastUpdateDt;

                return await _db.SaveChangesAsync() != 0;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public bool UpdateOCCURRENCE(OCCURRENCE currentOccurrence)
        {
            bool isSaved = false;

            OCCURRENCE oldOccurrence = _db.OCCURRENCE.Find(currentOccurrence.OCC_ID);
            if (oldOccurrence != null)
            {
                _db.Entry(oldOccurrence).CurrentValues.SetValues(currentOccurrence);

                INVESTIGATION_TEAM? invTeam = oldOccurrence.INVESTIGATION_TEAM;
                if (invTeam != null)
                {
                    _db.Entry(invTeam).CurrentValues.SetValues(currentOccurrence.INVESTIGATION_TEAM);
                }

                isSaved = _db.SaveChanges() != 0;
            }

            return isSaved;
        }
        public async Task<List<StationVm>> GetStationLByProvinceAsync(int provId) => _mapper.Map<List<StationVm>>(await _db.STATION_L.Where(c => c.PROVINCE_ID == provId).ToListAsync());

        public async Task<List<CityTownVm>> GetCitiesByProvinceAsync(int provId) => _mapper.Map<List<CityTownVm>>(await _db.CITY_TOWN_L.Where(c => c.PROVINCE_ID == provId).OrderBy(c => c.CITY_TOWN_NAME).ToListAsync());

        public async Task<List<AccIncTypeVm>> GetAccIncByOccTypeAsync(int? occTypeId, string? lang = "en")
        {
            IQueryable<ACC_INC_TYPE_L> query = _db.ACC_INC_TYPE_L;
            List<int> accs;

            switch (occTypeId)
            {
                default:
                    break;
                case 1: //ACCIDENT
                    accs = new List<int>() { 15, 46, 47, 16, 17, 29, 30, 31, 32, 33, 34, 23, 43, 44, 45 };
                    query = query.Where(c => accs.Contains(c.ACC_INC_TYPE_ID));
                    break;
                case 3: //INCIDENT
                    accs = new List<int>() { 20, 39, 22, 38, 40, 37, 41, 49, 50, 51, 52, 53, 54, 55, 56 };
                    query = query.Where(c => accs.Contains(c.ACC_INC_TYPE_ID));
                    break;
                case 4: //PROVINCIAL
                    accs = new List<int>() { 15, 46, 47, 16, 17, 29, 30, 31, 32, 33, 34, 23, 43, 44, 45, 20, 39, 22, 38, 40, 37, 41, 49, 50, 51, 52, 53, 54, 56 };
                    query = query.Where(c => accs.Contains(c.ACC_INC_TYPE_ID));
                    break;
            }

            var ordered = string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(c => c.DESC_FRE) : query.OrderBy(c => c.DESC_ENG);
            return _mapper.Map<List<AccIncTypeVm>>(await ordered.ToListAsync());
        }
        #region FromMasterPageWS
        public async Task<bool> ReleaseToIIC(string occNo)
        {
            OccurrenceVm? occurrence = await GetOccurrenceAsync(occNo);
            if (occurrence == null) return false;
            OCCURRENCE currentOccurrence = occurrence.ToEntity();

            /// What to replace this with?
            ///
            //TSBUser user = (TSBUser)Session["CurrentTSBUser"];

            TSBUser user = new TSBUser();
            currentOccurrence.RELEASE_DT = DateTime.Now;

            UpdateOCCURRENCE(currentOccurrence);

            //Send e-mail to IIC
            await Utilities.Utility.SendEmailAsync(currentOccurrence, user);

            return true;
        }

        public async Task<bool> Closeout(string occNo)
        {
            OccurrenceVm? occurrence = await GetOccurrenceAsync(occNo);
            if (occurrence == null) return false;
            OCCURRENCE currentOccurrence = occurrence.ToEntity();

            currentOccurrence.CLOSEOUT_IIC_DT = DateTime.Now;
            currentOccurrence.CLOSEOUT_HOPOC_DT = DateTime.Now;

            UpdateOCCURRENCE(currentOccurrence);

            //Closeout the Workload in iZone if the occurrence is class 5 or 6.
            // Caution: Class 6 CLASS_ID is 13!
            if (currentOccurrence.CLASS_ID == 5 || currentOccurrence.CLASS_ID == 13)
            {
                bool workloadClosed = await _wmmServiceClient.AutomateClass5WorkloadCloseoutAsync(currentOccurrence.OCC_NO);

                if (!workloadClosed)
                {
                    throw new Exception("IZone Workload Closeout Error: Occurrence # " + currentOccurrence.OCC_NO + " failed to close in iZone.");
                }
            }

            return true;
        }
        #endregion

        #region FromBusinessRuneEngine
        public IQueryable<CAUSE_CODE_L> GetCAUSE_CODE_L(int? parentCauseCode)
        {
            IQueryable<CAUSE_CODE_L> list;

            {
                list = _db.CAUSE_CODE_L;
                if (parentCauseCode.HasValue)
                    list = list.Where(c => c.CAUSE_CODE_PARENT_ID == parentCauseCode);
            }

            return list;
        }

        public CAUSE_CODE_L GetCauseByFRACode(string fraCode)
        {
            CAUSE_CODE_L? causeCode;

            {
                causeCode = _db.CAUSE_CODE_L.Where(c => c.FRA_CODE == fraCode).FirstOrDefault();
            }
            return causeCode;
        }

        public async Task<CAUSE_CODE_L?> GetCauseByCauseCode(int causeCodeId)
        {
            return await _db.CAUSE_CODE_L.Where(c => c.CAUSE_CODE_ID == causeCodeId).FirstOrDefaultAsync();
        }
        #endregion

        public async Task<string> GetOccurrenceStatusAsync(int? occId, OCCURRENCE? occurrence)
        {
            OccurrenceVm? occurrenceVm = null;
            if (occId.HasValue)
                occurrenceVm = await GetOccurrenceAsync((int)occId);
            else if (occurrence != null)
                occurrenceVm = _mapper.Map<OccurrenceVm>(occurrence);

            if ((occurrenceVm?.ReleaseDt == null || occurrenceVm.ReleaseDt > DateTime.Now) &&
                (occurrenceVm?.CloseoutIicDt == null || occurrenceVm.CloseoutIicDt > DateTime.Now))
                return OccurrenceState.IIC.ToString();
            else
                return OccurrenceState.Close.ToString();
        }

        private async Task<string> GetNextAvailableOccurrenceNo(DateTime occDate, string region, string lastUsedWMMOccNo)
        {
            string occNo = string.Empty;
            string occNoFirtDigits = string.Empty;
            string occNoLastDigits = string.Empty;
            bool isOccNoUsed = false;

            occNoFirtDigits = 'R' + occDate.ToString("yy") + region.ToUpper()[0];

            List<OCCURRENCE> occList = _db.OCCURRENCE.Where(o => o.OCC_NO.Contains(occNoFirtDigits)).ToList();

            if (occList.Count > 0)
            {
                occNoLastDigits = occList.Select(o => o.OCC_NO.Substring(4, 4)).Max();

                int nextNumber = Convert.ToInt32(occNoLastDigits);
                nextNumber += 1;

                occNo = occNoFirtDigits + nextNumber.ToString("D4");
            }
            else
            {
                //if the list is empty then it means this could be the first occurrence for this region for the current year.
                occNo = occNoFirtDigits + "0001";
            }

            //Get the list of occs that were deleted from TimeReporting
            List<OccModifHistoryViewModel> occNoList = await GetOccModificationLog();

            //Validate if the occ no was already used (deletion or substition) previously.
            do
            {
                //WMM and TimeReporting check
                isOccNoUsed = IsOccurrenceNoUsed(occNo, occNoList, lastUsedWMMOccNo);

                if (isOccNoUsed)
                {
                    //If the OccNo was already used, increment the occ no by 1
                    int nextNumber = Convert.ToInt32(occNo.Substring(4, 4));
                    nextNumber += 1;
                    occNo = occNoFirtDigits + nextNumber.ToString("D4");
                }
            } while (isOccNoUsed);

            return occNo;
        }

        // <summary>
        // Determines whether the specified occno was already used(deletion or substition)
        // </summary>
        // <param name = "suggestedOccNo" ></ param >
        // < param name="occNoList"></param>
        // <param name = "lastUsedWMMOccNo" ></ param >
        // < returns ></ returns >
        private bool IsOccurrenceNoUsed(string suggestedOccNo, List<OccModifHistoryViewModel> occNoList, string lastUsedWMMOccNo)
        {
            bool isOccNoUsed = false;

            try
            {
                //Check if the OccNo is already used in TimeReportingHelper's timesheets so we don't re-used a deleted OccNo
                if (occNoList != null)
                {
                    isOccNoUsed = occNoList.Any(o => o.OldOccNo == suggestedOccNo);
                }

                //Check if the suggested OccNo is greater than the last one used in WMM
                if (!string.IsNullOrEmpty(lastUsedWMMOccNo))
                {
                    int suggestedOccNoNumbers = Convert.ToInt32(suggestedOccNo.Substring(4, 4));
                    int lastUsedWMMOccnoNumbers = Convert.ToInt32(lastUsedWMMOccNo.Substring(4, 4));

                    isOccNoUsed = isOccNoUsed || suggestedOccNoNumbers <= lastUsedWMMOccnoNumbers;
                }

                //Check if the new occ no is used in the DB. This check is done in case another occ is being created at the same time. 
                isOccNoUsed = isOccNoUsed || _db.OCCURRENCE.Any(o => o.OCC_NO == suggestedOccNo);
            }
            catch (Exception e)
            {
                throw e;
            }

            return isOccNoUsed;
        }

        private async Task<List<OccModifHistoryViewModel>> GetOccModificationLog()
        {
            var logs = await _timeReportingServiceClient.GetOccModificationLogAsync();
            return logs.ToList() ?? new List<OccModifHistoryViewModel>();
        }

    }
}
