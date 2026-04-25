using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;

namespace Canteen.Models
{
    public class FoodVM
    {
        public int FoodItemId { get; set; }
        [Required]
        public string FoodName { get; set; }
        [Range(1, int.MaxValue)]
        public int Price { get; set; }

        public string Category { get; set; }
        public int UserId {  get; set; }
        public List<User>users { get; set; }=new List<User>();
    }
}
