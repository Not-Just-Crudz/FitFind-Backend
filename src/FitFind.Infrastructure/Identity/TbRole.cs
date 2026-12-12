using SharedKernel.Infra.Identity;

namespace FitFind.Infrastructure.Identity;

public class TbRole : SharedKernelAppRole
{
    public TbRole() : base() { }

    public TbRole(string roleName) : base(roleName) { }

}