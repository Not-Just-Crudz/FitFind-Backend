using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Accounting;

/// <summary>
/// Chart of accounts. System accounts (BusinessId = null) are global; seller accounts are scoped by BusinessId.
/// </summary>
public class TbAccount : SharedKernelBaseTable
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public AccountType AccountType { get; set; }
    public CurrentStateType CurrentState { get; set; }

    public Guid? ParentAccountId { get; set; }
    public Guid? BusinessId { get; set; }

    #region Relations Props

    public TbAccount? ParentAccount { get; set; }
    public TbBusiness? Business { get; set; }

    public ICollection<TbAccount> ChildAccounts { get; set; } = new List<TbAccount>();
    public ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new List<TbJournalEntryLine>();

    #endregion

}
