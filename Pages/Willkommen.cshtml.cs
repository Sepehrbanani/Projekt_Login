using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class WillkommenModel : PageModel
{
    public void OnGet()
    {
        ViewData["Nachricht"] = "Willkommen auf meiner Seite!";
        ViewData["Title"] = "Willkommen";
    }
}