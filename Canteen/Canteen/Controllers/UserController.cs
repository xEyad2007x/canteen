using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.AspNetCore.Mvc;

namespace Canteen.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser data;

        public UserController(IUser data)
        {
            this.data=data;
        }

        public IActionResult Index(string  searchname)
        {
            var o = data.GetAll();
            var user = data.search(searchname);
            return View("Index",user);
        }
        public IActionResult Create() {return View();}
        [HttpPost]
        public IActionResult Create(User user)
        {
            data.Add(user);
            return RedirectToAction("Index");
        
        }
    }
}
