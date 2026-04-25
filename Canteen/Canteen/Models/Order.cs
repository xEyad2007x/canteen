using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.Models
{
    public class Order
    {
        public int OrderId {  get; set; }
        [Required]
        public DateTime OrderDateTime { get; set; }
        public int TotalPrice {  get; set; }
        public string Status {  get; set; }
        public int StaffId {  get; set; }
        [ForeignKey("StaffId")]
        public Staff Staff { get; set; }

        public int FoodItemId {  get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem FoodItem { get; set; }

        //FK
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
