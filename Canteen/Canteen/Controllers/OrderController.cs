using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.AspNetCore.Mvc;

namespace Canteen.Controllers
{
    public class OrderController : Controller
    {
        private readonly Ifood fooddata;
        private readonly IUser userdata;
        private readonly IOrder orderdata;
        private readonly Istaff staffdata;

        public OrderController(Ifood fooddata, IUser userdata, IOrder orderdata, Istaff staffdata)
        {
            this.fooddata = fooddata;
            this.userdata = userdata;
            this.orderdata = orderdata;
            this.staffdata = staffdata;
        }

        public IActionResult Index()
        {
            var i = orderdata.GetAll();
            return View(i);
        }
        public IActionResult Details(int id) 
        {

            var i = orderdata.Get(id);
            if (i == null) { return NotFound(); }
            return View(i);
        
        }
        public IActionResult Create()
        {

            var vm = new OrderVM
            {
                user=userdata.GetAll(),
                food=fooddata.GetAll(),
                staff=staffdata.GetAll(),
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Create(OrderVM model)
        {

       

            var m = new Order
            {
                OrderDateTime = model.OrderDateTime,
                FoodItemId = model.FoodItemId,
                UserId = model.UserId,
                TotalPrice = model.TotalPrice,
                StaffId = model.StaffId,
                Status=model.Status,
            };

      
            orderdata.Add(m);

            model.user = userdata.GetAll();
            model.food = fooddata.GetAll();
            model.staff = staffdata.GetAll();

            return RedirectToAction("Index");

        }
    }
}
