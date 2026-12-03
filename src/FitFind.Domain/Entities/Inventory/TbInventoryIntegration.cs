namespace FitFind.Domain.Entities.Inventory;

public class TbInventoryIntegration : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }

    public string Token { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;
}
