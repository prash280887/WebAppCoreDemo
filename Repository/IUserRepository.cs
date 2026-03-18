using WebAppCoreDemo.Model;

namespace WebAppCoreDemo.Repository
{
    public interface IUserRepository
    {

        public IEnumerable<UserInfo> GetAllUsers();

        public void AddUser(UserInfo user);
    }
}
