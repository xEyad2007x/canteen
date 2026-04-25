using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Reposs
{
    public class StaffRepo : Istaff
    {
        private readonly Context data;

        public StaffRepo(Context data)
        {
            this.data = data;
        }

        public void Add(Staff s)
        {
            data.Staffs.Add(s);
            data.SaveChanges();
        }

        public Staff Get(int id)
        {
         return  data.Staffs
                .Include(a => a.User)
                .FirstOrDefault(a => a.StaffId == id);
        }

        public List<Staff> GetAll()
        {
            return data
                .Staffs
                .Include(a => a.User)
                .Where(a=>a.Status== "Available")
                .ToList();
        }
    }
}
