using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;


namespace TSB.RODS.Data
{
    class ComplexTypes
    {
    }

    #region ComplexTypes

    [ComplexType]
    //[EdmComplexTypeAttribute(NamespaceName = "RODSModel", Name = "MissingMandatory")]
    [DataContract(IsReference = true)]
    [Serializable()]
    public partial class MissingMandatory
    {
        #region Factory Method

        /// <summary>
        /// Create a new MissingMandatory object.
        /// </summary>
        /// <param name="conditionID">Initial value of the ConditionID property.</param>
        /// <param name="field">Initial value of the Field property.</param>
        /// <param name="screenID">Initial value of the ScreenID property.</param>
        /// <param name="screen">Initial value of the Screen property.</param>
        /// <param name="url">Initial value of the Url property.</param>
        /// <param name="message">Initial value of the Message property.</param>
        /// <param name="webControlID">Initial value of the WebControlID property.</param>
        /// <param name="train">Initial value of the Train property.</param>
        /// <param name="rS">Initial value of the RS property.</param>
        /// <param name="validValue">Initial value of the ValidValue property.</param>
        /// <param name="webControlType">Initial value of the WebControlType property.</param>
        /// <param name="invalidValue">Initial value of the InvalidValue property.</param>
        /// <param name="crew">Initial value of the Crew property.</param>
        public static MissingMandatory CreateMissingMandatory(int conditionID, string field, string screenID, string screen, string url, string message, string webControlID, string train, string rS, string validValue, string webControlType, string invalidValue, string crew)
        {
            MissingMandatory missingMandatory = new MissingMandatory
            {
                ConditionID = conditionID,
                Field = field,
                ScreenID = screenID,
                Screen = screen,
                Url = url,
                Message = message,
                WebControlID = webControlID,
                Train = train,
                RS = rS,
                ValidValue = validValue,
                WebControlType = webControlType,
                InvalidValue = invalidValue,
                Crew = crew
            };
            return missingMandatory;
        }

        #endregion

        #region Primitive Properties

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        [DataMember()]
        public int ConditionID { get; set; }

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        [DataMemberAttribute()]
        public required string Field { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public required string ScreenID { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public required string Screen { get; set; }

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public string Url { get; set; }
        

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public string Message { get; set; }
        

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public required string WebControlID { get; set; }
        

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public required string Train { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        //[DisallowNull]
        [DataMemberAttribute()]
        public required string RS { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        /// 
        [DataMemberAttribute()]
        public required string ValidValue { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Decimal> MinValue { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Decimal> MaxValue { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        [DataMemberAttribute()]
        public required string WebControlType { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        [DataMemberAttribute()]
        public required string InvalidValue { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [DisallowNull]
        [DataMemberAttribute()]
        public required string Crew { get; set; }
        
        #endregion

    }

    /// <summary>
    /// No Metadata Documentation available.
    /// </summary>
    //[EdmComplexTypeAttribute(NamespaceName = "RODSModel", Name = "OccurrenceSearch")]
    [DataContractAttribute(IsReference = true)]
    [Serializable()]
    public partial class OccurrenceSearch //: ComplexObject
    {
        #region Primitive Properties

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public string OCC_NO { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        //[AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.DateTime> OCC_DT { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        //[AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.DateTime> DT_FROM { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.DateTime> DT_TO { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> CLASS_ID { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> OCC_TYPE_ID { get; set; }

        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> ACC_INC_TYPE_ID { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> SUBD_OWNER_ID { get; set; }
        
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> SUBD_NAME_ID { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Decimal> SUBD_MILEAGE { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> PROVINCE_ID { get; set; }
        
        /// <summary>
        /// No Metadata Documentation available.
        /// </summary>
        [AllowNull]
        [DataMemberAttribute()]
        public Nullable<global::System.Int32> CITY_TOWN_ID { get; set; }
        
        #endregion

    }

    #endregion


    public class MyOccurrence
    {
        //[Key]
        public required string OccNo { get; set; }
        public required string AccIncTypeEng { get; set; }
        public required string AccIncTypeFre { get; set; }
        public DateTime OccDate { get; set; }
        public DateTime? ReleasedDate { get; set; }
    }

    public class MyOccurrencesPage
    {
        public required List<MyOccurrence> Items { get; set; }
        public int TotalItems { get; set; }
    }


    public class DailyNotifOccs
    {
        //[Key]
        public required string OccNo { get; set; }
        public required string AccIncTypeEng { get; set; }
        public required string AccIncTypeFre { get; set; }
        public required string ClassDisplay { get; set; }
        public DateTime OccDate { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? ReleasedDate { get; set; }

        public DateTime? DailyReleasedDate { get; set; }
        public required string DailyReleasedBy { get; set; }

        public bool IsSelected { get; set; } = true;
    }


    public class LastUpdateInfo
    {
        //[Key]
        public required string ScreenName { get; set; }
        public DateTime? LastUpdateDate { get; set; }
        public required string LastUpdateUser { get; set; }
        public required string TimeZone { get; set; }
    }

    
}
