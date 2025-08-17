using FypProject.Database.Tables;
using FypProject.Models;

namespace FypProject.Repositories.IRepository
{
    public interface IUserSetup
    {
        ActionResponseList<Role> GetRoles();
        ActionResponseList<UserDTO> GetUsers(long? userId, string? E_IdCard, string? pass);
        ActionResponse AddUser(UserDTO user);
        ActionResponse EditUser(UserDTO user);  
        ActionResponseList<AdminDTO> GetAdmins(long? Id);
        ActionResponse AddAdmin(AdminDTO userEntity);
    }
}
