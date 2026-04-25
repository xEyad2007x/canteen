using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.Models
{
    public class FoodItem
    {
        public int FoodItemId {  get; set; }
        [Required]
        public string FoodName { get; set; }
        [Range(1,int.MaxValue)]
        public int Price {  get; set; }

        public string Category {  get; set; }

        //FK
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public List<Order> orderr {  get; set; }=new List<Order>();
    }
}
