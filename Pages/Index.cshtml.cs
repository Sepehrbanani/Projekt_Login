using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class IndexModel : PageModel
{
    public string Nachricht { get; set; } = "";

    public void OnGet()
    {
        Nachricht = "Hallo! Diese Nachricht kommt aus C#.";
    }
}