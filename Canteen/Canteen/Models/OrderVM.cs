namespace Canteen.Models
{
    public class OrderVM
    {
        public int OrderId { get; set; }
     
        public DateTime OrderDateTime { get; set; }
        public int TotalPrice { get; set; }
        public string ?Status { get; set; }
        public int StaffId { get; set; }
        public int FoodItemId { get; set; }
        public int UserId { get; set; }

        public List<Staff> staff {  get; set; }=new List<Staff>();
        public List<FoodItem> food { get; set; } =new List<FoodItem>();
        public List<User> user {  get; set; }= new List<User>();

    }
}
