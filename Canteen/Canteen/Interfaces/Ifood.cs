using Canteen.Models;

namespace Canteen.Interfaces
{
    public interface Ifood
    {
        void Add(FoodItem s);
        List<FoodItem> GetAll();
        FoodItem Get(int id);
    }
}
