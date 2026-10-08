using System.Runtime.Serialization;

namespace TSB.RODS.Data;

public enum RodsUserClass
{
    RODS_ADMIN,
    RODS_USERS,
    NO_ACCESS
}

[DataContract(Name = nameof(RodsCurrentUser))]
public sealed class RodsCurrentUser
{
    [DataMember(Name = nameof(UserID))]
    public string UserID { get; set; } = string.Empty;

    [DataMember(Name = nameof(UserFullName))]
    public string UserFullName { get; set; } = string.Empty;

    [DataMember(Name = nameof(UserWindowsID))]
    public string? UserWindowsID { get; set; }

    [DataMember(Name = nameof(CASSIndividualID))]
    public int? CASSIndividualID { get; set; }

    [DataMember(Name = nameof(RODSUserClass))]
    public int RODSUserClass { get; set; } = (int)RodsUserClass.NO_ACCESS;

    [DataMember(Name = nameof(RODSUserClassString))]
    public string RODSUserClassString => ((RodsUserClass)RODSUserClass).ToString();

    [DataMember(Name = nameof(UserGroups))]
    public HashSet<string> UserGroups { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

