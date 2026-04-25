using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.AspNetCore.Mvc;

namespace Canteen.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly Ifood data;
        private readonly IUser userdata;

        public FoodItemController(Ifood data,IUser user)
        {
            this.data = data;
            this.userdata = user;
        }

        public IActionResult Index()
        {
            var i = data.GetAll();
            return View(i);
        }
        public IActionResult Details(int id) 
        {

            var i = data.Get(id);
            if (i == null) { return NotFound(); }
            return View(i);
        
        }
        public IActionResult Create() 
        {

            var i = new FoodVM
            {
                users=userdata.GetAll(),
            };
            return View(i);
        }
        [HttpPost]
        public IActionResult Create(FoodVM model) 
        {

            var i = new FoodItem
            {

                FoodName=model.FoodName,
                Price=model.Price,
                Category=model.Category,
                UserId=model.UserId,

            };
            data.Add(i);

            model.users = userdata.GetAll();

            return RedirectToAction("Index");



        }
    }
}
