using SharedKernel.Infra.Identity;

namespace FitFind.Domain.Entities.Auth;

public class TbUser : SharedKernelAppUser
{
    public TbUser() : base() { }

    public TbUser(string userName) : base(userName) { }

}