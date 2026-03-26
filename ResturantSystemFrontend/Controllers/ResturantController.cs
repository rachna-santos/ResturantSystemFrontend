using Microsoft.AspNetCore.Mvc;
using ResturantSystemFrontend.Model;
using ResturantSystemFrontend.Models;
using ResturantSystemFrontend.Repository;

namespace ResturantSystemFrontend.Controllers
{
    public class ResturantController : Controller
    {
        private readonly IResturant _resturant;
        public ResturantController(IResturant resturant)
        {
             _resturant = resturant;
        }
        public IActionResult Index()
        {
            var id = HttpContext.Session.GetString("Id");

            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Login", "Resturant");
            }

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(RegisterModel model)
        {
            
                var result = await _resturant.User(model);
                if (result)
                {
                    return RedirectToAction("Login","Resturant");
                }

                ModelState.AddModelError(string.Empty, "User registration failed.");
            
                return View();
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            var loginResult = await _resturant.Login(model);

            if (loginResult != null)
            {
                // ✅ Token aur UserId session me store
                HttpContext.Session.SetString("JWToken", loginResult.Token);
                HttpContext.Session.SetString("Id", loginResult.Id);
                HttpContext.Session.SetString("Name", loginResult.Name);
                HttpContext.Session.SetString("Role", loginResult.Role);


                return RedirectToAction("Index", "Resturant");
            }

            ModelState.AddModelError("", "Invalid credentials");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MenuList()
        {
            var menuItems = await _resturant.MenuList();
            ViewBag.MenuItems = menuItems;
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateMenu()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateMenu(MenuItems model)
        {

            var result = await _resturant.CreateMenu(model);
            if (result)
            {
                return RedirectToAction("MenuList", "Resturant");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Editmenu(int id)
        {
            var getmenu = await _resturant.GetMenu(id);
            return View(getmenu);
        }

        [HttpPost]
        public async Task<IActionResult> Editmenu(MenuItemsTDO model)
        {
            var result = await _resturant.UpdateMenu(model);
            return RedirectToAction("MenuList","Resturant");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var getmenu = await _resturant.Deletemenu(id);
            return RedirectToAction("MenuList","Resturant");
        }
        [HttpGet]
        public async Task<IActionResult> ListTable()
        {
            var list = await _resturant.List();
            ViewBag.List = list;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateTable()
        {  
             return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTable(AddTables model)
        {
            await _resturant.Createtable(model);
            return RedirectToAction("ListTable", "Resturant");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var gettable = await _resturant.Edittableid(id);
            return View(gettable);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(tableTDO model)
        {
             await _resturant.EditTable(model);
            return RedirectToAction("ListTable", "Resturant");

        }

        [HttpPost]
        public async Task<IActionResult> DeleteTable(int id)
        {
            await _resturant.Deletetable(id);
            return RedirectToAction("ListTable", "Resturant");
        }

        [HttpGet]
        public async Task<IActionResult> CheckAvailability()
        {
            var data = await _resturant.CheckAvailability();
            ViewBag.data = data;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> OrderView()
        {
            var data = await _resturant.Orderview();
            ViewBag.data = data;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CompleteStatus(int id)
        {
            await _resturant.CompleteStatus(id);
            return RedirectToAction("OrderView", "Resturant");
        }

        [HttpPost]
        public async Task<IActionResult> CancelStatus(int id)
        {
            await _resturant.CancelStatus(id);
            return RedirectToAction("OrderView", "Resturant");

        }

        [HttpGet]
        public async Task<IActionResult> OrderPlace()
        {
            var orderdata = await _resturant.Orderview();
            ViewBag.orderdata = orderdata;
            var menuitems = await _resturant.MenuList();
            ViewBag.menuitems = menuitems;

            var price = menuitems.FirstOrDefault()?.Price;

            ViewBag.price = price;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OrderPlace(OrderItems model)
        {
            var data = await _resturant.AddOrderItems(model);
            return RedirectToAction("OrderView", "Resturant");

        }
    }

}


