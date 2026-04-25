using Canteen.Models;

namespace Canteen.Interfaces
{
    public interface Istaff
    {
        void Add(Staff s);
        List<Staff> GetAll();
        Staff Get(int id);
    }
}
