using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class AsyncDateiModel : PageModel
{
    public string Nachricht { get; private set; } = "";

    public async Task OnGetAsync()
    {
        string pfad = Path.Combine(
            Path.GetTempPath(),
            "projekt-login-async-test.txt"
        );

        await System.IO.File.WriteAllTextAsync(
            pfad,
            "Hallo aus einer asynchronen Dateioperation!"
        );

        Nachricht = await System.IO.File.ReadAllTextAsync(pfad);
    }
}