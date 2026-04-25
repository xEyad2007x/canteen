using System.ComponentModel.DataAnnotations;

namespace Canteen.Models
{
    public class StaffVm
    {
        public int StaffId { get; set; }
        [Required]
        public string StaffName { get; set; }
        [Required]
        public string JopTitle { get; set; }
        [Required]
        [Range(10, int.MaxValue)]
        public string phone { get; set; }
        public string Status { get; set; }

        public int UserId {  get; set; }

        public List<User>users { get; set; }=new List<User>();
    }
}
