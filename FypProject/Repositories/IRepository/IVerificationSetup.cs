using FypProject.Database.Tables;
using FypProject.Models;

namespace FypProject.Repositories.IRepository
{
    public interface IVerificationSetup
    {
        ActionResponseList<Verification> GetVerifications(int? verificationId);
        ActionResponse AddVerification(string verificationType);
        ActionResponse EditVerification(Verification verf);
    }
}
