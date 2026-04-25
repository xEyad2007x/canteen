using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.Models
{
    public class Staff
    {
        public int StaffId {  get; set; }
        [Required]
        public string StaffName {  get; set; }
        [Required]
        public string JopTitle {  get; set; }
        [Required]
        [Range(10, int.MaxValue)]
        public string phone { get; set; }
        public string Status {  get; set; }

        //FK
        public int UserId {  get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public List<Order> orderr {  get; set; }=new List<Order>();

    }
}
