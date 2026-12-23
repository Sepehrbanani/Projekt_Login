using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class BegruessungModel : PageModel
{
    public string Nachricht { get; private set; } = "";

    public void OnGet()
    {
        Nachricht = "Willkommen auf meiner Seite!";
    }
}