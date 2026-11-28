using SharedKernel.Domains.Models.Logging;
using SharedKernel.Domains.Models.RefreshToken;

namespace LockIn.Infra.Context;

public static class SchemaResolver
{
    #region Schema Name Constants

    public const string Identity = "Identity";
    public const string Audit = "Audit";
    public const string Core = "core";
    public const string Auth = "auth";
    public const string Merchant = "merchant";
    public const string Catalog = "catalog";
    public const string Inventory = "inventory";
    public const string Commerce = "commerce";
    public const string Engagement = "engagement";
    public const string Billing = "billing";
    public const string Platform = "platform";

    #endregion

    private static readonly Dictionary<string, string> _schemaMap = new()
    {
        { nameof(TbRefreshToken),      Identity},
        { nameof(TbUserSession),       Identity},
        { nameof(TbAuditLog),         Audit},
    };

    /// <summary>
    /// Returns the SQL Server schema name for the given entity type.
    /// Falls back to "dbo" if not explicitly mapped.
    /// </summary>
    public static string Resolve(Type entityType)
        => _schemaMap.TryGetValue(entityType.Name, out string? schema)
            ? schema
            : "dbo";

}