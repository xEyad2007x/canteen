using Canteen.Models;

namespace Canteen.Interfaces
{
    public interface IOrder
    {
        void Add(Order order);
        List<Order> GetAll();
        Order Get(int id);
    }
}
