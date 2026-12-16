namespace ApnaSathi.API.Services;

public static class RegistrationRolePolicy
{
    private static readonly HashSet<string> AllowedUserTypes = new(StringComparer.Ordinal)
    {
        "Farmer",
        "Worker",
        "Family",
        "Shopkeeper"
    };

    public static bool IsAllowedUserType(string? userType) =>
        userType is not null && AllowedUserTypes.Contains(userType);
}
