using FitFind.Domain.Entities.Core;
using SharedKernel.Infra.Identity;

namespace FitFind.Infrastructure.Identity;

public class TbUser : SharedKernelAppUser
{
    public TbUser() : base() { }

    public TbUser(string userName) : base(userName) { }

    public string? ProfileImageUrl { get; set; }

    public ICollection<TbAddress> Addresses { get; set; } = new List<TbAddress>();
}
