using System.Runtime.CompilerServices;
using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.AspNetCore.Mvc;

namespace Canteen.Controllers
{
    public class StaffController : Controller
    {
        private readonly Istaff data;
        private readonly IUser userdata;

        public StaffController(Istaff data, IUser userdata)
        {
            this.data = data;
            this.userdata = userdata;
        }

        public IActionResult Index()
        {
           var u= data.GetAll();
            return View(u);
        }
        public IActionResult Create()
        {


            var i = new StaffVm
            {

                users=userdata.GetAll(),

            };
            return View(i);

        }
        public IActionResult Details(int id) 
        {
        
            var u= data.Get(id);
            if (u == null) { return NotFound(); }

            return View(u);
        
        }
        [HttpPost]
        public IActionResult Create(StaffVm model) 
        {

            var vm = new Staff
            {

                StaffId = model.StaffId,
                StaffName = model.StaffName,
                JopTitle = model.JopTitle,
                phone=model.phone,
                Status = model.Status,
                UserId=model.UserId,
            };

            data.Add(vm);

            model.users = userdata.GetAll();

            return RedirectToAction("Index");
        }

    }
}
