using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Security.Claims;
using System.Xml.Linq;
using TypicalTechTools.Models;
using TypicalTools.Controllers;

namespace TypicalTechTools.Controllers
{
	public class CommentController : Controller
	{
        HtmlSanitizer sanitizer = new HtmlSanitizer();
        private readonly ProductLibraryDbContext _dbContext;
		private readonly HtmlSanitizer _sanitizer;
		
		public CommentController(ProductLibraryDbContext dbContext, HtmlSanitizer sanitizer)
		{
			_dbContext = dbContext;
			_sanitizer = sanitizer;
		}

		public ActionResult CommentList(int id)
		{
			var comments = _dbContext.Comments.Where(c => c.ProductId == id);
			return View(comments);
		}

		[Authorize(Roles = "Admin, User")]
		public ActionResult AddComment(int Id)
		{
			Comment comment = new Comment { ProductId = Id };
			return View(comment);
		}

		[HttpPost]
		[Authorize(Roles = "Admin, User")]
		public ActionResult AddComment(Comment comments)
		{
			sanitizer.AllowedTags.Clear();
			comments.CommentText = sanitizer.Sanitize(comments.CommentText);

			ModelState.Remove("Product");

			if (comments.CommentText.IsNullOrEmpty())
			{
                //return BadRequest("Caution: This action is not permitted. Invalid Comments!");
                ViewBag.CommentsError = "Caution: This action is not permitted. Invalid comments. Please re-enter correct data!";
                return View(comments);
            }

            if (ModelState.IsValid == false)
            {
                return View(comments);
            }

            comments.CreatedDate = DateTime.Now;

			if (comments.CommentText == "")
			{
				return View(comments);
			}

			string currentSessionId = HttpContext.Session.Id;
			comments.CreatedSession = currentSessionId;
            _dbContext.Comments.Add(comments);
            _dbContext.SaveChanges();


			// ProductCode to ProductID changelog, item 1: We have already added the comment to the Database.
			// The previous code stored the comments.ProductCode.  ProductCode no longer exists in comments,
			// so we are now storing productID.
			HttpContext.Session.SetString("Comment", comments.ProductId.ToString());
			return RedirectToAction("CommentList", "Comment", new { id = comments.ProductId});
		}

		[Authorize(Roles ="Admin, User")]
		public ActionResult EditComment(int Id)
		{
			var comment = _dbContext.Comments.Where(c => c.CommentId == Id).FirstOrDefault<Comment>();
			return View(comment);
		}

		[HttpPost]
		//[Authorize(Roles = "Admin")]
		public ActionResult EditComment(Comment comments)
		{
			sanitizer.AllowedTags.Clear();
            comments.CommentText = sanitizer.Sanitize(comments.CommentText);

            ModelState.Remove("Product");

			if (comments.CommentText.IsNullOrEmpty())
			{
                //return BadRequest("Caution: This action is not permitted. Invalid Comments!");
                ViewBag.CommentsError = "Caution: This action is not permitted. Invalid comments. Please re-enter correct data!";
                return View(comments);
            }

			if (ModelState.IsValid == false)
			{
				return View(comments);
			}

			if (comments == null)
			{
				ViewBag.CommentsError = "There are missing data here!";
				return RedirectToAction("EditComment", "Comment");
			}

			if (comments.CommentText == "")
			{
				ViewBag.CommentsError = "There are no data entered here. Please make sure to check and re-enter your comments!";
				return View(comments);
			}

			// Just in case a user types in a url directly
			// that is, they type in Comment/EditComment/1 in the URL bit of the browser
			// you want some extra checking here to make sure that comments.currentSessionID is equal to httpContext.Session.Id
			if (comments.CreatedSession == HttpContext.Session.Id)
			{
				return RedirectToAction("EditComment", "Comment");
			}

			string userStatus = HttpContext.Session.GetString("Authenticated");
			bool isAdmin = !String.IsNullOrWhiteSpace(userStatus) && userStatus.Equals("True");

            comments.CreatedDate = DateTime.Now;
            _dbContext.Comments.Update(comments);
			_dbContext.SaveChanges();

			return RedirectToAction("CommentList", "Comment", new {id = comments.ProductId});
		}

		//[Authorize(Roles = "Admin")]
		[HttpGet]
		public ActionResult DeleteComment(int Id)
		{
			var comment = _dbContext.Comments.Where(c => c.CommentId == Id).FirstOrDefault();
			return View(comment);
		}


		//[Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult DeleteComment(Comment comment)
		{
			if (comment == null)
			{
				return RedirectToAction("CommentList", "Comment");
			}

			string userStatus = HttpContext.Session.GetString("Authenticated");
			bool isAdmin = !String.IsNullOrWhiteSpace(userStatus) && userStatus.Equals("True");

			_dbContext.Comments.Remove(comment);
			_dbContext.SaveChanges();

			return RedirectToAction("CommentList", "Comment", new { id = comment.ProductId });
		}
	}
}
