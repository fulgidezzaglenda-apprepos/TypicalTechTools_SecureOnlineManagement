using Ganss.Xss;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TypicalTechTools.Models;
using TypicalTechTools.Services;

namespace TypicalTechTools.Controllers
{
    public class HomeController : Controller
    {
        HtmlSanitizer sanitizer = new HtmlSanitizer();
        private readonly ILogger<HomeController> _logger;
        private readonly FileUploaderService _uploader;

        public HomeController(ILogger<HomeController> logger, FileUploaderService uploader)
        {
            _logger = logger;
            _uploader = uploader;
        }

        public IActionResult Index()
        {
            //Gets the session values stored in the user session if they exist yet.
            //If not, set the variables indicated after the null coalesing operators(??) on each line.
            string name = HttpContext.Session.GetString("Name") ?? "Guest";
            int viewed = HttpContext.Session.GetInt32("Viewed") ?? -1;

            if (name.Equals("Guest") == false)
            {
                HttpContext.Session.SetInt32("Viewed", ++viewed);
            }
            return View();
        }

        public IActionResult Privacy()
        {
            //Goes to the user session and sets 2 values in it. One string and one integer.
            //Each set of data works off a key: Value principle with the first parameter being the key for the data.
            HttpContext.Session.SetString("Name", "Glenda");
            HttpContext.Session.SetInt32("Viewed", 0);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public async Task<IActionResult> ImageUpload(IFormFile file)
        {
            _uploader.SaveFile(file);
            return View("Index");
        }

        //This need to be added to tech tools for download  purpose 537 ---  Glenda  ---
        [HttpPost]
        public IActionResult DownloadFile(string fileName)
        {
            //Get the file contents from the file uploader system.
            byte[] fileData = _uploader.DownloadFile(fileName);
            //If the file didn't exist, redirect back to the home page.
            if (fileData == null)
            {
                return RedirectToAction("Index");
            }
            //Return the file to the user's browser.
            return File(fileData, "application/octet-stream", fileDownloadName: fileName);
        }
    }
}