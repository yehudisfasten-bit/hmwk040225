using System.Diagnostics;
using hmwk040225.data;
using hmwk040225.web.Models;
using Microsoft.AspNetCore.Mvc;

namespace hmwk040225.web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString =
            "Data Source=.\\sqlexpress;Initial Catalog=People;Integrated Security=True;TrustServerCertificate=true;";

        public IActionResult Index()
        {
            PersonManager pm = new PersonManager(_connectionString);
            var pvm = new PeopleViewModel();
            pvm.People = pm.GetPeople();
            if (TempData["message"] != null)
            {
                pvm.Message = (string)TempData["message"];
            }
            return View(pvm);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(List<Person> people)
        {
            PersonManager pm = new PersonManager(_connectionString);
            pm.AddPeople(people);
            TempData["message"] = "People added successfully!";
            return Redirect("/home/index");
        }
        [HttpPost]
        public IActionResult DeleteAll(List<int> ids)
        {
            PersonManager pm = new PersonManager(_connectionString);
            pm.DeletePeople(ids);
            return Redirect("/home/index");
        }
    }
}
