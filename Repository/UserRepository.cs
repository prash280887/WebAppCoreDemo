using Microsoft.EntityFrameworkCore;
using WebAppCoreDemo.Model;
using System.Linq;

namespace WebAppCoreDemo.Repository
{
    public class UserRepository : IUserRepository
    {
        AppDBContext _context;
        public UserRepository(AppDBContext appDBContext) {
         _context = appDBContext;
        }

        public IEnumerable<UserInfo> GetAllUsers()
        {
            // Explcit 
            //  _context.Users.Entry().Reference(x => x.Email);

            var users = new List<UserInfo>();

            users.Add(new UserInfo() { Id = 1, Name = "prash", Email = "pk@gmail.com" });
            users.Add(new UserInfo() { Id = 2, Name = "rock", Email = "rock@gmail.com" });

            return users;
          //  _context.Users.AsNoTracking().ToList(); // .Include(x => x.Email);
           // return _context.Users.ToList();
            
        }

        public void AddUser(UserInfo user)
        {
            try
            {
                _context.Database.BeginTransaction();

                _context.Users.Add(new UserInfo() { Id = 1, Name = "p", Email = "pk@gmail.com" });
                _context.SaveChanges();

                _context.Database.CommitTransaction();
            }
            catch (Exception ex)
            {
                _context.Database.RollbackTransaction();
            }



        }

    }
}
