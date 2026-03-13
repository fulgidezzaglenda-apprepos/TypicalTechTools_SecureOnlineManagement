using Microsoft.AspNetCore.Mvc;
using Ganss.Xss;

namespace TypicalTechTools.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThemeSettingController : Controller
    {
        //HtmlSanitizer sanitizer = new HtmlSanitizer();
        //newPost.PostDetails = sanitizer.Sanitize(post.PostText);

        [HttpPost("SetTheme")]
        public async Task<IActionResult> SetTheme([FromBody] ThemeSettings setting)
        {
            HttpContext.Session.SetString("Theme", setting.Theme);
            return Ok();
        }

        public class ThemeSettings
        {
            public string Theme { get; set; }
        }
    }
}
