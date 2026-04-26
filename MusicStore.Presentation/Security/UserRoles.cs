namespace MusicStore.Presentation.Security;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Cashier = "Cashier";
    public const string Master = "Master";

    public static string FromPositionTitle(string? positionTitle)
    {
        if (string.IsNullOrWhiteSpace(positionTitle))
        {
            throw new InvalidOperationException("Employee position is not assigned.");
        }

        var title = positionTitle.Trim().ToLowerInvariant();
        return title switch
        {
            "директор" or "старший менеджер" => Admin,
            "кассир" => Cashier,
            "мастер" => Master,
            _ => throw new InvalidOperationException($"Unsupported position title '{positionTitle}' for RBAC mapping.")
        };
    }
}
