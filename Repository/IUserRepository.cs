using WebAppCoreDemo.Model;

namespace WebAppCoreDemo.Repository
{
    public interface IUserRepository
    {

        public IEnumerable<Users> GetAllUsers();

        public void AddUser(Users user);
    }
}
