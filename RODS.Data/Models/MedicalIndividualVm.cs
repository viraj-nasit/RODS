namespace TSB.RODS.Data.Models
{
    public class MedicalIndividualVm
    {
        public int OccId { get; set; }

        public int MedicalIndividualSeq { get; set; }

        public string OccNo { get; set; } = null!;

        public string? LastName { get; set; }

        public string? FirstName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public int? InjuryDgRelatedInd { get; set; }

        public string? AddrStreet { get; set; }

        public string? AddrCity { get; set; }

        public string? Province { get; set; }

        public string? AddrCountry { get; set; }

        public string? AddrPostalCode { get; set; }

        public int? LanguageId { get; set; }

        public string? PhoneNo { get; set; }

        public int? IndividualRoleId { get; set; }

        public int? MedicalConditionId { get; set; }

        public int? ToxicologyTestInd { get; set; }

        public string? LastUpdateUser { get; set; }

        public DateTime? LastUpdateDt { get; set; }

    }
}
