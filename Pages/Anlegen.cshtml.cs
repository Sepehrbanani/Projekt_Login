using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class AnlegenModel : PageModel
{
    public IActionResult OnPost(string name)
    {
        // Hier würden die Daten gespeichert werden.

        TempData["Meldung"] = "Datensatz '" + name + "' wurde angelegt!";

        return RedirectToPage("/Index");
    }
}