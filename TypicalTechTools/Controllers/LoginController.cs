using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TypicalTechTools.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Ganss.Xss;
using Microsoft.IdentityModel.Tokens;

namespace TypicalTechTools.Controllers
{
	public class LoginController : Controller
	{
        HtmlSanitizer sanitizer = new HtmlSanitizer();
        private readonly ProductLibraryDbContext _dbContext;
        private readonly HtmlSanitizer _sanitizer;

		public LoginController(ProductLibraryDbContext dbContext, HtmlSanitizer sanitizer)
		{
			_dbContext = dbContext;
            _sanitizer = sanitizer;
		}

		public IActionResult Index()
		{
			return View();
		}

        /// <summary>
        /// Handles the user login process and redirects to the specified URL after login.
        /// </summary>
        /// <param name="returnURL">The URL to return to after a successful login. If not specified or invalid, defaults to "/Product".</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> that renders the login view with the return URL information passed to the view.
        /// </returns>
        /// <remarks>
        /// The method initializes a <see cref="LoginUser_DTO"/> with the provided <paramref name="returnURL"/>.
        /// If the <paramref name="returnURL"/> is empty or consists only of whitespace, it defaults to "/Product".
        /// The <paramref name="returnURL"/> is then passed to the view to be used post-login.
        /// </remarks>
        public IActionResult Login([FromQuery] string returnURL)
		{
            //Pass the returnURL into the LoginDTO
            LoginUser_DTO user = new LoginUser_DTO()
            {
                //Check the login URL is not empty before passing it over.
                //If it is, change it to '/Home'
                ReturnURL = String.IsNullOrWhiteSpace(returnURL) ? "/Product" : returnURL
            };
			//if (user.ReturnURL=="/") { user.ReturnURL= "/Product"; }
            return View(user);
            //return RedirectToAction(user.ReturnURL);
        }

        /// <summary>
        /// Handles user login requests by validating and authenticating the provided login credentials.
        /// </summary>
        /// <param name="user">
        /// An instance of <see cref="LoginUser_DTO"/> containing the user's login credentials.
        /// The <paramref name="user"/> object includes the username, password, and the return URL.
        /// </param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> that either re-renders the login view with error messages or redirects to the specified URL upon 
        /// successful authentication.
        /// </returns>
        /// <remarks>
        /// <para>This method performs several steps to authenticate the user:</para>
        /// <list type="bullet">
        /// <item>Sanitizes the username and password to prevent injection attacks.</item>
        /// <item>Checks for empty or invalid usernames and provides appropriate feedback.</item>
        /// <item>Validates the model state and checks credentials against the database.</item>
        /// <item>Creates claims and sets authentication properties for the user session.</item>
        /// <item>Redirects the user to the specified return URL upon successful login.</item>
        /// </list>
        /// </remarks>
        /// <exception cref="ArgumentException">Thrown if the username is sanitized to an empty string.</exception>
        /// <exception cref="UnauthorizedAccessException">Thrown if the username or password is incorrect.</exception>
        [HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Login(LoginUser_DTO user)
		{
            sanitizer.AllowedTags.Clear();
            user.UserName = sanitizer.Sanitize(user.UserName);
			user.Password = sanitizer.Sanitize(user.Password);
            //Add sanitization for password as well = Sir Steven says anything that they can type in in the form.

            // if the sanitiser turns username into a blank, make sure to exit
            //if (user.UserName.IsNullOrEmpty())
            if (string.IsNullOrWhiteSpace(user.UserName))
            {
                //return BadRequest("Caution: This action is not permitted. Invalid User Name");
                //Create message and return if not matching.
                ViewBag.LoginError = "Caution: This action is not permitted. Invalid User Name";
                return View(user);
            }

            if (ModelState.IsValid == false)
            {
                return View(user);
            }

            //var account = _dbContext.AdminUsers.Where(a => a.UserName == user.UserName).FirstOrDefault();
            var account = _dbContext.AdminUsers.FirstOrDefault(a => a.UserName == user.UserName);
            if (account == null)
			{
				ViewBag.LoginError = "Username or Password incorrect";
				return View(user);
			}

			if (BCrypt.Net.BCrypt.EnhancedVerify(user.Password, account.PasswordHash) == false)
			{
				ViewBag.LoginError = "Username or Password incorrect";
				return View(user);
			}

            //Create a list of claims associated with the logged in user. These will normally be taken from their user profile.
            var claims = new List<Claim>
		    { 
				//Add the claim details for the user.
				new Claim(ClaimTypes.Name, account.UserName),
				new Claim(ClaimTypes.Role, account.Role),
				new Claim("Department", "Manager")
			};				

            //Set any additional properties for this user's login.
            var userProperties = new AuthenticationProperties
            {
				//Sets whether the cliding expiry is allowed for this user. Default is true.
				AllowRefresh = true,
				//Whether the login is persistent across all requests.
				IsPersistent = true,
            };

            //Creates a user identity which will be used for the authentication system.
            var claimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            //Signs in the user using the previously setup details.
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                                     new ClaimsPrincipal(claimIdentity),
                                     userProperties);
            HttpContext.Session.SetInt32("ID", account.Id);

			return Redirect(user.ReturnURL);
        }

        /// <summary>
        /// Handles the log off (sign out) process for the currently authenticated user.
        /// </summary>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> that redirects to the "Index" action of the "Product" controller.
        /// </returns>
        /// <remarks>
        /// <para>This method performs the following steps to log off the user:</para>
        /// <list type="bullet">
        /// <item>Signs out the current user from the authentication system, effectively ending the user's session.</item>
        /// <item>Redirects the user to the "Product" page after successful sign-out.</item>
        /// </list>
        /// <para>Note that after logging off, any user-specific data in the session is cleared and the user will need to log in again 
        /// to access restricted areas.</para>
        /// </remarks>
        public IActionResult LogOff()
		{
            HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Product");
		}

        /// <summary>
        /// Renders the view for creating a new user.
        /// </summary>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> that displays the user creation view.
        /// </returns>
        /// <remarks>
        /// <para>This method is typically called to present a form to the user for inputting details required to create a new user account.</para>
        /// <para>No data is processed or submitted in this method; it solely returns the view for user creation.</para>
        /// <para>The actual user creation logic, such as form submission handling and data validation, would be handled in a separate method that processes the form data.</para>
        /// </remarks>
        public IActionResult CreateUser()
        {
            return View();
        }

        /// <summary>
        /// Handles the creation of a new user account by processing and validating the input data.
        /// </summary>
        /// <param name="user">
        /// An instance of <see cref="CreateUser_DTO"/> containing the user's details such as username, password, and password confirmation.
        /// </param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> that either re-renders the user creation view with error messages or redirects to the login page
        /// upon successful user creation.
        /// </returns>
        /// <remarks>
        /// <para>This method performs several steps to ensure the secure and valid creation of a new user:</para>
        /// <list type="bullet">
        /// <item>Sanitizes the input fields to remove any potentially harmful tags or scripts.</item>
        /// <item>Validates the model state and checks for any validation errors.</item>
        /// <item>Ensures that the username is not empty after sanitization and that the password matches the password confirmation.</item>
        /// <item>Checks if the username is already in use and provides an appropriate error message if it is.</item>
        /// <item>Creates a new <see cref="AdminUser"/> instance, hashes the password using BCrypt, and saves the new user to the database.</item>
        /// <item>Redirects to the login page upon successful user creation.</item>
        /// </list>
        /// <para>If there are validation errors or issues with the input data, the method sets appropriate error messages and returns the user 
        /// creation view.</para>
        /// </remarks>
        [HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult CreateUser(CreateUser_DTO user)
		{
			ModelState.Remove("ReturnUrl");
			// This make sure that any tags in the input will be cleared out before going to the next step.
            sanitizer.AllowedTags.Clear();

            user.UserName = sanitizer.Sanitize(user.UserName);
			user.Password = sanitizer.Sanitize(user.Password);
			user.PasswordConfirmation = sanitizer.Sanitize(user.PasswordConfirmation);

			// if the sanitiser turns username into a blank, make sure to exit
			//if (user.UserName.IsNullOrEmpty())
			if (string.IsNullOrWhiteSpace(user.UserName))
            {
                //return BadRequest("Caution: This action is not permitted. Invalid User Name");
                //Create message and return if not matching.
                ViewBag.CreateUserError = "Caution: This action is not permitted. Invalid User Name";
                return View(user);
            }
			
            if(ModelState.IsValid == false)
            {
                return View(user);
            }

            //Check that the username and confirmation are the same.
            if (user.Password.Equals(user.PasswordConfirmation) == false)
			{
				//Create message and return if not matching.
				ViewBag.CreateUserError = "Caution: Password and Password Confirmation do not match.";
				return View(user);
			}

			//Check if the username is already taken.
			if (_dbContext.AdminUsers.Any(a => a.UserName == user.UserName))
			{
				//Create message and return it is taken.
				ViewBag.CreateUserError = "Caution: Username already exists.";
				return View(user);
			}

			//Create new admin user object and fill it out using BCrypt.
			AdminUser newUser = new AdminUser
			{
				UserName = user.UserName,
				PasswordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(user.Password),
				Role = "User"
			};

			//Add the new user to the database and save it.
			_dbContext.Add(newUser);
			_dbContext.SaveChanges();

			return RedirectToAction("Login", "Login");
		}

        /// <summary>
        /// Renders the view indicating that access to a resource or page is denied.
        /// </summary>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> that displays the access denied view.
        /// </returns>
        /// <remarks>
        /// <para>This method is called when a user attempts to access a resource or page for which they do not have the necessary permissions.</para>
        /// <para>Typically, this is used to inform users that they are not authorized to view the requested content, and it is often linked to an access control mechanism.</para>
        /// <para>No parameters are required for this method as it simply returns a view informing the user of the access denial.</para>
        /// </remarks>
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
