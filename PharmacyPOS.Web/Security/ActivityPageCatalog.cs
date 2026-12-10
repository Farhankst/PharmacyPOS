namespace PharmacyPOS.Web.Security;

// Explicit allowlist: never retain arbitrary URL paths, query strings or form values.
public static class ActivityPageCatalog
{
    public static (string Module, string Description)? Find(string? path)
    {
        var normalized = (path ?? "").Trim('/').ToLowerInvariant();
        return normalized switch
        {
            "" => ("Dashboard", "Opened dashboard"),
            "products" => ("Product", "Opened product list"),
            "products/create" => ("Product", "Opened create product form"),
            "account/users" => ("User", "Opened user list"),
            "account/users/create" => ("User", "Opened create user form"),
            "account/roles" => ("Role", "Opened role list"),
            "account/roles/create" => ("Role", "Opened create role form"),
            "account/manage" => ("Account", "Opened account settings"),
            "account/manage/changepassword" => ("Account", "Opened change password form"),
            "account/audit" => ("Audit", "Opened security and audit viewer"),
            _ when normalized.StartsWith("products/edit/") => ("Product", "Opened edit product form"),
            _ when normalized.StartsWith("account/users/edit/") => ("User", "Opened manage user form"),
            _ when normalized.StartsWith("account/roles/edit/") => ("Role", "Opened manage role form"),
            _ => null
        };
    }
}
