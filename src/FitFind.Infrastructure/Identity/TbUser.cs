using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Notification;
using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Entities.Support;
using SharedKernel.Infra.Identity;

namespace FitFind.Infrastructure.Identity;

/// <summary>
/// Application user account and its related customer, merchant, notification, and support data.
/// </summary>
public class TbUser : SharedKernelAppUser
{
    public TbUser() : base() { }

    public TbUser(string userName) : base(userName) { }

    public string? ProfileImageUrl { get; set; }

    public ICollection<TbAddress> Addresses { get; set; } = new List<TbAddress>();
}
