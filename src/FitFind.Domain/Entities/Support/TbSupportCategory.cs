namespace FitFind.Domain.Entities.Support;


public class TbSupportCategory : SharedKernelBaseTable
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    #region Relations Props
    public ICollection<TbSupportTicket> Tickets { get; set; }
        = new List<TbSupportTicket>();
    #endregion
}
