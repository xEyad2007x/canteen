using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Canteen.Models
{
    public class User
    {
        public int UserId {  get; set; }
        [Required]
        public string UserName { get; set; }
        [EmailAddress]
        public string Email {  get; set; }

        [Required]
        [Range(8,int.MaxValue)]
        public string Password { get; set; }
        [Required]
        [Range(10,int.MaxValue)]
        public string phone {  get; set; }
        public string Role {  get; set; }

        public List<Staff> Staffs { get; set; }=new List<Staff>();
        public List<FoodItem> FoodItems { get; set; } =new List<FoodItem>();
        public List<Order>orders { get; set; } = new List<Order>();



    }
}
