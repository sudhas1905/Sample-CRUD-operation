using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplicationCred.AddDbcontext;
using WebApplicationCred.Models;

namespace WebApplicationCred.Controllers
{
    public class HomeController : Controller
    {
        private readonly Addcontext _details;

        public HomeController(Addcontext details)
        {
             _details = details;
        }

        public IActionResult Adding()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Adding(Setfield setfields)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            try
            {
                _details.Details_table.Add(setfields);
                _details.SaveChanges();
                TempData["msg"] = "Adding successfully";
                return RedirectToAction("Adding");
            }
            catch (Exception)
            {
                TempData["msg"] = "Doesn't Add";
                return View();
            }
        }
        [HttpGet]
        public IActionResult Details()
        {
            var display = _details.Details_table.ToList();
            TempData["msg"] = "Edit Successfully";
            return View(display);
        }

        public IActionResult Toedit(int Id)
        {
            var Edit = _details.Details_table.Find(Id);
            return View(Edit);
        }
        [HttpPost]
        public IActionResult Toedit(Setfield setfield)
        {
            if (!ModelState.IsValid)
            { return View(); }
            try
            {
                _details.Details_table.Update(setfield);
                _details.SaveChanges();
                TempData["msg"] = "Edit Successfully";
                return RedirectToAction("Details");
            }

            catch (Exception)
            {
                TempData["msg"] = "Doesn't Edit the Details";
                return View();
            }
        }
        public IActionResult Deleted(int Id)
        {
            
            var delete = _details.Details_table.Find(Id);
            return View(delete);
        }



        [HttpPost]
        public IActionResult ConformDelete(int Id)   
        {
            try
            {
                var delete = _details.Details_table.Find(Id);
               
                if (delete == null)
                {
                    return NotFound("No Details for our page");
                }
                _details.Details_table.Remove(delete);

                _details.SaveChanges();

                TempData["msg"] = "Delete succesed";
            }
            catch (Exception)
            {
                TempData["msg"] = "Delete Failed";
            }
            return RedirectToAction("Details");

        }

      

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
