using GovAuto.Repositories.Interfaces;

namespace GovAuto.UOW
{
    public interface IUnitOfWork
    {
 

        IUserRepository Users { get; }

        IIntakeFormRepository IntakeForms { get; }
        //IOtpRepository Otps { get; }
        Task CommitAsync();
    }
}
