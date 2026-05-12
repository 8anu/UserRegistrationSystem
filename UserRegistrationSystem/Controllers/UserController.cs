using Microsoft.AspNetCore.Mvc;
using UserRegistrationSystem.Models;
using UserRegistrationSystem.Repository;

namespace UserRegistrationSystem.Controllers
{
    public class UserController : Controller
    {
        Repository.Repository repo = new Repository.Repository();

        public ActionResult Index()
        {
            var users = repo.GetUsersList();

            List<User> userList = users.Select(x => new User
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                EmailId = x.EmailId,
                Password = x.Password,
                IsActive = x.IsActive
            }).ToList();

            return View(userList);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                UserDetail ud = new UserDetail()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Password = user.Password,
                    IsActive = user.IsActive
                };

                repo.AddUser(ud);

                return RedirectToAction("Index");
            }

            return View(user);
        }

        public ActionResult Edit(int id)
        {
            var data = repo.GetUser(id);

            User user = new User()
            {
                Id = data.Id,
                FirstName = data.FirstName,
                LastName = data.LastName,
                EmailId = data.EmailId,
                Password = data.Password,
                IsActive = data.IsActive
            };

            return View(user);
        }

        [HttpPost]
        public ActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                UserDetail ud = new UserDetail()
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Password = user.Password,
                    IsActive = user.IsActive
                };

                repo.EditUser(ud);

                return RedirectToAction("Index");
            }

            return View(user);
        }
    }
}