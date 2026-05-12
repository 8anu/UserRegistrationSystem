using UserRegistrationSystem.DataAccessLayer;
using UserRegistrationSystem.Models;

namespace UserRegistrationSystem.Repository
{
    public class Repository : IRepository
    {
        UserDetailDbContext db = new UserDetailDbContext();

        public bool AddUser(UserDetail userDetail)
        {
            db.UserDetails.Add(userDetail);
            db.SaveChanges();
            return true;
        }

        public bool EditUser(UserDetail userDetail)
        {
            db.UserDetails.Update(userDetail);
            db.SaveChanges();
            return true;
        }

        public UserDetail GetUser(int id)
        {
            return db.UserDetails.Find(id);
        }

        public List<UserDetail> GetUsersList()
        {
            return db.UserDetails.ToList();
        }
    }
}