using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class CookieLesenModel : PageModel
{
    public string? BenutzerName { get; set; }

    public void OnGet()
    {
        BenutzerName = Request.Cookies["BenutzerName"];
    }
}