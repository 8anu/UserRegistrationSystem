using UserRegistrationSystem.Models;

namespace UserRegistrationSystem.Repository
{
    public interface IRepository
    {
        bool AddUser(UserDetail userDetail);

        bool EditUser(UserDetail userDetail);

        UserDetail GetUser(int id);

        List<UserDetail> GetUsersList();
    }
}