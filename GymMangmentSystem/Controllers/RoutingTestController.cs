using Microsoft.AspNetCore.Mvc;
using GymMangmentSystem.Models;

namespace GymMangmentSystem.Controllers
{
    public class RoutingTestController : Controller
    {
        // these two lines do the same thing
        //[HttpGet("Test/{id}/{otherid}")] 
        //public IActionResult search(int id, int Otherid)
        //{
        //    return Content($"id={id}, Otherid={Otherid}");
        //}

        //public IActionResult search(ProductFilter product) // i used object from Product filter class to implement model binding
        //{
        //    return Content($"Id={product.Id}, Name={product.Name}, Description={product.Description}");
        //}

        public IActionResult Index()
        {
            return Content("Index is working");
        }

        [HttpGet("Test/id")] // it is Case insensitive if we Put ID instead of id will work successfully
                             // if we put Member ID as example parameter won't be sent as argument and we will get default value (0)
        public IActionResult GetMemberById(int id)
        {
            return Content($"Id = {id}");
        }

        public IActionResult Search(ProductFilter product)
        {
            return Content($"Id={product.Id}, Name={product.Name}, Description={product.Description}");
        }
    }
}