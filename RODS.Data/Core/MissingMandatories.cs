using TSB.RODS.Data.OpenAPIs.CASS;
using System.Globalization;
using System.Resources;
using System.Xml.Linq;
using TSB.RODS.Data;
using TSB.RODS.Data.Models;
using TSB.RODS.Data.Repositories;
using TSB.RODS.Data.Utilities;
using ReferenceLookupsRepository = TSB.RODS.Data.Repositories.LookupsRepository;
using ReferenceOccurrenceRepository = TSB.RODS.Data.Repositories.OccurrenceRepository;
using ReferenceSubdivisionRepository = TSB.RODS.Data.Repositories.SubdivisionRepository;
using static TSB.RODS.Data.Enumerations.Enums;

namespace TSB.RODS.Data.Core
{
    public class MissingMandatories
    {

        private RodsDbContext _db;
        private ReferenceOccurrenceRepository _occurrenceRepository;
        private ReferenceSubdivisionRepository _subdivisionRepository;
        private ReferenceLookupsRepository _lookupsRepository;

        public MissingMandatories(RodsDbContext db, ReferenceOccurrenceRepository occurrenceRepository, ReferenceSubdivisionRepository subdivisionRepository, ReferenceLookupsRepository lookupsRepository)
        {
            _db = db;
            _occurrenceRepository = occurrenceRepository;
            _subdivisionRepository = subdivisionRepository;
            _lookupsRepository = lookupsRepository;
        }

        public async Task<bool> IsMissingMandatorys(string occNo)
        {
            OccurrenceVm? occurrence = await _occurrenceRepository.GetOccurrenceAsync(occNo);
            if (occurrence == null) return false;
            OCCURRENCE currentOccurrence = occurrence.ToEntity();


            List<MissingMandatory> missingMandatorys;

            missingMandatorys = await GetMissingMandatorysAsync(currentOccurrence, Thread.CurrentThread.CurrentCulture.ToString());

            if (missingMandatorys.Count > 0)
                return true;
            else
                return false;
        }

        public async Task<List<MissingMandatory>> GetMissingMandatorysAsync(OCCURRENCE currentOCCURRENCE, string culture)
        {
            List<MissingMandatory> missingMandatorys = new List<MissingMandatory>();
            System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
            XDocument xmlDoc = XDocument.Load(asm.GetManifestResourceStream("TSB.RODS.Business.RODSMissingMandatory.xml"));
            string Status = GetOccurrenceStatus(currentOCCURRENCE);
            CultureInfo oCulture = CultureInfo.CreateSpecificCulture(culture);

            ResourceManager rm = new ResourceManager("MissingMandatory", asm);

            var conditions = from c in xmlDoc.Descendants("condition")
                             where Status == OccurrenceState.IIC.ToString() ? c.Attribute("appliesto").Value == OccurrenceState.IIC.ToString() : true
                             select new
                             {
                                 ConditionID = (int)c.Element("conditionid"),
                                 Field = rm.GetString((string)c.Element("field"), oCulture),
                                 ScreenID = (string)c.Element("screenID"),
                                 Screen = rm.GetString((string)c.Element("screen"), oCulture),
                                 Url = (string)c.Element("url"),
                                 Message = rm.GetString((string)c.Element("message"), oCulture),
                                 WebControlID = (string)c.Element("webcontrol"),
                                 ConditionalMandatory = (bool)c.Attribute("conditionalmandatory"),
                                 ValidValue = (string)c.Element("validValue"),
                                 InvalidValue = (string)c.Element("invalidValue"),
                                 MinValue = (decimal?)c.Element("minValue"),
                                 MaxValue = (decimal?)c.Element("maxValue"),
                                 WebControlType = (string)c.Element("webcontroltype"),
                                 WebPage = (string)c.Attribute("webpage"),
                                 Iterate = c.Attribute("iterate") == null ? false : (bool)c.Attribute("iterate")
                             };
            foreach (var condition in conditions)
            {
                var condid = condition.ConditionID.ToString();

                if (currentOCCURRENCE != null)
                {
                    if ((condition.WebPage == "Train" || condition.WebPage == "RollingStock" || condition.WebPage == "DGCargo" || condition.WebPage == "Crashworthiness"
                         || condition.WebPage == "Equipment" || condition.WebPage == "Crew") &&
                        condition.Iterate == true)
                    {
                        foreach (TRAIN train in currentOCCURRENCE.TRAIN)
                        {
                            if (condition.WebPage == "Train")
                            {
                                if (await ConditionAppliesAsync(condid, currentOCCURRENCE, false, train.TRAIN_SEQ))
                                {
                                    MissingMandatory missingMandatory = new MissingMandatory
                                    {
                                        ConditionID = condition.ConditionID,
                                        Field = condition.Field.ToString(),
                                        ScreenID = condition.ScreenID.ToString(),
                                        Screen = condition.Screen.ToString(),
                                        Url = condition.Url.ToString() + "?train=" + train.TRAIN_SEQ,
                                        Message = condition.Message.ToString(),
                                        WebControlID = condition.WebControlID.ToString(),
                                        WebControlType = condition.WebControlType.ToString(),
                                        Train = train.TRAIN_NO_NAME,
                                        RS = "",
                                        Crew = string.Empty,
                                        ValidValue = condition.ValidValue ?? "",
                                        InvalidValue = condition.InvalidValue ?? "",
                                        MinValue = condition.MinValue
                                    };

                                    missingMandatorys.Add(missingMandatory);
                                }
                            }
                            else if (condition.WebPage == "RollingStock" || condition.WebPage == "DGCargo" || condition.WebPage == "Crashworthiness"
                                || condition.WebPage == "Equipment")
                            {
                                foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                                {
                                    if (await ConditionAppliesAsync(condid, currentOCCURRENCE, false, train.TRAIN_SEQ, rs.RS_INITIAL_SEQ))
                                    {
                                        MissingMandatory missingMandatory = new MissingMandatory
                                        {
                                            ConditionID = condition.ConditionID,
                                            Field = condition.Field.ToString(),
                                            ScreenID = condition.ScreenID.ToString(),
                                            Screen = condition.Screen.ToString(),
                                            Url = condition.Url.ToString() + "?train=" + train.TRAIN_SEQ + "&rs=" + rs.RS_INITIAL_SEQ,
                                            Message = condition.Message.ToString(),
                                            WebControlID = condition.WebControlID.ToString(),
                                            WebControlType = condition.WebControlType.ToString(),
                                            Train = train.TRAIN_NO_NAME,
                                            RS = rs.RS_INITIAL_NO,
                                            Crew = string.Empty,
                                            ValidValue = condition.ValidValue ?? "",
                                            InvalidValue = condition.InvalidValue ?? "",
                                            MinValue = condition.MinValue
                                        };

                                        missingMandatorys.Add(missingMandatory);
                                    }
                                }
                            }
                            else if (condition.WebPage == "Crew")
                            {
                                foreach (TRAIN_CREW crew in train.TRAIN_CREW)
                                {
                                    if (await ConditionAppliesAsync(condid, currentOCCURRENCE, false, train.TRAIN_SEQ, null, crew.CREW_SEQ))
                                    {
                                        MissingMandatory missingMandatory = new MissingMandatory
                                        {
                                            ConditionID = condition.ConditionID,
                                            Field = condition.Field.ToString(),
                                            ScreenID = condition.ScreenID.ToString(),
                                            Screen = condition.Screen.ToString(),
                                            Url = condition.Url.ToString() + "?train=" + train.TRAIN_SEQ + "&crew=" + crew.CREW_SEQ,
                                            Message = condition.Message.ToString(),
                                            WebControlID = condition.WebControlID.ToString(),
                                            WebControlType = condition.WebControlType.ToString(),
                                            Train = train.TRAIN_NO_NAME,
                                            RS = "",
                                            Crew = crew.CREW_NAME ?? "",
                                            ValidValue = condition.ValidValue ?? "",
                                            InvalidValue = condition.InvalidValue ?? "",
                                            MinValue = condition.MinValue
                                        };

                                        missingMandatorys.Add(missingMandatory);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (await ConditionAppliesAsync(condid, currentOCCURRENCE, false))
                        {
                            MissingMandatory missingMandatory = new MissingMandatory
                            {
                                ConditionID = condition.ConditionID,
                                Field = condition.Field.ToString(),
                                ScreenID = condition.ScreenID.ToString(),
                                Screen = condition.Screen.ToString(),
                                Url = condition.Url.ToString(),
                                Message = condition.Message.ToString(),
                                WebControlID = condition.WebControlID.ToString(),
                                WebControlType = condition.WebControlType.ToString(),
                                Train = "",
                                RS = "",
                                Crew = string.Empty,
                                ValidValue = condition.ValidValue ?? "",
                                InvalidValue = condition.InvalidValue ?? "",
                                MinValue = condition.MinValue,
                                MaxValue = condition.MaxValue
                            };

                            //TFS 2986: Subd Mileage has min value and max value
                            if (missingMandatory.ConditionID == 10)
                            {
                                if (currentOCCURRENCE.SUBD_OWNER_ID != null)
                                {
                                    var subdivision = (await _subdivisionRepository
                                        .GetSubdNameByOwnerAsync((int)currentOCCURRENCE.SUBD_OWNER_ID, LookupStatusFilter.All))
                                        .FirstOrDefault(sub => sub.SubdNameId == currentOCCURRENCE.SUBD_NAME_ID);

                                    if (subdivision != null)
                                    {
                                        missingMandatory.MinValue = subdivision.SubdStartMile;
                                        missingMandatory.MaxValue = subdivision.SubdEndMile;
                                    }
                                }

                            }

                            missingMandatorys.Add(missingMandatory);
                        }
                    }
                }
            }
            return missingMandatorys;
        }

        public async Task<List<MissingMandatory>> GetPageMandatorys(string occNo,
                                                        string webPage,
                                                        string culture,
                                                        ChangedValues changedValues,
                                                        int? TRAINeq = null,
                                                        int? rsSeq = null,
                                                        int? crewSeq = null)
        {
            OccurrenceVm? occurrence = await _occurrenceRepository.GetOccurrenceAsync(occNo);
            if (occurrence == null) return null;
            OCCURRENCE currentOccurrence = occurrence.ToEntity();


            List<MissingMandatory> missingMandatorys;

            if (currentOccurrence != null && occNo != null && occNo != "")
            {
                if (!(changedValues.ACC_INC_TYPE_ID == null))
                    currentOccurrence.ACC_INC_TYPE_ID = Utility.GetIntegerValue(changedValues.ACC_INC_TYPE_ID) == 0 ? null : Utility.GetIntegerValue(changedValues.ACC_INC_TYPE_ID);

                if (!(changedValues.OCC_TYPE_ID == null))
                    currentOccurrence.OCC_TYPE_ID = Utility.GetIntegerValue(changedValues.OCC_TYPE_ID);

                if (!(changedValues.AFTER_DERAIL_IND == null))
                    currentOccurrence.AFTER_DERAIL_IND = Utility.GetIntegerValue(changedValues.AFTER_DERAIL_IND);

                if (!(changedValues.DG_CARS_INVOLVED_IND == null))
                    currentOccurrence.DG_CARS_INVOLVED_IND = Utility.GetIntegerValue(changedValues.DG_CARS_INVOLVED_IND);

                if (!(changedValues.FIRE_IND == null))
                {
                    if (changedValues.FIRE_IND == "2") //this is a hack, when value set to 2, it is null
                        currentOccurrence.FIRE_IND = null;
                    else
                        currentOccurrence.FIRE_IND = Utility.GetIntegerValue(changedValues.FIRE_IND);
                }

                if (!(changedValues.EXPLOSION_IND == null))
                {
                    if (changedValues.EXPLOSION_IND == "2") //this is a hack, when value set to 2, it is null
                        currentOccurrence.EXPLOSION_IND = null;
                    else
                        currentOccurrence.EXPLOSION_IND = Utility.GetIntegerValue(changedValues.EXPLOSION_IND);
                }

                if (!(changedValues.INJURIES_IND == null))
                {
                    if (changedValues.INJURIES_IND == "2") //this is a hack, when value set to 2, it is null
                        currentOccurrence.INJURIES_IND = null;
                    else
                        currentOccurrence.INJURIES_IND = Utility.GetIntegerValue(changedValues.INJURIES_IND);
                }

                if (!(changedValues.DG_RELEASED_CAR_IND == null))
                {
                    if (changedValues.DG_RELEASED_CAR_IND == "2") //this is a hack, when value set to 2, it is null
                        currentOccurrence.DG_RELEASED_CAR_IND = null;
                    else
                        currentOccurrence.DG_RELEASED_CAR_IND = Utility.GetIntegerValue(changedValues.DG_RELEASED_CAR_IND);
                }

                if (!(changedValues.DERAILED_RS_IND == null))
                    currentOccurrence.DERAILED_RS_IND = Utility.GetIntegerValue(changedValues.DERAILED_RS_IND);

                if (!(changedValues.TOT_DG_CARS_INVOLVED == null))
                    currentOccurrence.TOT_DG_CARS_INVOLVED = Utility.GetIntegerValue(changedValues.TOT_DG_CARS_INVOLVED);

                if (!(changedValues.TOT_DG_RELEASED_CAR == null))
                    currentOccurrence.TOT_DG_RELEASED_CAR = Utility.GetIntegerValue(changedValues.TOT_DG_RELEASED_CAR);

                if (!(changedValues.TOT_DERAILED_RS == null))
                    currentOccurrence.TOT_DERAILED_RS = Utility.GetIntegerValue(changedValues.TOT_DERAILED_RS);

                if (!(changedValues.TOT_RS_INVOLVED == null))
                    currentOccurrence.TOT_RS_INVOLVED = Utility.GetIntegerValue(changedValues.TOT_RS_INVOLVED);

                if (!(changedValues.PRIME_RWY_CAUSE_CODE_ID == null))
                    currentOccurrence.PRIME_RWY_CAUSE_CODE_ID = Utility.GetIntegerValue(changedValues.PRIME_RWY_CAUSE_CODE_ID);

                if (!(changedValues.TRAIN_VISIBILITY_OBSTRUCT_IND == null))
                {
                    if (currentOccurrence.ENVIRO_CONDITION != null)
                        currentOccurrence.ENVIRO_CONDITION.TRAIN_VISIBILITY_OBSTRUCT_IND = Utility.GetIntegerValue(changedValues.TRAIN_VISIBILITY_OBSTRUCT_IND);
                }

                if (!(changedValues.TRACK_TYPE_ID == null))
                {
                    if (currentOccurrence.TRACK != null)
                        currentOccurrence.TRACK.TRACK_TYPE_ID = Utility.GetIntegerValue(changedValues.TRACK_TYPE_ID) == 0 ? null : Utility.GetIntegerValue(changedValues.TRACK_TYPE_ID);
                }


                if (!(changedValues.TRAIN_TYPE_ID == null) && TRAINeq != null)
                    currentOccurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).First().TRAIN_TYPE_ID = Utility.GetIntegerValue(changedValues.TRAIN_TYPE_ID) == 0 ? null : Utility.GetIntegerValue(changedValues.TRAIN_TYPE_ID);

                if (!(changedValues.RS_TYPE_ID == null))
                {
                    if (currentOccurrence.TRAIN != null && TRAINeq != null)
                    {
                        var train = currentOccurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).First();

                        if (train.ROLLING_STOCK != null && rsSeq != null)
                        {
                            train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == TRAINeq && rs.RS_INITIAL_SEQ == rsSeq).First().RS_TYPE_ID = Utility.GetIntegerValue(changedValues.RS_TYPE_ID) == 0 ? null : Utility.GetIntegerValue(changedValues.RS_TYPE_ID);
                        }
                    }
                }

                if (!(changedValues.EVACUATION_IND == null))
                {
                    if (changedValues.EVACUATION_IND == "2") //this is a hack, when value set to 2, it is null
                        currentOccurrence.EVACUATION_IND = null;
                    else
                        currentOccurrence.EVACUATION_IND = Utility.GetIntegerValue(changedValues.EVACUATION_IND);
                }

                if (!(changedValues.FUEL_LOST_IND == null))
                {
                    if (changedValues.FUEL_LOST_IND == "2") //this is a hack, when value set to 2, it is null
                        currentOccurrence.FUEL_LOST_IND = null;
                    else
                        currentOccurrence.FUEL_LOST_IND = Utility.GetIntegerValue(changedValues.FUEL_LOST_IND);

                    if (currentOccurrence.TRAIN != null && TRAINeq != null)
                    {
                        var train = currentOccurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (train != null && train.ROLLING_STOCK != null && rsSeq != null)
                        {
                            train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == TRAINeq && rs.RS_INITIAL_SEQ == rsSeq).First().FUEL_LOST_IND = Utility.GetIntegerValue(changedValues.FUEL_LOST_IND);
                        }
                    }
                }

                if (!(changedValues.VEHICLE_DG_IND == null))
                {
                    if (currentOccurrence.CROSSING_VEHICLE != null)
                        currentOccurrence.CROSSING_VEHICLE.VEHICLE_CARRYING_DG_IND = Utility.GetIntegerValue(changedValues.VEHICLE_DG_IND);
                }

                if (!(changedValues.DRIVER_VISIBILITY_OBST_INDICATOR == null))
                {
                    if (currentOccurrence.CROSSING_VEHICLE != null)
                        currentOccurrence.CROSSING_VEHICLE.DRIVER_VISIBILITY_OBSTRUCT_IND = Utility.GetIntegerValue(changedValues.DRIVER_VISIBILITY_OBST_INDICATOR);
                }

                if (!(changedValues.ABANDONED_VEHICLE_IND == null))
                {
                    if (currentOccurrence.CROSSING_VEHICLE != null)
                        currentOccurrence.CROSSING_VEHICLE.VEHICLE_ABANDONED_IND = Utility.GetIntegerValue(changedValues.ABANDONED_VEHICLE_IND);
                }

                if (!(changedValues.RUNAWAY_ROLLING_STOCK_IND == null))
                {
                    if (changedValues.RUNAWAY_ROLLING_STOCK_IND == 2)
                        currentOccurrence.RUNAWAY_ROLLING_STOCK_IND = null;
                    else
                        currentOccurrence.RUNAWAY_ROLLING_STOCK_IND = changedValues.RUNAWAY_ROLLING_STOCK_IND;
                }

                // ---
                if (!(changedValues.WL_DERAIL_IND == null))
                {
                    if (changedValues.WL_DERAIL_IND == 2)
                        currentOccurrence.WL_DERAIL_IND = null;
                    else
                        currentOccurrence.WL_DERAIL_IND = changedValues.WL_DERAIL_IND;
                }

                if (!(changedValues.WL_SECUREMENT_IND == null))
                {
                    if (changedValues.WL_SECUREMENT_IND == 2)
                        currentOccurrence.WL_SECUREMENT_IND = null;
                    else
                        currentOccurrence.WL_SECUREMENT_IND = changedValues.WL_SECUREMENT_IND;
                }

                if (!(changedValues.WL_SWITCHING_WITHOUT_AIR_IND == null))
                {
                    if (changedValues.WL_SWITCHING_WITHOUT_AIR_IND == 2)
                        currentOccurrence.WL_SWITCHING_WITHOUT_AIR_IND = null;
                    else
                        currentOccurrence.WL_SWITCHING_WITHOUT_AIR_IND = changedValues.WL_SWITCHING_WITHOUT_AIR_IND;
                }

                if (!(changedValues.WL_LOSS_OF_CONTROL_IND == null))
                {
                    if (changedValues.WL_LOSS_OF_CONTROL_IND == 2)
                        currentOccurrence.WL_LOSS_OF_CONTROL_IND = null;
                    else
                        currentOccurrence.WL_LOSS_OF_CONTROL_IND = changedValues.WL_LOSS_OF_CONTROL_IND;
                }

                missingMandatorys = await GetPageMandatorysAsync(currentOccurrence, webPage, culture,
                    TRAINeq, rsSeq, crewSeq);

                return missingMandatorys;
            }

            return null;
        }

        public async Task<List<MissingMandatory>> GetPageMandatorysAsync(OCCURRENCE currentOCCURRENCE,
                                                        string WebPageName,
                                                        string culture,
                                                        int? TRAINeq = null,
                                                        int? rsSeq = null,
                                                        int? crewSeq = null)
        {
            List<MissingMandatory> missingMandatorys = new List<MissingMandatory>();
            System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
            XDocument xmlDoc = XDocument.Load(asm.GetManifestResourceStream("TSB.RODS.Business.RODSMissingMandatory.xml"));
            string Status = GetOccurrenceStatus(currentOCCURRENCE);
            CultureInfo oCulture = CultureInfo.CreateSpecificCulture(culture);

            ResourceManager rm = new ResourceManager("MissingMandatory", asm);

            var conditions = from c in xmlDoc.Descendants("condition")
                             where c.Attribute("webpage").Value == WebPageName &&
                                 (Status == OccurrenceState.IIC.ToString() ? c.Attribute("appliesto").Value == OccurrenceState.IIC.ToString() : true)
                             select new
                             {
                                 ConditionID = (int)c.Element("conditionid"),
                                 Field = rm.GetString((string)c.Element("field"), oCulture),
                                 ScreenID = (string)c.Element("screenID"),
                                 Screen = rm.GetString((string)c.Element("screen"), oCulture),
                                 Url = (string)c.Element("url"),
                                 Message = rm.GetString((string)c.Element("message"), oCulture),
                                 WebControlID = (string)c.Element("webcontrol"),
                                 ConditionalMandatory = (bool)c.Attribute("conditionalmandatory"),
                                 ValidValue = (string)c.Element("validValue"),
                                 InvalidValue = (string)c.Element("invalidValue"),
                                 MinValue = (decimal?)c.Element("minValue"),
                                 MaxValue = (decimal?)c.Element("maxValue"),
                                 WebControlType = (string)c.Element("webcontroltype")
                             };

            foreach (var condition in conditions)
            {
                var condid = condition.ConditionID.ToString();
                bool conditionalMandatory = condition.ConditionalMandatory;

                if (currentOCCURRENCE != null)
                {
                    // When getting Missing Mandatorys for the Page we automatically get a condition if it is not a conditional mandatory
                    if (conditionalMandatory == false || await ConditionAppliesAsync(condid, currentOCCURRENCE, true, TRAINeq, rsSeq, crewSeq))
                    {
                        MissingMandatory missingMandatory = new MissingMandatory
                        {
                            ConditionID = condition.ConditionID,
                            Field = condition.Field.ToString(),
                            ScreenID = condition.ScreenID.ToString(),
                            Screen = condition.Screen.ToString(),
                            Url = condition.Url.ToString(),
                            Message = condition.Message.ToString(),
                            WebControlID = condition.WebControlID.ToString(),
                            WebControlType = condition.WebControlType.ToString(),
                            Train = "",
                            RS = "",
                            Crew = string.Empty,
                            ValidValue = condition.ValidValue ?? "",
                            InvalidValue = condition.InvalidValue ?? "",
                            MinValue = condition.MinValue
                        };

                        //ConditionID 218 (TotalRSInvolved valid values) conflicts with ConditionID 39 (also TotalRSInvolved valid values). So if 218 is applicable, remove 39
                        if (missingMandatory.ConditionID == 218)
                            missingMandatorys.Remove(missingMandatorys.Where(x => x.ConditionID == 39).FirstOrDefault());

                        if (missingMandatory.ConditionID == 221)
                            missingMandatorys.Remove(missingMandatorys.Where(x => x.ConditionID == 24).FirstOrDefault());

                        //TFS 2992: ConditionID 117 (Invalid data according to Train Type/RS Type.) Conflicts with ConditionID 6 (Accident/Incident Type cannot be blank). So if 117 is applicable, remove 6
                        if (missingMandatory.ConditionID == 117)
                            missingMandatorys.Remove(missingMandatorys.Where(x => x.ConditionID == 6).FirstOrDefault());

                        //TFS 2986: Subd Mileage has min value and max value
                        if (missingMandatory.ConditionID == 10)
                        {
                            if (currentOCCURRENCE.SUBD_OWNER_ID != null)
                            {
                                ReferenceSubdivisionRepository subdivisionRepository = new ReferenceSubdivisionRepository(_db, _lookupsRepository);

                                var subdivision = (await subdivisionRepository.GetSubdNameByOwnerAsync((int)currentOCCURRENCE.SUBD_OWNER_ID, LookupStatusFilter.All, "en"))
                                        .FirstOrDefault(sub => sub.SubdNameId == currentOCCURRENCE.SUBD_NAME_ID);

                                if (subdivision != null)
                                {
                                    missingMandatory.MinValue = subdivision.SubdStartMile;
                                    missingMandatory.MaxValue = subdivision.SubdEndMile;
                                }
                            }
                        }

                        missingMandatorys.Add(missingMandatory);
                    }
                }
            }
            return missingMandatorys;
        }

        private string GetOccurrenceStatus(OCCURRENCE occurrence)
        {
            if ((occurrence.RELEASE_DT == null || occurrence.RELEASE_DT > DateTime.Now) &&
                (occurrence.CLOSEOUT_IIC_DT == null || occurrence.CLOSEOUT_IIC_DT > DateTime.Now))
                return OccurrenceState.IIC.ToString();
            else
                return OccurrenceState.Close.ToString();
        }

        private async Task<bool> ConditionAppliesAsync(string ConditionID, OCCURRENCE occurrence, bool returnAll, int? TRAINeq = null, int? rsSeq = null, int? crewSeq = null)
        {
            List<int> _searchedCauseCodes = new List<int>();

            switch (ConditionID)
            {
                case "1": //Date
                    if (occurrence.OCC_DT == null || returnAll)
                        return true;
                    break;
                case "2": //Time
                    if (occurrence.OCC_TIME == null || returnAll)
                        return true;
                    break;
                case "3": //Time Zone
                    if (occurrence.TIMEZONE_ID == null || occurrence.TIMEZONE_ID == 0 || returnAll)
                        return true;
                    break;
                case "4": //Class
                    if (occurrence.CLASS_ID == 0 || returnAll)
                        return true;
                    break;
                case "5": //# TRAIN Involved
                    if ((occurrence.NO_TRAIN_INVOLVED == null ||
                        occurrence.NO_TRAIN_INVOLVED == 0 &&
                        occurrence.ACC_INC_TYPE_ID != 37 &&  //MAIN-TRACK SWITCH IN ABNORMAL POSITION TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 39 &&  //SIGNAL LESS RESTRICTIVE THAN REQUIRED TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 40) && //UNPROTECTED OVERLAP OF AUTHORITIES TFS# 2188: Allow 0, no blank
                        occurrence.OCC_TYPE_ID != 2)
                        return true;
                    break;
                case "6": //Accident/Incident Type
                    if ((occurrence.ACC_INC_TYPE_ID == null || occurrence.ACC_INC_TYPE_ID == 0 || returnAll) &&
                        occurrence.OCC_TYPE_ID != 2)
                        return true;
                    break;
                case "7": //Activity Type
                    if ((occurrence.ACTIVITY_TYPE_ID == null || occurrence.ACTIVITY_TYPE_ID == 0 || returnAll) &&
                        occurrence.OCC_TYPE_ID != 2)
                        return true;
                    break;

                /**
                 * The next couple of rules are ingored for Class 6 investigations --> occurrence.CLASS_ID != 13
                 * */
                case "8": //Sudbivision Owner
                    if ((occurrence.SUBD_OWNER_ID == null || occurrence.SUBD_OWNER_ID == 0 || returnAll) && occurrence.CLASS_ID != 13)
                        return true;
                    break;
                case "9": //Subdivision Name
                    if ((occurrence.SUBD_NAME_ID == null || occurrence.SUBD_NAME_ID == 0 || returnAll) && occurrence.CLASS_ID != 13)
                        return true;
                    break;
                case "10": //Subdivision Mileage
                           //return false;
                    if (occurrence.CLASS_ID != 13)
                    {
                        if (occurrence.SUBD_OWNER_ID == null || occurrence.SUBD_NAME_ID == null)
                            return true;

                        var subdivision = (await _subdivisionRepository.GetSubdNameByOwnerAsync((int)occurrence.SUBD_OWNER_ID, LookupStatusFilter.All)).FirstOrDefault(sub => sub.SubdNameId == occurrence.SUBD_NAME_ID);

                        if (subdivision == null)
                            return true;
                        else
                        {
                            if (occurrence.SUBD_MILEAGE == null || occurrence.SUBD_MILEAGE < subdivision.SubdStartMile || occurrence.SUBD_MILEAGE > subdivision.SubdEndMile || returnAll)
                                return true;
                        }
                    }
                    break;
                case "13": //Province
                    if ((occurrence.PROVINCE_ID == null || occurrence.PROVINCE_ID == 0 || returnAll) && occurrence.CLASS_ID != 13)
                        return true;
                    break;
                case "14": //Station (Railway)
                    if (occurrence.CLASS_ID != 13)
                    {
                        if ((occurrence.PLACE_ID == null || occurrence.PLACE_ID == 0 || returnAll) && occurrence.OCC_TYPE_ID != 2)
                            return true;
                    }
                    break;
                case "15": //Nearest Town/City
                    if ((occurrence.CITY_TOWN_ID == null || occurrence.CITY_TOWN_ID == 0 || returnAll) && occurrence.CLASS_ID != 13)
                        return true;
                    break;
                case "16": //Fire Indicator
                    if (occurrence.FIRE_IND == null || returnAll)
                        return true;
                    break;
                case "17": //Explosion Indicator
                    if (occurrence.EXPLOSION_IND == null || returnAll)
                        return true;
                    break;
                case "18": //Area Evacuated Indicator
                    if (occurrence.EVACUATION_IND == null || returnAll)
                        return true;
                    break;
                case "19": //Propellant or Fuel Lost Indicator
                    if (occurrence.FUEL_LOST_IND == null || returnAll)
                        return true;
                    break;
                case "21": //DG Cars Involved Indicator
                    if (occurrence.DG_CARS_INVOLVED_IND == null || returnAll)
                        return true;
                    break;
                case "23": //Derailed RS Indicator
                    if (occurrence.DERAILED_RS_IND == null || returnAll)
                        return true;
                    break;
                case "24": //Injuries Indicator
                    if (occurrence.INJURIES_IND == null || returnAll)
                        return true;
                    break;
                case "25": //Train Collision Type
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 29 ||
                        occurrence.ACC_INC_TYPE_ID == 31 ||
                        occurrence.ACC_INC_TYPE_ID == 33 ||
                        occurrence.ACC_INC_TYPE_ID == 49) &&
                        (occurrence.COLLISION_TYPE_ID == null || returnAll))
                        return true;
                    break;
                case "26": //Risk of Collision cannot be null
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 39 ||
                        occurrence.ACC_INC_TYPE_ID == 22 ||
                        occurrence.ACC_INC_TYPE_ID == 38 ||
                        occurrence.ACC_INC_TYPE_ID == 40 ||
                        occurrence.ACC_INC_TYPE_ID == 37) &&
                        (occurrence.COLLISION_RISK_IND == null || returnAll))
                        return true;
                    break;
                case "27": //# of TRAIN Involved
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20 &&
                        occurrence.NO_TRAIN_INVOLVED != 1)
                        return true;
                    break;
                case "28": //Collision After Derailment
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 30 ||
                        occurrence.ACC_INC_TYPE_ID == 32 ||
                        occurrence.ACC_INC_TYPE_ID == 34 ||
                        occurrence.ACC_INC_TYPE_ID == 49 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        (occurrence.AFTER_DERAIL_IND == null || returnAll))
                        return true;
                    break;
                case "29": //Derailed R/S
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 30 ||
                        occurrence.ACC_INC_TYPE_ID == 32 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        (occurrence.DERAILED_RS_IND == null || occurrence.DERAILED_RS_IND == 0 || returnAll))
                        return true;
                    break;
                case "30": //Derailed R/S Total
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 30 ||
                        occurrence.ACC_INC_TYPE_ID == 32 ||
                        occurrence.ACC_INC_TYPE_ID == 34 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        (occurrence.TOT_DERAILED_RS == 0 ||
                        occurrence.TOT_DERAILED_RS == null))
                        return true;
                    break;
                case "31": //Train - Train Type
                    //If the Occurrence Type is not voluntary and Acc/Inc Type involves Track Unit, at least 1 train must be Track Unit or Work
                    if (occurrence.OCC_TYPE_ID != 2 && //2: VOLUNTARY
                        (occurrence.ACC_INC_TYPE_ID == 33 || //33:COLLISION INVOLVING TRACK UNIT
                        occurrence.ACC_INC_TYPE_ID == 34 || //34: DERAILMENT INVOLVING TRACK UNIT
                        occurrence.ACC_INC_TYPE_ID == 53)) //53: DERAILMENT INVOLVING TRACK UNIT (NO DAMAGE)
                    {
                        //Loop through all TRAIN to make sure at least 1 train has a train type of 23, 24 or 12
                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            if (train.TRAIN_TYPE_ID == 23 || //23: TRACK UNIT/HI-RAIL
                                train.TRAIN_TYPE_ID == 24 || //24: TRACK UNIT/OTHER
                                train.TRAIN_TYPE_ID == 12) //12: WORK --- TFS #3000: Re-instate "WORK" in the condition
                                return false;
                        }
                        return true;
                    }
                    break;
                case "32": //Fire Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && (occurrence.ACC_INC_TYPE_ID == 16 || occurrence.ACC_INC_TYPE_ID == 56) && (occurrence.FIRE_IND != 1 || returnAll))
                        return true;
                    break;
                case "219": //Fire Indicator - Incident occ type with the new no damage incident types
                    if ((occurrence.OCC_TYPE_ID == 3 || occurrence.OCC_TYPE_ID == 4) &&
                        (occurrence.ACC_INC_TYPE_ID == 49 ||
                        occurrence.ACC_INC_TYPE_ID == 50 ||
                        occurrence.ACC_INC_TYPE_ID == 51 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        occurrence.FIRE_IND == 1)
                        return true;
                    break;
                case "33": //Explosion Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 17 && (occurrence.EXPLOSION_IND != 1 || returnAll))
                        return true;
                    break;
                case "220": //Explosion Indicator - Incident occ type with the new no damage incident types
                    if ((occurrence.OCC_TYPE_ID == 3 || occurrence.OCC_TYPE_ID == 4) &&
                        (occurrence.ACC_INC_TYPE_ID == 49 ||
                        occurrence.ACC_INC_TYPE_ID == 50 ||
                        occurrence.ACC_INC_TYPE_ID == 51 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        occurrence.EXPLOSION_IND == 1)
                        return true;
                    break;
                case "36": //Injuries Indicator
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.OCC_TYPE_ID == 1 ||
                        occurrence.OCC_TYPE_ID == 3) &&
                        (occurrence.ACC_INC_TYPE_ID == 46 ||
                        occurrence.ACC_INC_TYPE_ID == 47 ||
                        occurrence.ACC_INC_TYPE_ID == 23 ||
                        occurrence.ACC_INC_TYPE_ID == 41) &&
                        (occurrence.INJURIES_IND != 1 || returnAll))
                        return true;
                    break;
                case "221": //Injuries Indicator - Incident occ type with the new no damage incident types
                    if ((occurrence.OCC_TYPE_ID == 3 || occurrence.OCC_TYPE_ID == 4) &&
                        (occurrence.ACC_INC_TYPE_ID == 49 ||
                        occurrence.ACC_INC_TYPE_ID == 50 ||
                        occurrence.ACC_INC_TYPE_ID == 51 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        occurrence.INJURIES_IND == 1)
                        return true;
                    break;
                case "37": //Total Injuries
                    int totalInjuries = 0;

                    if (!(occurrence.OFF_TRAIN_INJURIES == null))
                    {
                        // Off Train Fatal
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_EMPLOYEE == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_EMPLOYEE;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_MOTOR_PASS == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_MOTOR_PASS;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_MOTORIST == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_MOTORIST;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_OTHER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_OTHER;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_PASSENGER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_PASSENGER;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_PEDESTRIAN == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_PEDESTRIAN;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_TRESPASSER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_FATAL_TRESPASSER;

                        // Off Train Serious
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_EMPLOYEE == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_EMPLOYEE;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTOR_PASS == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTOR_PASS;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTORIST == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTORIST;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_OTHER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_OTHER;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_PASSENGER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_PASSENGER;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_PEDESTRIAN == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_PEDESTRIAN;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_TRESPASSER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_SERIOUS_TRESPASSER;

                        // Off Train Minor
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_EMPLOYEE == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_EMPLOYEE;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_MOTOR_PASS == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_MOTOR_PASS;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_MOTORIST == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_MOTORIST;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_OTHER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_OTHER;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_PASSENGER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_PASSENGER;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_PEDESTRIAN == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_PEDESTRIAN;
                        totalInjuries += occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_TRESPASSER == null ? 0 : (int)occurrence.OFF_TRAIN_INJURIES.OFF_MINOR_TRESPASSER;
                    }

                    foreach (TRAIN train in occurrence.TRAIN)
                    {
                        if (!(train.ON_TRAIN_INJURIES == null))
                        {
                            // On Train Fatal
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_FATAL_EMPLOYEE == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_FATAL_EMPLOYEE;
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_FATAL_OTHER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_FATAL_OTHER;
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_FATAL_PASSENGER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_FATAL_PASSENGER;

                            // On Train Serious
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_SERIOUS_EMPLOYEE == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_SERIOUS_EMPLOYEE;
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_SERIOUS_OTHER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_SERIOUS_OTHER;
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_SERIOUS_PASSENGER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_SERIOUS_PASSENGER;

                            // On Train Minor
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_MINOR_EMPLOYEE == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_MINOR_EMPLOYEE;
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_MINOR_OTHER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_MINOR_OTHER;
                            totalInjuries += train.ON_TRAIN_INJURIES.ON_MINOR_PASSENGER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_MINOR_PASSENGER;
                        }
                    }

                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.OCC_TYPE_ID == 1 ||
                        occurrence.OCC_TYPE_ID == 3) &&
                        (occurrence.ACC_INC_TYPE_ID == 46 ||
                        occurrence.ACC_INC_TYPE_ID == 47 ||
                        occurrence.ACC_INC_TYPE_ID == 23 ||
                        occurrence.ACC_INC_TYPE_ID == 41) &&
                        totalInjuries == 0)
                        return true;
                    break;
                case "38": //Total RS Involved
                    if ((occurrence.TOT_RS_INVOLVED == null ||
                        occurrence.TOT_RS_INVOLVED == 0 &&
                        occurrence.ACC_INC_TYPE_ID != 37 &&  //MAIN-TRACK SWITCH IN ABNORMAL POSITION TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 39 &&  //SIGNAL LESS RESTRICTIVE THAN REQUIRED TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 40 && //UNPROTECTED OVERLAP OF AUTHORITIES TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 46) && //EMPLOYEE TFS# 2188: Allow 0, no blank
                        occurrence.OCC_TYPE_ID != 2)
                        return true;
                    break;
                case "39": //Total R/S Involved - If Acc./Inc. Type is DG Leaker the R/S Total must be 1
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20 &&
                        occurrence.TOT_RS_INVOLVED != 1)
                        return true;
                    break;
                case "40": //DG Cars Involved Indicator
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20 &&
                        (occurrence.DG_CARS_INVOLVED_IND != 1 || returnAll))
                        return true;
                    break;
                case "41": //Total DG Cars Involved
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20 &&
                        occurrence.TOT_DG_CARS_INVOLVED != 1)
                        return true;
                    break;
                case "42": //DG Released Car
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20 &&
                        occurrence.DG_RELEASED_CAR_IND != 0)
                        return true;
                    break;
                case "222": //DG Released Car - Incident occ type with the new no damage incident types
                    if ((occurrence.OCC_TYPE_ID == 3 || occurrence.OCC_TYPE_ID == 4) &&
                        (occurrence.ACC_INC_TYPE_ID == 49 ||
                        occurrence.ACC_INC_TYPE_ID == 50 ||
                        occurrence.ACC_INC_TYPE_ID == 51 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54) &&
                        occurrence.DG_RELEASED_CAR_IND == 1)
                        return true;
                    break;
                case "43": //DG Cars Involved Indicator
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 37 ||
                        occurrence.ACC_INC_TYPE_ID == 38 ||
                        occurrence.ACC_INC_TYPE_ID == 39 ||
                        occurrence.ACC_INC_TYPE_ID == 40) &&
                        (occurrence.DG_CARS_INVOLVED_IND != 0 || returnAll))
                        return true;
                    break;
                case "44": //Primary Cause Code
                    if (occurrence.CLASS.DESC_ENG != "6")
                    {
                        if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.OCC_TYPE_ID != 4 &&
                        (occurrence.PRIME_RWY_CAUSE_CODE_ID == null || returnAll))
                            return true;
                    }
                    break;
                //case "47": //Collision After Derailment Indicator
                //    if (occurrence.OCC_TYPE_ID != 2 && 
                //        (occurrence.ACC_INC_TYPE_ID == 29 ||
                //        occurrence.ACC_INC_TYPE_ID == 31 ||
                //        occurrence.ACC_INC_TYPE_ID == 33) &&
                //        (occurrence.AFTER_DERAIL_IND != 0 || returnAll))
                //        return true;
                //    break;
                case "48": //DG Cars Involved Total
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_CARS_INVOLVED_IND == 1 &&
                        occurrence.ACC_INC_TYPE_ID != 20 &&
                        (occurrence.TOT_DG_CARS_INVOLVED == 0 ||
                        occurrence.TOT_DG_CARS_INVOLVED == null))
                        return true;
                    break;
                case "49": //DG Released Cars Indicator
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_CARS_INVOLVED_IND == 1 &&
                        occurrence.ACC_INC_TYPE_ID != 20 &&
                        (occurrence.DG_RELEASED_CAR_IND == null || returnAll))
                        return true;
                    break;
                case "50": //DG Cars Involved Total
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_CARS_INVOLVED_IND == 0 &&
                        !(occurrence.TOT_DG_CARS_INVOLVED == null ||
                        occurrence.TOT_DG_CARS_INVOLVED == 0))
                        return true;
                    break;
                case "51": //DG Released Car Indicator
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_CARS_INVOLVED_IND == 0 &&
                        occurrence.ACC_INC_TYPE_ID != 20 &&
                        (occurrence.DG_RELEASED_CAR_IND == 1 || returnAll))
                        return true;
                    break;
                case "52": //Occurrence Type
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_RELEASED_CAR_IND == 1 &&
                        (occurrence.OCC_TYPE_ID != 1 || returnAll))
                        return true;
                    break;
                case "53": //DG Cars Involved Indicator
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_RELEASED_CAR_IND == 1 &&
                        (occurrence.DG_CARS_INVOLVED_IND != 1 || returnAll))
                        return true;
                    break;
                case "54": //Total DG Cars Involved
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_RELEASED_CAR_IND == 1 &&
                        (occurrence.TOT_DG_CARS_INVOLVED == 0 ||
                        occurrence.TOT_DG_CARS_INVOLVED == null))
                        return true;
                    break;
                case "55": //Total DG Released Cars
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_RELEASED_CAR_IND == 1 &&
                        (occurrence.TOT_DG_RELEASED_CAR == 0 ||
                        occurrence.TOT_DG_RELEASED_CAR == null))
                        return true;
                    break;
                case "56": //Derailed R/S Total
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DERAILED_RS_IND == 1 &&
                        (occurrence.TOT_DERAILED_RS == 0 ||
                        occurrence.TOT_DERAILED_RS == null))
                        return true;
                    break;
                case "57": //Total DG Cars
                    if (occurrence.OCC_TYPE_ID != 2 && ValidateRollingStockTotals(occurrence, RSIndicator.DGCarsInvolved) != occurrence.TOT_DG_CARS_INVOLVED &&
                        !(ValidateRollingStockTotals(occurrence, RSIndicator.DGCarsInvolved) == 0 && occurrence.TOT_DG_CARS_INVOLVED == null))
                        return true;
                    break;
                case "58": //Total DG Released Cars
                    if (occurrence.OCC_TYPE_ID != 2 && ValidateRollingStockTotals(occurrence, RSIndicator.DGReleasedCars) != occurrence.TOT_DG_RELEASED_CAR &&
                        !(ValidateRollingStockTotals(occurrence, RSIndicator.DGReleasedCars) == 0 && occurrence.TOT_DG_RELEASED_CAR == null))
                        return true;
                    break;
                case "59": //Total Derailed RS
                    if (occurrence.OCC_TYPE_ID != 2 && ValidateRollingStockTotals(occurrence, RSIndicator.TotalDerailed) != occurrence.TOT_DERAILED_RS &&
                         !(ValidateRollingStockTotals(occurrence, RSIndicator.TotalDerailed) == 0 && occurrence.TOT_DERAILED_RS == null))
                        return true;
                    break;
                case "60": //Total RS Involved
                    if (occurrence.OCC_TYPE_ID != 2 && ValidateRollingStockTotals(occurrence, RSIndicator.Total) != occurrence.TOT_RS_INVOLVED &&
                        !(ValidateRollingStockTotals(occurrence, RSIndicator.Total) == 0 && occurrence.TOT_RS_INVOLVED == null))
                        return true;
                    break;
                case "61": //Station (Railway)
                    if (occurrence.CLASS_ID != 13)
                    {
                        if ((occurrence.OCC_TYPE_ID == 1 || occurrence.OCC_TYPE_ID == 3) && (occurrence.PLACE_ID == null || returnAll))
                            return true;
                    }
                    break;
                case "62": //Train Collision Type
                    if (occurrence.AFTER_DERAIL_IND == 1 && (occurrence.COLLISION_TYPE_ID == null || returnAll))
                        return true;
                    break;
                case "63": //Summary - Occurrence Summary
                    if (occurrence.INITIAL_SUMMARY == null || occurrence.INITIAL_SUMMARY == "" || returnAll)
                        return true;
                    break;
                case "64": //Summary - Deployed Indicator
                    if (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.DEPLOYED_IND == null || returnAll)
                        return true;
                    break;
                case "65": //Summary - Responsible Region

                    break;
                case "66": //Notification Details - Reported By
                    if (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.REPORTED_BY_ID == null || returnAll)
                        return true;
                    break;
                case "67": //Notification Details - Reporting Co
                    if (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.REPORTING_CO_ID == null || returnAll)
                        return true;
                    break;
                case "68": //Notification Details - Reported Date
                    if (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.REPORTED_DT == null || returnAll)
                        return true;
                    break;
                case "69": //Notification Details - Reported Time
                    if (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.REPORTED_TIME == null || returnAll)
                        return true;
                    break;
                case "70": //Notification Details - Report Taken By
                    if (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.REPORT_TAKEN_BY_CASS_IND_ID == null || occurrence.INVESTIGATION_TEAM.REPORT_TAKEN_BY_CASS_WINDOWS_ID == null || returnAll)
                        return true;
                    break;
                case "71": //Summary - Class 4 - TextBox 1
                    //TFS 2942: Combine the 3 Class 1's textboxes in one rule, since the RadMaskedTextBox was causing js errors. This is now tied to a label instead of a textbox
                    if (occurrence.CLASS_ID == 1 && (occurrence.INVESTIGATION_TEAM == null || occurrence.INVESTIGATION_TEAM.CLASS_1_NO_1 == null || occurrence.INVESTIGATION_TEAM.CLASS_1_NO_2 == null || occurrence.INVESTIGATION_TEAM.CLASS_1_NO_3 == null))
                        return true;
                    break;
                case "74": //Team Roles - On Site
                    if (occurrence.INVESTIGATION_TEAM != null && occurrence.INVESTIGATION_TEAM.DEPLOYED_IND == 1)
                    {
                        var noMemberOnSite = false;
                        CassServiceClient client = new(new HttpClient());
                        IEnumerable<OccurrenceTeamMember> teamMembers = await client.RetrieveOccurrenceMembersAsync("RODS", occurrence.OCC_ID, null, null);
                        if (teamMembers != null)
                        {
                            //At least one team member must be on site if the investigation team has been marked as Deployed:
                            noMemberOnSite = teamMembers.Where(t => t.RodsOnSiteInd == 1).Count() == 0;
                        }
                        return noMemberOnSite;
                    }
                    break;
                case "75": //Environmental Conditions - Obstruction Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ENVIRO_CONDITION != null &&
                        occurrence.ENVIRO_CONDITION.TRAIN_VISIBILITY_OBSTRUCT_IND == 1 &&
                        (occurrence.ENVIRO_CONDITION.TRAIN_VISIBILITY_TYPE_ID == null || returnAll))
                        return true;
                    break;
                case "76": //Train - Approx. Train Speed
                           //TFS   #2188: One train could be stopped when a collision occurs. Only one train needs to have > 0.

                    //------------------
                    // AR 2022-08-03: TFS #3052, TFS #3076, Helpdesk #82423 (as a reminder from investigators)
                    // "Need to remove speed missing mandatory rule for when acc/inc type is collision with object."
                    //------------------

                    if ((occurrence.ACC_INC_TYPE_ID == 15 || //CROSSING
                        occurrence.ACC_INC_TYPE_ID == 33 ||  //COLLISION INVOLVING TRACK UNIT
                        occurrence.ACC_INC_TYPE_ID == 44 ||  //R/S COLL. WITH ABANDONED VEHICLE
                        occurrence.ACC_INC_TYPE_ID == 45 ||  //R/S COLL. WITH OBJECT
                        occurrence.ACC_INC_TYPE_ID == 50 ||  //R/S COLL. WITH OBJECT (NO DERAILMENT, NO DAMAGE)
                        occurrence.ACC_INC_TYPE_ID == 51) && //R/S COLL. WITH ABANDONED VEHICLE (NO DERAILMENT, NO DAMAGE)
                        occurrence.TRAIN.Any(x => x.TRAIN_OPERATION != null && x.TRAIN_OPERATION.APPROX_TRAIN_SPEED == 0) &&
                        //!occurrence.TRAIN.Any(x => x.TRAIN_OPERATION != null && x.TRAIN_OPERATION.APPROX_TRAIN_SPEED > 0)
                        !occurrence.TRAIN.Any(x => x.TRAIN_OPERATION != null && x.TRAIN_OPERATION.APPROX_TRAIN_SPEED >= 0)
                        )
                    {
                        return true;
                    }
                    else
                    if (occurrence.ACC_INC_TYPE_ID == 29 ||     //MAIN-TRACK TRAIN COLLISION
                        occurrence.ACC_INC_TYPE_ID == 30 ||     //MAIN-TRACK TRAIN DERAILMENT
                        occurrence.ACC_INC_TYPE_ID == 31 ||     //NON-MAIN-TRACK TRAIN COLLISION
                        occurrence.ACC_INC_TYPE_ID == 32 ||     //NON-MAIN-TRACK TRAIN DERAILMENT
                        occurrence.ACC_INC_TYPE_ID == 34 ||     //DERAILMENT INVOLVING TRACK UNIT
                        occurrence.ACC_INC_TYPE_ID == 49 ||     //NON-MAIN-TRACK TRAIN COLLISION (NO DERAILMENT, NO DAMAGE)
                        occurrence.ACC_INC_TYPE_ID == 52 ||     //MAIN-TRACK TRAIN DERAILMENT (NO DAMAGE)
                        occurrence.ACC_INC_TYPE_ID == 53 ||     //DERAILMENT INVOLVING TRACK UNIT (NO DAMAGE)
                        occurrence.ACC_INC_TYPE_ID == 54)       //NON-MAIN-TRACK TRAIN DERAILMENT (NO DAMAGE)
                    {
                        var speedAboveZero = false;
                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            if (train.TRAIN_OPERATION != null && train.TRAIN_OPERATION.APPROX_TRAIN_SPEED != null)
                            {
                                //if (train.TRAIN_OPERATION.APPROX_TRAIN_SPEED != 0)
                                if (train.TRAIN_OPERATION.APPROX_TRAIN_SPEED >= 0)
                                {
                                    speedAboveZero = true;
                                    break;
                                }
                            }
                        }
                        if (speedAboveZero == false)
                            return true;
                    }
                    break;
                case "77": //Train - Method of Train Control
                    if (TRAINeq != null &&
                        (occurrence.ACC_INC_TYPE_ID == 37 ||
                        occurrence.ACC_INC_TYPE_ID == 29 ||
                        occurrence.ACC_INC_TYPE_ID == 30 ||
                        occurrence.ACC_INC_TYPE_ID == 38 ||
                        occurrence.ACC_INC_TYPE_ID == 49))
                    {
                        //When adding a new train TRAINeq is null
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (train != null && (train.TRAIN_OPERATION == null || train.TRAIN_OPERATION.TRAIN_CONTROL_ID == null || train.TRAIN_OPERATION.TRAIN_CONTROL_ID == 0))
                            return true;
                    }
                    break;
                case "78": //Injuries - Totals must be greater than 0
                    if (occurrence.INJURIES_IND == 1)
                    {
                        var hshTotals = GetInjuriesTotals(occurrence);

                        if (hshTotals["Fatal"].ToString() == "0" &&
                            hshTotals["Serious"].ToString() == "0" &&
                            hshTotals["Minor"].ToString() == "0")
                        {
                            return true;
                        }
                    }
                    break;
                case "79": //Injuries - Totals must be 0
                    if (occurrence.INJURIES_IND == 0)
                    {
                        var hshTotals = GetInjuriesTotals(occurrence);

                        if (hshTotals["Fatal"].ToString() != "0" ||
                            hshTotals["Serious"].ToString() != "0" ||
                            hshTotals["Minor"].ToString() != "0")
                        {
                            return true;
                        }
                    }
                    break;
                case "80": //Track - Track No/Name
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null &&
                        (string.IsNullOrWhiteSpace(occurrence.TRACK.TRACK_NO_NAME) || returnAll))
                        return true;
                    break;
                case "81": //Track - # of Tracks Involved
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null &&
                        (occurrence.TRACK.NO_TRACKS_INVOLVED == null || occurrence.TRACK.NO_TRACKS_INVOLVED == 0 || returnAll))
                        return true;
                    break;
                case "82": //Track - Yard Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null && occurrence.TRACK.TRACK_TYPE_ID == 3 &&
                        (occurrence.TRACK.YARD_TYPE_ID == null || returnAll))
                        return true;
                    break;
                case "83": //Track - Yard Owner
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null && occurrence.TRACK.TRACK_TYPE_ID == 3 &&
                        (occurrence.TRACK.YARD_OWNER_ID == null || returnAll))
                        return true;
                    break;
                case "84": //Track - Yard Name
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null && occurrence.TRACK.TRACK_TYPE_ID == 3 &&
                        (occurrence.TRACK.YARD_NAME_ID == null || returnAll))
                        return true;
                    break;
                case "85": //Track - Track Owner
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null && occurrence.TRACK.TRACK_TYPE_ID == 2 &&
                        (occurrence.TRACK.TRACK_OWNER_ID == null || returnAll))
                        return true;
                    break;
                case "86": //Track - Track Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null &&
                        (occurrence.ACC_INC_TYPE_ID == 29 || occurrence.ACC_INC_TYPE_ID == 30 || occurrence.ACC_INC_TYPE_ID == 52) &&
                        occurrence.TRACK.TRACK_TYPE_ID != 1)
                        return true;
                    break;
                case "87": //Track - Track Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null &&
                        (occurrence.ACC_INC_TYPE_ID == 31 || occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 49 || occurrence.ACC_INC_TYPE_ID == 54) &&
                        !(occurrence.TRACK.TRACK_TYPE_ID == 2 || occurrence.TRACK.TRACK_TYPE_ID == 3))
                        return true;
                    break;
                case "88": //Track - Rail Weight
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.RAIL != null &&
                        (occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 30) &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.RAIL.RAIL_WT == null || returnAll))
                        return true;
                    break;
                case "89": //Track - Rail Type
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 30) &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.RAIL == null || occurrence.RAIL.RAIL_TYPE_ID == null || returnAll))
                        return true;
                    break;
                case "90": //Track - Rail Manufacturer
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 30) &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.RAIL == null || occurrence.RAIL.RAIL_MANUFACTURER_ID == null || returnAll))
                        return true;
                    break;
                case "91": //Track - Rail Manufacturer Date
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 30) &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.RAIL == null || occurrence.RAIL.RAIL_MANUFACTURED_DT == null || returnAll))
                        return true;
                    break;
                case "92": //Geometry - Track Alignment (Curvature)
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 22 || occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 30) &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.TRACK_GEOMETRY == null || occurrence.TRACK_GEOMETRY.CURVATURE_ID == null || returnAll))
                        return true;
                    break;
                case "93": //Track - Inspection History
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK != null &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        occurrence.TRACK.TRACK_INSPECT_IND == 1)
                    {
                        var inspectedRecordsValid = true;

                        foreach (TRACK_INSPECT trackInspect in occurrence.TRACK.TRACK_INSPECT)
                        {
                            if (trackInspect.TRACK_INSPECT_TYPE_ID == null || trackInspect.TRACK_INSPECT_DT == null)
                                inspectedRecordsValid = false;
                        }

                        if (inspectedRecordsValid == false || occurrence.TRACK.TRACK_INSPECT == null || occurrence.TRACK.TRACK_INSPECT.Count == 0)
                            return true;
                    }
                    break;
                case "94": //Geometry - Track Gradient
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK_GEOMETRY != null &&
                        occurrence.TRACK_GEOMETRY.CURVATURE_ID == 1 &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.TRACK_GEOMETRY.TRACK_GRADIENT_ID == null || returnAll))
                        return true;
                    break;
                case "95": //Geometry - Track Grade %
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK_GEOMETRY != null &&
                        occurrence.TRACK_GEOMETRY.CURVATURE_ID == 1 &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.TRACK_GEOMETRY.TRACK_GRADE_PCT == null || returnAll))
                        return true;
                    break;
                case "96": //Geometry - Curvature Degree
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK_GEOMETRY != null &&
                        occurrence.TRACK_GEOMETRY.CURVATURE_ID == 2 &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.TRACK_GEOMETRY.CURVATURE_DEGREE == null || returnAll))
                        return true;
                    break;
                case "97": //Geometry - Track Gradient
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK_GEOMETRY != null &&
                        occurrence.TRACK_GEOMETRY.CURVATURE_ID == 2 &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.TRACK_GEOMETRY.CURVATURE_DEGREE == null || returnAll))
                        return true;
                    break;
                case "98": //Geometry - Track Grade %
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRACK_GEOMETRY != null &&
                        occurrence.TRACK_GEOMETRY.CURVATURE_ID == 2 &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                        (occurrence.TRACK_GEOMETRY.TRACK_GRADE_PCT == null || returnAll))
                        return true;
                    break;
                //
                case "99": //Train screen - # TRAIN Involved - Close out TFS# 2188
                    if (occurrence.OCC_TYPE_ID != 2 && (occurrence.TRAIN == null || occurrence.TRAIN.Count == 0))
                    {
                        if (!((occurrence.ACC_INC_TYPE_ID == 37 || //MAIN-TRACK SWITCH IN ABNORMAL POSITION TFS# 2188: Allow 0, no blank
                                    occurrence.ACC_INC_TYPE_ID == 39 || //SIGNAL LESS RESTRICTIVE THAN REQUIRED TFS# 2188: Allow 0, no blank
                                    occurrence.ACC_INC_TYPE_ID == 40) && //UNPROTECTED OVERLAP OF AUTHORITIES TFS# 2188: Allow 0, no blank
                                    occurrence.AFTER_DERAIL_IND == 0))
                        {
                            return true;
                        }
                    }
                    break;
                case "100": //Train - TRAIN
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null &&
                        occurrence.TRAIN.Count != occurrence.NO_TRAIN_INVOLVED)
                        return true;
                    break;
                case "101": //Train - Train Name
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if (train.TRAIN_NO_NAME == null || train.TRAIN_NO_NAME == "" || returnAll)
                                return true;
                    }
                    break;
                case "102": //Train - Train Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if (train.TRAIN_TYPE_ID == null || returnAll)
                                return true;
                    }
                    break;
                case "103": //Train - # of Cars and # of Locomotives
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if ((train.NO_CARS == null || train.NO_CARS == 0) && (train.NO_LOCOMOTIVES == null || train.NO_LOCOMOTIVES == 0))
                                return true;
                    }
                    break;
                case "104": //Train - Timetable Direction
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (train != null && occurrence.TRACK != null)
                            if (occurrence.TRACK.TRACK_TYPE_ID == 1 &&
                                (train.TIMETABLE_DIR_ID == null || returnAll))
                                return true;
                    }
                    break;
                case "105": //Train - Train Type
                    //IF Occ Type is NOT "2: Voluntary" AND
                    //  Acc/Inc Type is NOT "15: CROSSING" OR "23: TRESPASSER" AND
                    //  TRAIN Type = "22: N/A"
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if ((occurrence.ACC_INC_TYPE_ID != 15 || occurrence.ACC_INC_TYPE_ID != 23) &&
                                (train.TRAIN_TYPE_ID == 22 || returnAll))
                                return true;
                    }
                    break;
                case "106": //Train - # of Cars
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if (occurrence.ACC_INC_TYPE_ID == 20 &&
                                train.TRAIN_TYPE_ID == 8 &&
                                (train.NO_CARS != 1 || returnAll))
                                return true;
                    }
                    break;
                case "107": //Train - Train Length
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if ((occurrence.ACC_INC_TYPE_ID == 15 ||
                                occurrence.ACC_INC_TYPE_ID == 29 ||
                                occurrence.ACC_INC_TYPE_ID == 30 ||
                                occurrence.ACC_INC_TYPE_ID == 31 ||
                                occurrence.ACC_INC_TYPE_ID == 32 ||
                                occurrence.ACC_INC_TYPE_ID == 38 ||
                                occurrence.ACC_INC_TYPE_ID == 22 ||
                                occurrence.ACC_INC_TYPE_ID == 49 ||
                                occurrence.ACC_INC_TYPE_ID == 52 ||
                                occurrence.ACC_INC_TYPE_ID == 54) &&
                                (train.TRAIN_LENGTH_FT == null || returnAll))
                                return true;
                    }
                    break;
                case "108": //Train - Train Tonnage
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if ((occurrence.ACC_INC_TYPE_ID == 15 ||
                                occurrence.ACC_INC_TYPE_ID == 29 ||
                                occurrence.ACC_INC_TYPE_ID == 30 ||
                                occurrence.ACC_INC_TYPE_ID == 31 ||
                                occurrence.ACC_INC_TYPE_ID == 32 ||
                                occurrence.ACC_INC_TYPE_ID == 38 ||
                                occurrence.ACC_INC_TYPE_ID == 22) &&
                                (train.TRAIN_TONNAGE == null || returnAll))
                                return true;
                    }
                    break;
                case "109": //Train - Timetable Direction
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null))
                            if ((occurrence.ACC_INC_TYPE_ID != 16 ||
                                occurrence.ACC_INC_TYPE_ID != 17 ||
                                occurrence.ACC_INC_TYPE_ID != 20 ||
                                occurrence.ACC_INC_TYPE_ID != 32) &&
                                (train.TRAIN_OPERATOR_ID == null || returnAll))
                                return true;
                    }
                    break;
                case "110": //Occurrence - # of TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if ((occurrence.COLLISION_TYPE_ID == 120 ||
                            occurrence.COLLISION_TYPE_ID == 121) &&
                            (occurrence.NO_TRAIN_INVOLVED != 1 || returnAll))
                            return true;
                    }
                    break;
                case "111": //Occurrence - # of TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.COLLISION_TYPE_ID != 120 && //SAME TRAIN, ONE MOVING, OTHER STANDING
                            occurrence.COLLISION_TYPE_ID != 121 && //SAME TRAIN, BOTH MOVING
                            occurrence.COLLISION_TYPE_ID != 124 && //WITH STRUCTURE (from TFS #2999)
                            occurrence.COLLISION_TYPE_ID != 125 && //WITH OTHER (from TFS #2999)
                            (occurrence.ACC_INC_TYPE_ID == 29 ||
                            occurrence.ACC_INC_TYPE_ID == 31 ||
                            occurrence.ACC_INC_TYPE_ID == 33 ||
                            occurrence.ACC_INC_TYPE_ID == 49) &&
                            (occurrence.NO_TRAIN_INVOLVED < 1 || returnAll))
                            return true;
                    }
                    break;
                case "112": //Train - TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.COLLISION_TYPE_ID != 120 && //SAME TRAIN, ONE MOVING, OTHER STANDING
                            occurrence.COLLISION_TYPE_ID != 121 && //SAME TRAIN, BOTH MOVING
                            occurrence.COLLISION_TYPE_ID != 124 && //WITH STRUCTURE (from TFS #2999)
                            occurrence.COLLISION_TYPE_ID != 125 && //WITH OTHER (from TFS #2999)
                            (occurrence.ACC_INC_TYPE_ID == 29 ||
                            occurrence.ACC_INC_TYPE_ID == 31 ||
                            occurrence.ACC_INC_TYPE_ID == 33 ||
                            occurrence.ACC_INC_TYPE_ID == 49) &&
                            (occurrence.TRAIN == null || occurrence.TRAIN.Count < 1))
                            return true;
                    }
                    break;
                case "113": //Occurrence - # of TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.AFTER_DERAIL_IND == 1 &&
                            occurrence.COLLISION_TYPE_ID != 120 && //SAME TRAIN, ONE MOVING, OTHER STANDING
                            occurrence.COLLISION_TYPE_ID != 121 && //SAME TRAIN, BOTH MOVING
                            occurrence.COLLISION_TYPE_ID != 124 && //WITH STRUCTURE (from TFS #2999)
                            occurrence.COLLISION_TYPE_ID != 125 && //WITH OTHER (from TFS #2999)
                            (occurrence.NO_TRAIN_INVOLVED < 1 || returnAll))
                            return true;
                    }
                    break;
                case "114": //Train - TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.AFTER_DERAIL_IND == 1 &&
                            occurrence.COLLISION_TYPE_ID != 120 && //SAME TRAIN, ONE MOVING, OTHER STANDING
                            occurrence.COLLISION_TYPE_ID != 121 && //SAME TRAIN, BOTH MOVING
                            occurrence.COLLISION_TYPE_ID != 124 && //WITH STRUCTURE (from TFS #2999)
                            occurrence.COLLISION_TYPE_ID != 125 && //WITH OTHER (from TFS #2999)
                            (occurrence.TRAIN == null || occurrence.TRAIN.Count < 1))
                            return true;
                    }
                    break;
                case "115": //Occurrence - # of TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.ACC_INC_TYPE_ID != 29 && // MAIN-TRACK TRAIN COLLISION
                            occurrence.ACC_INC_TYPE_ID != 31 && // NON-MAIN-TRACK TRAIN COLLISION
                            occurrence.ACC_INC_TYPE_ID != 33 && // COLLISION INVOLVING TRACK UNIT
                            occurrence.ACC_INC_TYPE_ID != 49 && // NON-MAIN-TRACK TRAIN COLLISION (NO DERAILMENT, NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID != 15 && //CROSSING
                            occurrence.ACC_INC_TYPE_ID != 44 && //R/S COLL.. WITH ABANDONED VEHICLE
                            occurrence.ACC_INC_TYPE_ID != 45 && //R/S COLL. WITH OBJECT
                            occurrence.ACC_INC_TYPE_ID != 48 && //TRESPASSER 
                            occurrence.ACC_INC_TYPE_ID != 46 && //EMPLOYEE 
                            occurrence.ACC_INC_TYPE_ID != 16 && //FIRE ON-BOARD R/S (ACCIDENT)
                            occurrence.ACC_INC_TYPE_ID != 56 && //FIRE (INCIDENT)
                            occurrence.ACC_INC_TYPE_ID != 17 && //EXPLOSION 
                            occurrence.ACC_INC_TYPE_ID != 47 && //PASSENGER
                            occurrence.ACC_INC_TYPE_ID != 22 && //RUNAWAY ROLLING STOCK                            
                            occurrence.ACC_INC_TYPE_ID != 51 && //R/S COLL. WITH ABANDONED VEHICLE (NO DERAILMENT, NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID != 50 && //R/S COLL. WITH OBJECT (NO DERAILMENT, NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID != 37 && //MAIN-TRACK SWITCH IN ABNORMAL POSITION TFS# 2188: Allow 0, no blank
                            occurrence.ACC_INC_TYPE_ID != 39 && //SIGNAL LESS RESTRICTIVE THAN REQUIRED TFS# 2188: Allow 0, no blank
                            occurrence.ACC_INC_TYPE_ID != 40 && //UNPROTECTED OVERLAP OF AUTHORITIES TFS# 2188: Allow 0, no blank
                            occurrence.AFTER_DERAIL_IND == 0 &&
                            (occurrence.NO_TRAIN_INVOLVED != 1 || returnAll))
                            return true;
                    }
                    break;
                case "116": //Train - TRAIN
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.ACC_INC_TYPE_ID != 29 && // MAIN-TRACK TRAIN COLLISION
                            occurrence.ACC_INC_TYPE_ID != 31 && // NON-MAIN-TRACK TRAIN COLLISION
                            occurrence.ACC_INC_TYPE_ID != 33 && // COLLISION INVOLVING TRACK UNIT
                            occurrence.ACC_INC_TYPE_ID != 49 && // NON-MAIN-TRACK TRAIN COLLISION (NO DERAILMENT, NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID != 15 && //CROSSING
                            occurrence.ACC_INC_TYPE_ID != 44 && //R/S COLL.. WITH ABANDONED VEHICLE
                            occurrence.ACC_INC_TYPE_ID != 45 && //R/S COLL. WITH OBJECT
                            occurrence.ACC_INC_TYPE_ID != 48 && //TRESPASSER 
                            occurrence.ACC_INC_TYPE_ID != 46 && //EMPLOYEE 
                            occurrence.ACC_INC_TYPE_ID != 16 && //FIRE ON-BOARD R/S (ACCIDENT)
                            occurrence.ACC_INC_TYPE_ID != 56 && //FIRE (INCIDENT)
                            occurrence.ACC_INC_TYPE_ID != 17 && //EXPLOSION 
                            occurrence.ACC_INC_TYPE_ID != 47 && //PASSENGER
                            occurrence.ACC_INC_TYPE_ID != 22 && //RUNAWAY ROLLING STOCK
                            occurrence.ACC_INC_TYPE_ID != 37 && //MAIN-TRACK SWITCH IN ABNORMAL POSITION TFS# 2188: Allow 0, no blank
                            occurrence.ACC_INC_TYPE_ID != 39 && //SIGNAL LESS RESTRICTIVE THAN REQUIRED TFS# 2188: Allow 0, no blank
                            occurrence.ACC_INC_TYPE_ID != 40 && //UNPROTECTED OVERLAP OF AUTHORITIES #2188 and #2934
                            occurrence.ACC_INC_TYPE_ID != 51 && //R/S COLL. WITH ABANDONED VEHICLE (NO DERAILMENT, NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID != 50 && //R/S COLL. WITH OBJECT (NO DERAILMENT, NO DAMAGE)
                            occurrence.AFTER_DERAIL_IND == 0 &&
                            (occurrence.TRAIN == null || occurrence.TRAIN.Count != 1))
                            return true;
                    }
                    break;
                case "117": //Occurrence - Accident/Incident Type
                    if (occurrence.OCC_TYPE_ID != 2) //2: VOLUNTARY
                    {
                        if (occurrence.OCC_TYPE_ID == 1 && //1: ACCIDENT
                            (occurrence.ACC_INC_TYPE_ID == 29 || //29: MAIN-TRACK TRAIN COLLISION
                            occurrence.ACC_INC_TYPE_ID == 31 || //31: NON-MAIN-TRACK TRAIN COLLISION
                            occurrence.ACC_INC_TYPE_ID == 30 || //30: MAIN-TRACK TRAIN DERAILMENT
                            occurrence.ACC_INC_TYPE_ID == 32) || //32: NON-MAIN-TRACK TRAIN DERAILMENT


                            (occurrence.OCC_TYPE_ID == 3 || occurrence.OCC_TYPE_ID == 4) && //3: INCIDENT, 4: PROVINCIAL
                            (occurrence.ACC_INC_TYPE_ID == 49 || //49: NON-MAIN-TRACK TRAIN COLLISION (NO DERAILMENT, NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID == 52 || //52: MAIN-TRACK TRAIN DERAILMENT (NO DAMAGE)
                            occurrence.ACC_INC_TYPE_ID == 54) || returnAll) //NON-MAIN-TRACK TRAIN DERAILMENT (NO DAMAGE)

                            foreach (TRAIN train in occurrence.TRAIN)
                            {
                                if (train.TRAIN_TYPE_ID == 23 || train.TRAIN_TYPE_ID == 24) //23: TRACK UNIT/HI-RAIL, 24: TRACK UNIT/OTHER
                                    return true;
                                else if (train.TRAIN_TYPE_ID == 12) // 12: WORK
                                {
                                    foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                                    {
                                        //As per TFS 3000, remove 125:SNOWPLOW and 147:MAINTENANCE EQUIPMENT R/S from the rule
                                        //125:SNOWPLOW, 142:TRACKMOBILE, 145:TRACK UNIT/HI-RAIL, 146:TRACK UNIT/OTHER, 147:MAINTENANCE EQUIPMENT R/S
                                        if (rs.RS_TYPE_ID == 142 || rs.RS_TYPE_ID == 145 || rs.RS_TYPE_ID == 146)
                                            return true;
                                    }
                                }
                            }
                    }
                    break;
                case "118": //Rolling Stock - Minimum of 1 Rolling Stock
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID != 37 &&  //MAIN-TRACK SWITCH IN ABNORMAL POSITION TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 39 &&  //SIGNAL LESS RESTRICTIVE THAN REQUIRED TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 40 && //UNPROTECTED OVERLAP OF AUTHORITIES TFS# 2188: Allow 0, no blank
                        occurrence.ACC_INC_TYPE_ID != 46)  //EMPLOYEE TFS# 2188: Allow 0, no blank
                    {
                        var rollingStock = false;

                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            if (train.ROLLING_STOCK != null && train.ROLLING_STOCK.Count >= 1)
                            {
                                rollingStock = true;
                                break;
                            }
                        }
                        if (rollingStock == false)
                            return true;
                    }
                    break;
                case "119": //Rolling Stock - R/S Initial
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null) && !(train.ROLLING_STOCK == null))
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.RS_INITIAL == null || rollingStock.RS_INITIAL == "")
                                    return true;
                        }
                    }
                    break;
                case "120": //Rolling Stock - R/S No
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null) && !(train.ROLLING_STOCK == null))
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.RS_NO == 0 || returnAll)
                                    return true;
                        }
                    }
                    break;
                case "121": //Rolling Stock - R/S Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();

                        if (!(train == null) && !(train.ROLLING_STOCK == null))
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.RS_TYPE_ID == null || returnAll)
                                    return true;
                        }
                    }
                    break;
                case "122": //Rolling Stock - 1 R/S Record Only
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20)
                    {
                        var rsCount = 0;

                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            if (train.ROLLING_STOCK != null && train.ROLLING_STOCK.Count >= 1)
                            {
                                rsCount = train.ROLLING_STOCK.Count;

                                if (rsCount > 1)
                                    break;
                            }
                        }
                        if (rsCount != 1)
                            return true;
                    }
                    break;
                case "123": //Rolling Stock - At least 1 R/S Record DG
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.ACC_INC_TYPE_ID == 20)
                    {
                        var dgRS = false;

                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                            {
                                if (rs.DG_CAR_IND == 1)
                                {
                                    dgRS = true;
                                    break;
                                }
                            }
                        }
                        if (dgRS == false)
                            return true;
                    }
                    break;
                case "124": //Rolling Stock - At least 1 R/S Record Derailed
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 30 ||
                        occurrence.ACC_INC_TYPE_ID == 32 ||
                        occurrence.ACC_INC_TYPE_ID == 34 ||
                        occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54 ||
                        occurrence.DERAILED_RS_IND == 1))
                    {
                        var derailedRS = false;

                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                            {
                                if (rs.DERAILED_RS_IND == 1)
                                {
                                    derailedRS = true;
                                    break;
                                }
                            }
                        }
                        if (derailedRS == false)
                            return true;
                    }
                    break;
                case "125": //Rolling Stock - At least 1 R/S Record DG Released
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.OCC_TYPE_ID == 1 &&
                        occurrence.DG_RELEASED_CAR_IND == 1)
                    {
                        var dgReleasedRS = false;

                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                            {
                                if (rs.DG_RELEASED_CAR_IND == 1)
                                {
                                    dgReleasedRS = true;
                                    break;
                                }
                            }
                        }
                        if (dgReleasedRS == false)
                            return true;
                    }
                    break;
                case "126": //Rolling Stock - At least 1 R/S Record DG Car
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.DG_CARS_INVOLVED_IND == 1)
                    {
                        var dgCarsRS = false;

                        foreach (TRAIN train in occurrence.TRAIN)
                        {
                            foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                            {
                                if (rs.DG_CAR_IND == 1)
                                {
                                    dgCarsRS = true;
                                    break;
                                }
                            }
                        }
                        if (dgCarsRS == false)
                            return true;
                    }
                    break;
                //TFS 2827: Fuel Lost quantity shouldn't be required for close-out
                //case "127": //Rolling Stock - Fuel Lost Indicator
                //    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                //    {
                //        var train = occurrence.TRAIN.Where(t => t.TrainSeq == TRAINeq).FirstOrDefault();

                //        if (!(train == null) && train.ROLLING_STOCK != null)
                //        {
                //            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TrainSeq == train.TrainSeq && rs.RsInitialSeq == rsSeq).FirstOrDefault();

                //            if (!(rollingStock == null))
                //                if ((rollingStock.RS_TYPE_ID == 132) &&
                //                    (rollingStock.FUEL_LOST_IND == null || returnAll))
                //                    return true;
                //        }
                //    }
                //    break;
                case "128": //Rolling Stock - Car Load Status
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.RS_TYPE_ID != 132 &&
                                    (rollingStock.CAR_LOAD_STATUS_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "129": //Rolling Stock - How was Fuel Lost
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.FUEL_LOST_IND == 1 &&
                                    (rollingStock.FUEL_LOST_TYPE_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "130": //Rolling Stock - Quantity/Rate
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.FUEL_LOST_IND == 1 &&
                                    (rollingStock.FUEL_LOST_QTY == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "131": //Rolling Stock - Evacuation/Egress from R/S
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if ((rollingStock.RS_TYPE_ID == 104 || rollingStock.RS_TYPE_ID == 105 ||
                                    rollingStock.RS_TYPE_ID == 106 || rollingStock.RS_TYPE_ID == 107 ||
                                    rollingStock.RS_TYPE_ID == 108 || rollingStock.RS_TYPE_ID == 109 ||
                                    rollingStock.RS_TYPE_ID == 110 || rollingStock.RS_TYPE_ID == 111 ||
                                    rollingStock.RS_TYPE_ID == 125 || rollingStock.RS_TYPE_ID == 132 ||
                                    rollingStock.RS_TYPE_ID == 138 || rollingStock.RS_TYPE_ID == 140 ||
                                    rollingStock.RS_TYPE_ID == 142 || rollingStock.RS_TYPE_ID == 145 ||
                                    rollingStock.RS_TYPE_ID == 146 || rollingStock.RS_TYPE_ID == 147) &&
                                    occurrence.OCC_TYPE_ID == 1 && (rollingStock.EVAC_EGRESS_IND == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "132": //Rolling Stock - Crashworthiness Information
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if ((rollingStock.RS_TYPE_ID == 104 || rollingStock.RS_TYPE_ID == 105 ||
                                    rollingStock.RS_TYPE_ID == 106 || rollingStock.RS_TYPE_ID == 107 ||
                                    rollingStock.RS_TYPE_ID == 108 || rollingStock.RS_TYPE_ID == 109 ||
                                    rollingStock.RS_TYPE_ID == 110 || rollingStock.RS_TYPE_ID == 111 ||
                                    rollingStock.RS_TYPE_ID == 115 || rollingStock.RS_TYPE_ID == 116 ||
                                    rollingStock.RS_TYPE_ID == 117 || rollingStock.RS_TYPE_ID == 125 ||
                                    rollingStock.RS_TYPE_ID == 132 || rollingStock.RS_TYPE_ID == 138 ||
                                    rollingStock.RS_TYPE_ID == 140 || rollingStock.RS_TYPE_ID == 142 ||
                                    rollingStock.RS_TYPE_ID == 145 || rollingStock.RS_TYPE_ID == 146 ||
                                    rollingStock.RS_TYPE_ID == 147) &&
                                    (occurrence.ACC_INC_TYPE_ID == 15 || occurrence.ACC_INC_TYPE_ID == 16 ||
                                    occurrence.ACC_INC_TYPE_ID == 17 || occurrence.ACC_INC_TYPE_ID == 29 ||
                                    occurrence.ACC_INC_TYPE_ID == 30 || occurrence.ACC_INC_TYPE_ID == 31 ||
                                    occurrence.ACC_INC_TYPE_ID == 32 || occurrence.ACC_INC_TYPE_ID == 33 ||
                                    occurrence.ACC_INC_TYPE_ID == 34) &&
                                    occurrence.OCC_TYPE_ID == 1 &&
                                    (rollingStock.CRASH_INFO_AVAIL_IND == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "133": //DG Cargo - # of DG Products Involved
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            //if (!(rollingStock == null || rollingStock.DG_CARGO == null))
                            //    if (rollingStock.DG_CAR_IND == 1 &&
                            //        (rollingStock.DG_CARGO.NO_DG_PRODUCTS_INVOLVED < 1 || returnAll))
                            //        return true;
                            if (!(rollingStock == null))
                                if (rollingStock.DG_CAR_IND == 1 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.NO_DG_PRODUCTS_INVOLVED == null ||
                                    rollingStock.DG_CARGO.NO_DG_PRODUCTS_INVOLVED < 1 || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "217": //DG Cargo - Product Name
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.DG_CAR_IND == 1 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.PRODUCT_TYPE_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "134": //DG Cargo - # of DG Products Released
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            //if (!(rollingStock == null || rollingStock.DG_CARGO == null))
                            //    if (rollingStock.DG_RELEASED_CAR_IND == 1 &&
                            //        (rollingStock.DG_CARGO.NO_DG_PRODUCTS_RELEASED < 1 || returnAll))
                            //        return true;
                            if (!(rollingStock == null))
                                if (rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.NO_DG_PRODUCTS_RELEASED == null ||
                                    rollingStock.DG_CARGO.NO_DG_PRODUCTS_RELEASED < 1 || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "135": //DG Cargo - Shipper Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.SHIPPER_NAME == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "136": //DG Cargo - Consignee Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.CONSIGNEE_NAME == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "137": //DG Cargo - Quantity Carried
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.QTY_CARRIED == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "138": //DG Cargo - Release Location
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.RELEASE_LOCATION_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "139": //DG Cargo - Release Quantity/Rate
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.RATE_OF_RELEASE == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "140": //DG Cargo - Release Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.RELEASE_TYPE_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "141": //DG Cargo - Remaining Cargo Offloaded
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.OFFLOAD_IND == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "142": //DG Cargo - Shipper Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 5 || occurrence.CLASS_ID == 13) &&  // <--- AR: CLASS_ID value for Class 6 is 13!
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.SHIPPER_NAME == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "143": //DG Cargo - Consignee Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.CONSIGNEE_NAME == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "144": //DG Cargo - Shipper Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 && rollingStock.DG_RELEASED_CAR_IND == 1 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.RELEASE_TYPE_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "145": //DG Cargo - Shipper Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 3 && occurrence.ACC_INC_TYPE_ID == 20 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.SHIPPING_TYPE_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "146": //DG Cargo - Leak Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 3 && occurrence.ACC_INC_TYPE_ID == 20 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.LEAK_TYPE_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "147": //DG Cargo - Discovered By
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 3 && occurrence.ACC_INC_TYPE_ID == 20 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.DISCOVERED_BY_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "148": //DG Cargo - Shipper Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 3 && occurrence.ACC_INC_TYPE_ID == 20 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.SHIPPER_NAME == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "149": //DG Cargo - Consignee Name/Loc
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 3 && occurrence.ACC_INC_TYPE_ID == 20 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.CONSIGNEE_NAME == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "150": //DG Cargo - Insulated Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 3 && occurrence.ACC_INC_TYPE_ID == 20 &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.INSULATED_IND == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "151": //DG Cargo - Tank Car Damage
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 &&
                                    (rollingStock.RS_TYPE_ID == 116 || rollingStock.RS_TYPE_ID == 117 || rollingStock.RS_TYPE_ID == 148) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.TANK_DAMAGE_IND == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "152": //DG Cargo - Tank Spec.
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 &&
                                    (rollingStock.RS_TYPE_ID == 116 || rollingStock.RS_TYPE_ID == 117 || rollingStock.RS_TYPE_ID == 148) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.TANK_SPEC_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "11": //DG Cargo - Tank Spec. Initial
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (occurrence.OCC_TYPE_ID == 1 &&
                                    (rollingStock.RS_TYPE_ID == 116 || rollingStock.RS_TYPE_ID == 117 || rollingStock.RS_TYPE_ID == 148) &&
                                    (rollingStock.DG_CARGO == null || rollingStock.DG_CARGO.TANK_SPEC_INIT_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "153": //Crashworthiness - Damage Location
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null || rollingStock.DG_CARGO == null))
                                if (occurrence.ACC_INC_TYPE_ID != 20 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO.TANK_DAMAGE_IND == 1 || rollingStock.CRASH_INFO_AVAIL_IND == 1) &&
                                    (rollingStock.CRASHWORTHINESS == null || rollingStock.CRASHWORTHINESS.DAMAGE_LOCATION_ID == null || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "154": //Crashworthiness - At least 1 R/S Position
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null || rollingStock.DG_CARGO == null))
                                if (occurrence.ACC_INC_TYPE_ID != 20 &&
                                    (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) &&
                                    (rollingStock.DG_CARGO.TANK_DAMAGE_IND == 1 || rollingStock.CRASH_INFO_AVAIL_IND == 1) &&
                                    (rollingStock.CRASHWORTHINESS == null || rollingStock.CRASHWORTHINESS.RS_OVERTURNED != 1 && rollingStock.CRASHWORTHINESS.RS_LEANED != 1 &&
                                    rollingStock.CRASHWORTHINESS.RS_DESTROYED != 1 && rollingStock.CRASHWORTHINESS.RS_CLIMBED != 1 &&
                                    rollingStock.CRASHWORTHINESS.RS_SLID != 1 && rollingStock.CRASHWORTHINESS.RS_UPRIGHT != 1))
                                    return true;
                        }
                    }
                    break;
                case "155": //Crashworthiness - # Persons Evacuated
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null || rollingStock.DG_CARGO == null))
                                if (rollingStock.EVAC_EGRESS_IND == 1 &&
                                    (rollingStock.CRASHWORTHINESS == null || rollingStock.CRASHWORTHINESS.NO_PERSONS_EVAC < 1 || returnAll))
                                    return true;
                        }
                    }
                    break;
                case "156": //Crashworthiness - At least 1 record entered for R/S Evacuation
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.EVAC_EGRESS_IND == 1 &&
                                    (rollingStock.RS_EVACUATION == null || rollingStock.RS_EVACUATION.Count == 0))
                                    return true;
                        }
                    }
                    break;
                case "157": //Crashworthiness - Each R/S Evacuation record, Ease of Egress cannot be null
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.TRAIN != null)
                    {
                        var train = occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault();
                        if (!(train == null) && train.ROLLING_STOCK != null)
                        {
                            var rollingStock = train.ROLLING_STOCK.Where(rs => rs.TRAIN_SEQ == train.TRAIN_SEQ && rs.RS_INITIAL_SEQ == rsSeq).FirstOrDefault();

                            if (!(rollingStock == null))
                                if (rollingStock.EVAC_EGRESS_IND == 1)
                                {
                                    foreach (RS_EVACUATION rsEvac in rollingStock.RS_EVACUATION)
                                    {
                                        if (rsEvac.EASE_OF_EGRESS_ID == null)
                                            return true;
                                    }
                                }
                        }
                    }
                    break;
                case "158": //Area Evacuated - All fields must be blank because of Evacuation indicator on occurrence screen
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.EVACUATION_IND != 1 && occurrence.OCC_EVACUATION != null)
                    {
                        return true;
                    }
                    break;
                case "159": //Crossing - All fields must be blank because of Accident/Incident type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID != 15 && occurrence.CROSSING != null)
                    {
                        return true;
                    }
                    break;
                case "160": //AWD - All fields must be blank because of Accident/Incident type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID != 15 && occurrence.AWD != null)
                    {
                        return true;
                    }
                    break;
                case "161": //Crossing Vehicle - All fields must be blank because of Accident/Incident type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID != 15 && occurrence.CROSSING_VEHICLE != null)
                    {
                        return true;
                    }
                    break;
                case "162": //Trespasser - All fields must be blank because of Accident/Incident type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID != 23 && occurrence.ACC_INC_TYPE_ID != 44 && occurrence.TRESPASSER != null)
                    {
                        return true;
                    }
                    break;
                case "163": //Crossing - Impact Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 &&
                        (occurrence.CROSSING == null || occurrence.CROSSING.XING_IMPACT_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "164": //Crossing - Crossing Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 &&
                        (occurrence.CROSSING == null || occurrence.CROSSING.XING_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "165": //Crossing - Crossing Location
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 &&
                        (occurrence.CROSSING == null || occurrence.CROSSING.XING_LOCATION_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "166": //Crossing - # of Tracks
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 &&
                        (occurrence.CROSSING == null || occurrence.CROSSING.NO_TRACKS < 1 || returnAll))
                    {
                        return true;
                    }
                    break;
                case "167": //Crossing - Street Name
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        (occurrence.CROSSING.XING_TYPE_ID == 1 || occurrence.CROSSING.XING_TYPE_ID == 2) &&
                        occurrence.OCC_TYPE_ID != 4 && (occurrence.CROSSING.STREET == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "168": //Crossing - TC No
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        (occurrence.CROSSING.XING_TYPE_ID == 1 || occurrence.CROSSING.XING_TYPE_ID == 2) &&
                        occurrence.OCC_TYPE_ID != 4 && (occurrence.CROSSING.XING_TC_NO == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "169": //AWD - AWD Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        occurrence.CROSSING.XING_TYPE_ID == 1 &&
                        (occurrence.AWD == null || occurrence.AWD.AWD_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "170": //Crossing Vehicle - # of Vehicles
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        occurrence.CROSSING.XING_IMPACT_TYPE_ID != 3 &&
                        (occurrence.CROSSING_VEHICLE == null || occurrence.CROSSING_VEHICLE.NO_VEHICLES_INVOLVED == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "171": //Crossing Vehicle - Driver Action
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        occurrence.CROSSING.XING_IMPACT_TYPE_ID != 3 &&
                        (occurrence.CROSSING_VEHICLE == null || occurrence.CROSSING_VEHICLE.DRIVER_ACTION_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "172": //Crossing Vehicle - Vehicle Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        occurrence.CROSSING.XING_IMPACT_TYPE_ID != 3 &&
                        (occurrence.CROSSING_VEHICLE == null || occurrence.CROSSING_VEHICLE.VEHICLE_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "173": //Crossing Vehicle - Vehicle Carrying DG Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        occurrence.CROSSING.XING_IMPACT_TYPE_ID != 3 &&
                        (occurrence.CROSSING_VEHICLE == null || occurrence.CROSSING_VEHICLE.VEHICLE_CARRYING_DG_IND == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "174": //Crossing Vehicle - DG Product Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING_VEHICLE != null &&
                        occurrence.CROSSING_VEHICLE.VEHICLE_CARRYING_DG_IND == 1 &&
                        (occurrence.CROSSING_VEHICLE.PRODUCT_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "175": //Crossing Vehicle - Vehicle Released DG
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING_VEHICLE != null &&
                        occurrence.CROSSING_VEHICLE.VEHICLE_CARRYING_DG_IND == 1 &&
                        (occurrence.CROSSING_VEHICLE.VEHICLE_RELEASED_DG_IND == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "176": //Crossing Vehicle - Driver Visibility Obstructed Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING != null &&
                        occurrence.CROSSING.XING_TYPE_ID == null && occurrence.CROSSING_VEHICLE != null &&
                        (occurrence.CROSSING_VEHICLE.DRIVER_VISIBILITY_OBSTRUCT_IND == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "177": //Crossing Vehicle - Obstruction Type
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING_VEHICLE != null &&
                        occurrence.CROSSING_VEHICLE.DRIVER_VISIBILITY_OBSTRUCT_IND == 1 &&
                        (occurrence.CROSSING_VEHICLE.DRIVER_VISIBILITY_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "178": //Crossing Vehicle - Driver Action
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 15 && occurrence.CROSSING_VEHICLE != null &&
                        occurrence.CROSSING_VEHICLE.VEHICLE_ABANDONED_IND == 1 &&
                        (occurrence.CROSSING_VEHICLE.DRIVER_ACTION_ID != null && occurrence.CROSSING_VEHICLE.DRIVER_ACTION_ID != 8 || returnAll))
                    {
                        return true;
                    }
                    break;
                case "179": //Trespasser - Vehicle Type
                    if (occurrence.OCC_TYPE_ID != 2 && (occurrence.ACC_INC_TYPE_ID == 23 || occurrence.ACC_INC_TYPE_ID == 44 || occurrence.ACC_INC_TYPE_ID == 51) &&
                        occurrence.TRESPASSER != null && occurrence.TRESPASSER.VEHICLE_IND == 1 &&
                        (occurrence.TRESPASSER.VEHICLE_TYPE_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "180": //Trespasser - Fence Condition
                    if (occurrence.OCC_TYPE_ID != 2 && (occurrence.ACC_INC_TYPE_ID == 23 || occurrence.ACC_INC_TYPE_ID == 44 || occurrence.ACC_INC_TYPE_ID == 51) &&
                        occurrence.TRESPASSER != null && occurrence.TRESPASSER.FENCE_IND == 1 &&
                        (occurrence.TRESPASSER.FENCE_CONDITION_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "181": //Trespasser - Sign Condition
                    if (occurrence.OCC_TYPE_ID != 2 && (occurrence.ACC_INC_TYPE_ID == 23 || occurrence.ACC_INC_TYPE_ID == 44 || occurrence.ACC_INC_TYPE_ID == 51) &&
                        occurrence.TRESPASSER != null && occurrence.TRESPASSER.SIGN_IND == 1 &&
                        (occurrence.TRESPASSER.SIGN_CONDITION_ID == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "182": //Trespasser - # of Tracks
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 23 &&
                        occurrence.TRESPASSER != null &&
                        (occurrence.TRESPASSER.NO_TRACKS < 1 || returnAll))
                    {
                        return true;
                    }
                    break;
                case "183": //Trespasser - Vehicle Involved Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && occurrence.ACC_INC_TYPE_ID == 23 &&
                        occurrence.TRESPASSER != null &&
                        (occurrence.TRESPASSER.VEHICLE_IND == null || returnAll))
                    {
                        return true;
                    }
                    break;
                case "184": //Trespasser - Vehicle Involved Indicator
                    if (occurrence.OCC_TYPE_ID != 2 && (occurrence.ACC_INC_TYPE_ID == 44 || occurrence.ACC_INC_TYPE_ID == 51) &&
                        occurrence.TRESPASSER != null &&
                        (occurrence.TRESPASSER.VEHICLE_IND != 1 || returnAll))
                    {
                        return true;
                    }
                    break;
                case "185": //Equipment - Axle Location
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        bool causeCodeIsAxles = false;  //Cause Code is Axles and Journal Bearings

                        causeCodeIsAxles = IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, 16);

                        if (causeCodeIsAxles == false)
                        {
                            foreach (CONTRIBUTING_CAUSE_CODES causeCode in occurrence.CONTRIBUTING_CAUSE_CODES)
                            {
                                if (IsCauseCodeValid(causeCode.CAUSE_CODE_ID, 16)) //Rule applies if Cause Code is Axles and Journal Bearings
                                    causeCodeIsAxles = true;
                            }
                        }

                        // Cause Code is Axles and Journal Bearings
                        if (causeCodeIsAxles)
                        {
                            //TFS 2187: Iterate in every RS. MM is satisfied if ONE RS has an axle location
                            foreach (TRAIN train in occurrence.TRAIN)
                            {
                                foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                                {
                                    if (rs != null && rs.EQUIPMENT != null)
                                    {
                                        if (rs.EQUIPMENT.AXLE_LOCATION_ID != null)
                                        {
                                            //On of the RS has a Axle Location, so MM does NOT apply
                                            return false;
                                        }

                                    }
                                }
                            }

                            //NONE of the RS has a Axle Location, so MM APPLIES
                            return true;
                        }
                    }
                    break;
                case "186": //Equipment - Wheel Location
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        bool causeCodeIsWheels = false;  //Cause Code is Wheels

                        causeCodeIsWheels = IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, 17);

                        if (causeCodeIsWheels == false)
                        {
                            foreach (CONTRIBUTING_CAUSE_CODES causeCode in occurrence.CONTRIBUTING_CAUSE_CODES)
                            {
                                if (IsCauseCodeValid(causeCode.CAUSE_CODE_ID, 17)) //Rule applies if Cause Code is Wheels
                                    causeCodeIsWheels = true;
                            }
                        }

                        // Cause Code is Wheels
                        if (causeCodeIsWheels)
                        {
                            //TFS 2187: Iterate in every RS. MM is satisfied if ONE RS has a wheel location
                            foreach (TRAIN train in occurrence.TRAIN)
                            {
                                foreach (ROLLING_STOCK rs in train.ROLLING_STOCK)
                                {
                                    if (rs != null && rs.EQUIPMENT != null)
                                    {
                                        if (rs.EQUIPMENT.WHEEL_LOCATION_ID != null)
                                        {
                                            //On of the RS has a Wheel Location, so MM does NOT apply
                                            return false;
                                        }

                                    }
                                }
                            }

                            //NONE of the RS has a Wheel Location, so MM APPLIES
                            return true;

                        }
                    }
                    break;
                case "187": //Geometry - Track Alignment (Curvature)
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        bool causeCodeIsT106orT107 = false;  //Cause Code is T106 or T107

                        causeCodeIsT106orT107 = IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, 279) || IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, 280);

                        if (causeCodeIsT106orT107 == false)
                        {
                            foreach (CONTRIBUTING_CAUSE_CODES causeCode in occurrence.CONTRIBUTING_CAUSE_CODES)
                            {
                                if (IsCauseCodeValid(causeCode.CAUSE_CODE_ID, 279) || IsCauseCodeValid(causeCode.CAUSE_CODE_ID, 280)) //Rule applies if Cause Code is T106 or T107
                                    causeCodeIsT106orT107 = true;
                            }
                        }

                        // Cause Code is T106 or T107
                        if (causeCodeIsT106orT107)
                        {
                            if (occurrence.TRACK_GEOMETRY == null || occurrence.TRACK_GEOMETRY.CURVATURE_ID != 2 && occurrence.TRACK_GEOMETRY.CURVATURE_ID != 3 || returnAll)
                                return true;
                        }
                    }
                    break;
                case "188": //Tieplates/Turnouts - Tie Plate Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TIE_PLATE_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "189": //Tieplates/Turnouts - Tie Plate Size
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TIE_PLATE_SIZE == null || returnAll)
                            return true;
                    }
                    break;
                case "190": //Tieplates/Turnouts - Track Fastener Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TRACK_FASTENER_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "191": //Tieplates/Turnouts - # of Fasteners per tie
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.NO_FASTENERS_PER_TIE == null || returnAll)
                            return true;
                    }
                    break;
                case "192": //Tieplates/Turnouts - Tie Material Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TIE_MATERIAL_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "193": //Tieplates/Turnouts - Number of Ties per 100 ft
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.NO_TIES_PER_100FT == null || returnAll)
                            return true;
                    }
                    break;
                case "194": //Tieplates/Turnouts - Tie Size
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Rail Joint Bar/Rail Anchoring(8) or Track Geometry(7)
                        7,
                        8
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TIE_SIZE_IN == null || returnAll)
                            return true;
                    }
                    break;
                case "195": //Tieplates/Turnouts - Turnout No
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Frog Switches and Track Appliances (9)
                        9
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TURNOUT_NO == null || returnAll)
                            return true;
                    }
                    break;
                case "196": //Tieplates/Turnouts - Rail Weight
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Frog Switches and Track Appliances (9)
                        9
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.RAIL_WT == null || returnAll)
                            return true;
                    }
                    break;
                case "197": //Tieplates/Turnouts - Switch Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Frog Switches and Track Appliances (9)
                        9
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.TURNOUT_SWITCH_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "198": //Tieplates/Turnouts - Switch Position
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Frog Switches and Track Appliances (9)
                        9
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.SWITCH_POSITION_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "199": //Tieplates/Turnouts - Train Direction
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Frog Switches and Track Appliances (9)
                        9
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.SWITCH_DIR_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "200": //Tieplates/Turnouts - Frog Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Frog Switches and Track Appliances (9)
                        9
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TIE_PLATE == null || occurrence.TIE_PLATE.FROG_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "201": //Track Geometry - Ballast Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Roadbed (6)
                        6
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TRACK_GEOMETRY == null || occurrence.TRACK_GEOMETRY.BALLAST_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "202": //Track Geometry - Subgrade Type
                    _searchedCauseCodes = new List<int>
                    {
                        //Cause Code is Roadbed (6)
                        6
                    };

                    if (ValidateAccIncTypeAndCauseCode(occurrence, _searchedCauseCodes))
                    {
                        if (occurrence.TRACK_GEOMETRY == null || occurrence.TRACK_GEOMETRY.SUBGRADE_TYPE_ID == null || returnAll)
                            return true;
                    }
                    break;
                case "203": //Occurrence - Cause Code
                    if (occurrence.OCC_TYPE_ID != 2)
                    {
                        if (occurrence.PRIME_RWY_CAUSE_CODE_ID == 218 && (occurrence.CONTRIBUTING_CAUSE_CODES == null || occurrence.CONTRIBUTING_CAUSE_CODES.Count == 0)) //M505
                            return true;
                    }
                    break;
                case "204": //Crew/Workload - Crew Member Type
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().CREW_TYPE_ID == null ||
                        returnAll))
                        return true;
                    break;
                case "205": //Crew/Workload - Hrs on Duty/Call
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().ON_DUTY_HRS == null ||
                        returnAll))
                        return true;
                    break;
                case "206": //Crew/Workload - Hrs Worked Last 24 hrs
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().WORK_LAST_24HRS == null ||
                        returnAll))
                        return true;
                    break;
                case "207": //Crew/Workload - Hrs Worked Last 3 days
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().WORK_LAST_3DAYS == null ||
                        returnAll))
                        return true;
                    break;
                case "208": //Crew/Workload - Time of Day
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().TIME_OF_DAY_IND == null ||
                        returnAll))
                        return true;
                    break;
                case "209": //Crew/Workload - Circadian Disruption
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().CIRCADIAN_DISRUPTION_IND == null ||
                        returnAll))
                        return true;
                    break;
                case "210": //Crew/Workload - Hours Awake
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().HRS_AWAKE_IND == null ||
                        returnAll))
                        return true;
                    break;
                case "211": //Crew/Workload - Quality of Sleep
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().QUALITY_OF_SLEEP_IND == null ||
                        returnAll))
                        return true;
                    break;
                case "212": //Crew/Workload - Sleep Debt
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().SLEEP_DEBT_IND == null ||
                        returnAll))
                        return true;
                    break;
                case "213": //Crew/Workload - Time Since Last Sleep
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().TIME_SINCE_LAST_SLEEP_HRS == null ||
                        returnAll))
                        return true;
                    break;
                case "214": //Crew/Workload - Time of Sleep Period From
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().TIME_OF_SLEEP_FROM == null ||
                        returnAll))
                        return true;
                    break;
                case "215": //Crew/Workload - Time of Sleep Period To
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().TIME_OF_SLEEP_TO == null ||
                        returnAll))
                        return true;
                    break;
                case "216": //Crew/Workload - Sleep in last 72 hrs
                    if (ValidateCrewWorkload(occurrence, TRAINeq, crewSeq) &&
                        (occurrence.TRAIN.Where(t => t.TRAIN_SEQ == TRAINeq).FirstOrDefault().TRAIN_CREW.Where(c => c.CREW_SEQ == crewSeq).FirstOrDefault().SLEEP_IN_LAST_72HRS == null ||
                        returnAll))
                        return true;
                    break;
                case "218": //Total RS Involved is > 2 for certain incident type  
                    if ((occurrence.OCC_TYPE_ID == 3 || occurrence.OCC_TYPE_ID == 4) &&
                        occurrence.TOT_RS_INVOLVED > 2 &&
                        (occurrence.ACC_INC_TYPE_ID == 52 ||
                        occurrence.ACC_INC_TYPE_ID == 53 ||
                        occurrence.ACC_INC_TYPE_ID == 54))
                        return true;
                    break;
                case "223": //Watchlist checkboxes: one of the boxes must be Y (except Derail)
                    if (occurrence.OCC_TYPE_ID != 2 &&
                        occurrence.RUNAWAY_ROLLING_STOCK_IND == 1 &&
                        occurrence.WL_SECUREMENT_IND != 1 && occurrence.WL_LOSS_OF_CONTROL_IND != 1 && occurrence.WL_SWITCHING_WITHOUT_AIR_IND != 1)
                        return true;
                    break;
            }
            return false;
        }


        private int ValidateRollingStockTotals(OCCURRENCE occurrence, RSIndicator indicator)
        {
            int count = 0;

            foreach (TRAIN train in occurrence.TRAIN.Where(t => t.OCC_ID == occurrence.OCC_ID))
            {
                if (indicator == RSIndicator.Total && train.ROLLING_STOCK != null)
                {
                    count += train.ROLLING_STOCK.Count();
                }
                else
                {
                    foreach (ROLLING_STOCK rollingStock in train.ROLLING_STOCK)
                    {
                        switch (indicator)
                        {
                            case RSIndicator.DGCarsInvolved:
                                if (rollingStock.DG_CAR_IND == 1)
                                    count += 1;
                                break;
                            case RSIndicator.DGReleasedCars:
                                if (rollingStock.DG_RELEASED_CAR_IND == 1)
                                    count += 1;
                                break;
                            case RSIndicator.TotalDerailed:
                                if (rollingStock.DERAILED_RS_IND == 1)
                                    count += 1;
                                break;
                        }
                    }
                }
            }

            return count;
        }

        public System.Collections.Hashtable GetInjuriesTotals(OCCURRENCE currentOCCURRENCE)
        {
            System.Collections.Hashtable hshTotals = new System.Collections.Hashtable();

            int totalFatal = 0;
            int totalSerious = 0;
            int totalMinor = 0;

            if (!(currentOCCURRENCE.OFF_TRAIN_INJURIES == null))
            {
                // Off Train Fatal
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_EMPLOYEE == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_EMPLOYEE;
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_MOTOR_PASS == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_MOTOR_PASS;
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_MOTORIST == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_MOTORIST;
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_OTHER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_OTHER;
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_PASSENGER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_PASSENGER;
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_PEDESTRIAN == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_PEDESTRIAN;
                totalFatal += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_TRESPASSER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_FATAL_TRESPASSER;

                // Off Train Serious
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_EMPLOYEE == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_EMPLOYEE;
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTOR_PASS == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTOR_PASS;
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTORIST == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_MOTORIST;
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_OTHER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_OTHER;
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_PASSENGER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_PASSENGER;
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_PEDESTRIAN == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_PEDESTRIAN;
                totalSerious += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_TRESPASSER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_SERIOUS_TRESPASSER;

                // Off Train Minor
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_EMPLOYEE == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_EMPLOYEE;
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_MOTOR_PASS == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_MOTOR_PASS;
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_MOTORIST == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_MOTORIST;
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_OTHER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_OTHER;
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_PASSENGER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_PASSENGER;
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_PEDESTRIAN == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_PEDESTRIAN;
                totalMinor += currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_TRESPASSER == null ? 0 : (int)currentOCCURRENCE.OFF_TRAIN_INJURIES.OFF_MINOR_TRESPASSER;
            }

            foreach (TRAIN train in currentOCCURRENCE.TRAIN)
            {
                if (!(train.ON_TRAIN_INJURIES == null))
                {
                    // On Train Fatal
                    totalFatal += train.ON_TRAIN_INJURIES.ON_FATAL_EMPLOYEE == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_FATAL_EMPLOYEE;
                    totalFatal += train.ON_TRAIN_INJURIES.ON_FATAL_OTHER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_FATAL_OTHER;
                    totalFatal += train.ON_TRAIN_INJURIES.ON_FATAL_PASSENGER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_FATAL_PASSENGER;

                    // On Train Serious
                    totalSerious += train.ON_TRAIN_INJURIES.ON_SERIOUS_EMPLOYEE == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_SERIOUS_EMPLOYEE;
                    totalSerious += train.ON_TRAIN_INJURIES.ON_SERIOUS_OTHER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_SERIOUS_OTHER;
                    totalSerious += train.ON_TRAIN_INJURIES.ON_SERIOUS_PASSENGER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_SERIOUS_PASSENGER;

                    // On Train Minor
                    totalMinor += train.ON_TRAIN_INJURIES.ON_MINOR_EMPLOYEE == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_MINOR_EMPLOYEE;
                    totalMinor += train.ON_TRAIN_INJURIES.ON_MINOR_OTHER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_MINOR_OTHER;
                    totalMinor += train.ON_TRAIN_INJURIES.ON_MINOR_PASSENGER == null ? 0 : (int)train.ON_TRAIN_INJURIES.ON_MINOR_PASSENGER;
                }
            }

            hshTotals.Add("Fatal", totalFatal);
            hshTotals.Add("Serious", totalSerious);
            hshTotals.Add("Minor", totalMinor);

            return hshTotals;
        }

        /// <summary>
        /// This method determines if the Cause Code associated to the occurrence or one of its ancestors is equal to the provided Cause Code ID.
        /// </summary>
        /// <param name="rwyCauseCode"></param>
        /// <param name="searchedCauseCode"></param>
        /// <returns></returns>
        private bool IsCauseCodeValid(int? rwyCauseCode, int searchedCauseCode)
        {
            if (rwyCauseCode == searchedCauseCode)
                return true;
            if (rwyCauseCode.HasValue)
            {
                CAUSE_CODE_L? lastLevelCauseCode = _occurrenceRepository.GetCauseByCauseCode(rwyCauseCode.Value).GetAwaiter().GetResult();

                if (!(lastLevelCauseCode == null))
                {
                    if (lastLevelCauseCode.CAUSE_CODE_PARENT_ID == searchedCauseCode)
                        return true;
                    if (lastLevelCauseCode.CAUSE_CODE_PARENT_ID.HasValue)
                    {
                        CAUSE_CODE_L? secondLastLevelCauseCode = _occurrenceRepository.GetCauseByCauseCode(lastLevelCauseCode.CAUSE_CODE_PARENT_ID.Value).GetAwaiter().GetResult();
                        if (!(secondLastLevelCauseCode == null))
                        {
                            if (secondLastLevelCauseCode.CAUSE_CODE_PARENT_ID == searchedCauseCode)
                                return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Determine if occurrence is Derailment, Class 1,2,3 and specified Cause Codes.
        /// </summary>
        /// <returns></returns>
        private bool ValidateAccIncTypeAndCauseCode(OCCURRENCE occurrence, List<int> searchedCauseCodeIDs)
        {
            bool causeCodeFound = false;

            if (occurrence.OCC_TYPE_ID != 2 && (occurrence.ACC_INC_TYPE_ID == 30 || occurrence.ACC_INC_TYPE_ID == 32) &&
                        (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3))
            {
                foreach (int causeCodeID in searchedCauseCodeIDs)
                {
                    if (IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, causeCodeID))
                    {
                        causeCodeFound = true;
                        break;
                    }
                }

                if (causeCodeFound == false)
                {
                    foreach (CONTRIBUTING_CAUSE_CODES causeCode in occurrence.CONTRIBUTING_CAUSE_CODES)
                    {
                        foreach (int causeCodeID in searchedCauseCodeIDs)
                        {
                            if (IsCauseCodeValid(causeCode.CAUSE_CODE_ID, causeCodeID))
                            {
                                causeCodeFound = true;
                                break;
                            }
                        }
                    }
                }
            }
            return causeCodeFound;
        }

        /// <summary>
        /// Determine if occurrence is Class 1,2 or 3 and Cause Code is H104 or H199
        /// </summary>
        /// <param name="occurrence"></param>
        /// <param name="trainSeq"></param>
        /// <param name="crewSeq"></param>
        /// <returns></returns>
        private bool ValidateCrewWorkload(OCCURRENCE occurrence, int? trainSeq = null, int? crewSeq = null)
        {
            if (occurrence.OCC_TYPE_ID != 2 && (occurrence.CLASS_ID == 4 || occurrence.CLASS_ID == 2 || occurrence.CLASS_ID == 3) && trainSeq > 0 && crewSeq > 0)
            {
                bool causeCodeIsH104orH199 = false;  //Cause Code is H104(325) or H199(326)

                causeCodeIsH104orH199 = IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, 325) || IsCauseCodeValid(occurrence.PRIME_RWY_CAUSE_CODE_ID, 326);

                if (causeCodeIsH104orH199 == false)
                {
                    foreach (CONTRIBUTING_CAUSE_CODES causeCode in occurrence.CONTRIBUTING_CAUSE_CODES)
                    {
                        if (IsCauseCodeValid(causeCode.CAUSE_CODE_ID, 325) || IsCauseCodeValid(causeCode.CAUSE_CODE_ID, 326)) //Rule applies if Cause Code is H104(325) or H199(326)
                            causeCodeIsH104orH199 = true;
                    }
                }
                return causeCodeIsH104orH199;
            }
            return false;
        }
    }
}
