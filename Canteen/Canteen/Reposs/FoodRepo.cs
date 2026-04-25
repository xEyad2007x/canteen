using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Reposs
{
    public class FoodRepo:Ifood
    {
        public readonly Context data;

        public FoodRepo(Context data)
        {
            this.data = data;
        }

        public void Add(FoodItem s)
        {
           data.FoodItems.Add(s);
            data.SaveChanges();
        }

        public FoodItem Get(int id)
        {
         return data.FoodItems
                .Include(a => a.User)
                .FirstOrDefault(a => a.FoodItemId == id);
        }
        public List<FoodItem> GetAll()
        {
            return data.FoodItems
                .Include(a => a.User)
                .ToList();
        }
    }
}
