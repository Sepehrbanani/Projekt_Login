using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class CookieSpeichernModel : PageModel
{
    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        var optionen = new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax
        };

        Response.Cookies.Append("BenutzerName", "MaxMustermann", optionen);

        return Page();
    }
}