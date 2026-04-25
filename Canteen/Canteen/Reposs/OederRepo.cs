using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Reposs
{
    public class OederRepo:IOrder
    {
        private readonly Context data;

        public OederRepo(Context data)
        {
            this.data = data;
        }

        public void Add(Order s)
        {
           data.Orders.Add(s);
            data.SaveChanges();
        }

        public Order Get(int id)
        {
            return data.Orders
                .Include(a => a.User)
                .Include(a => a.FoodItem)
                .Include(a => a.Staff)
                .FirstOrDefault(a => a.FoodItemId == id);
        }

        public List<Order> GetAll()
        {
            return data.Orders
         .Include(a => a.User)
         .Include(a => a.FoodItem)
         .Include(a => a.Staff).ToList();
        }
    }
}
