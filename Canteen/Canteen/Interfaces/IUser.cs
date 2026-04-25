using Canteen.Models;

namespace Canteen.Interfaces
{
    public interface IUser
    {
        void Add(User user);
        List<User> GetAll();
        void Delete(User user);
        User GetId(int id);
        void Update(User user);
        List<User> search(string name);

    }
}
