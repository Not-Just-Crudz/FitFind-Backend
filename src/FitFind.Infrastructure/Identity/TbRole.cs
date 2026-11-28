using SharedKernel.Infra.Identity;

namespace FitFind.Domain.Entities.Auth;

public class TbRole : SharedKernelAppRole
{
    public TbRole() : base() { }

    public TbRole(string roleName) : base(roleName) { }

}