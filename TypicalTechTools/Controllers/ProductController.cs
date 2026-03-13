using TypicalTechTools.DataAccess;
using TypicalTechTools.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.Design;
using Ganss.Xss;
using MongoDB.Driver;
using Microsoft.IdentityModel.Tokens;

namespace TypicalTools.Controllers
{
    public class ProductController : Controller
    {
        HtmlSanitizer sanitizer = new HtmlSanitizer();
        private readonly ProductLibraryDbContext _dbContext;
        private readonly HtmlSanitizer _sanitizer;

        public ProductController(ProductLibraryDbContext dbContext, HtmlSanitizer sanitizer)
        {
            _dbContext = dbContext;
            _sanitizer = sanitizer;
        }

        // Show all products
        public IActionResult Index()
        {
            var products = _dbContext.Products.AsEnumerable();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create(int Id)
        {
			var product = _dbContext.Products.Where(p => p.ProductCode == Id).FirstOrDefault();
			return View(product);
		}

        // Receive and handle the newly created product data
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Product product)
        {
            sanitizer.AllowedTags.Clear();
            product.ProductName = sanitizer.Sanitize(product.ProductName);
            product.ProductDescription = sanitizer.Sanitize(product.ProductDescription);

            if (product.ProductName.IsNullOrEmpty())
            {
                //return BadRequest("Caution: This action is not permitted. Invalid Product Name!");
                ViewBag.CreateProductError = "Caution: This action is not permitted. Invalid data. Please re-enter correct data!";
                return View(product);
            }
            if (product.ProductDescription.IsNullOrEmpty())
            {
                //return BadRequest("Caution: This action is not permitted. Invalid Product Description!");
                ViewBag.CreateProductError = "Caution: This action is not permitted. Invalid data. Please re-enter correct data!";
                return View(product);
            }

            if (ModelState.IsValid == false)
            {
                return View(product);
            }

            product.DateCreated = DateTime.Now;

            if (product.ProductName == "")
            {
                return View(product);
            }

            _dbContext.Products.Add(product);
            _dbContext.SaveChanges();

            // A session id is only set once a value has been added!
            // adding a value here to ensure the session is created
            HttpContext.Session.SetString("ProductName", product.ProductName);
            HttpContext.Session.SetString("ProductPrice", product.ProductPrice.ToString());
            HttpContext.Session.SetString("ProductDescription", product.ProductDescription);

            return RedirectToAction("Index", "Product");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult UpdateItem(int id)
        {
            var product = _dbContext.Products.Where(p => p.Id == id).FirstOrDefault();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult UpdateItem(Product product)
        {
            sanitizer.AllowedTags.Clear();
            product.ProductName = sanitizer.Sanitize(product.ProductName);
            product.ProductDescription = sanitizer.Sanitize(product.ProductDescription);

            if (product.ProductName.IsNullOrEmpty())
            {
                //return BadRequest("Caution: This action is not permitted. Invalid Product Name!");
                ViewBag.UpdateProductError = "Caution: This action is not permitted. Invalid data. Please re-enter correct data!";
                return View(product);
            }
            if (product.ProductDescription.IsNullOrEmpty())
            {
                //return BadRequest("Caution: This action is not permitted. Invalid Product Description!");
                ViewBag.UpdateProductError = "Caution: This action is not permitted. Invalid data. Please re-enter correct data!";
                return View(product);
            }

            if (ModelState.IsValid == false)
            {
                return View(product);
            }

            if (product.ProductName == null || product.ProductDescription == null)
            {
                ViewBag.UpdateProductError = "There are missing data here";
                return RedirectToAction("Index", "Product");
            }

            if (product.ProductName == "" || product.ProductDescription == "")
            {
                ViewBag.UpdateProductError = "There are no data entered here. Please check again and then re-enter your data!";
                return View(product);
            }

            // Check if the admin is logged in
            string authStatus = HttpContext.Session.GetString("Authenticated");
            bool isAdmin = !String.IsNullOrWhiteSpace(authStatus) && authStatus.Equals("True");

            product.DateCreated = DateTime.Now;
            _dbContext.Update(product);
            _dbContext.SaveChanges();

            return RedirectToAction("Index", "Product", new { id = product.Id });
        }

        public IActionResult Description(int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            var product = _dbContext.Products.Where(p => p.Id == id).FirstOrDefault();

            if (product == null)
            {
                return BadRequest();
            }
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult RemoveItem(int Id)
        {
            var product = _dbContext.Products.Where(p => p.Id == Id).FirstOrDefault();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult RemoveItem(Product product)
        {
            if (product == null)
            {
                return RedirectToAction("Index", "Product");
            }

            // Check if the admin is logged in
            string authStatus = HttpContext.Session.GetString("Authenticated");
            bool isAdmin = !String.IsNullOrWhiteSpace(authStatus) && authStatus.Equals("True");

            _dbContext.Remove(product);
            _dbContext.SaveChanges();

            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public IActionResult ShowSearchResults(int id)
        {
            // Assuming you want to fetch a specific product by its ID
            var product = _dbContext.Products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        [HttpPost]
        public IActionResult ShowSearchResults(string searchPhrase)
        {
            searchPhrase = sanitizer.Sanitize(searchPhrase);

            string search = string.IsNullOrWhiteSpace(searchPhrase) ? "" : searchPhrase;
            HttpContext.Session.SetString("LastProductSearch", search);

            // Constructing a parameterized query to avoid SQL injection
            string query = "SELECT * FROM Products " +
                           "WHERE ProductCode LIKE @Search " +
                           "OR ProductName LIKE @Search " +
                           "OR ProductDescription LIKE @Search";

            var parameters = new SqlParameter("Search", $"%{search}%");
            var products = _dbContext.Products.FromSqlRaw(query, parameters).ToList();

            return View(products);
        }

        public IActionResult ShowSearchForm()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

    }
}
