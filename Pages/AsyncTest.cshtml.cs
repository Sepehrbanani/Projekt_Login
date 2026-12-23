using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class AsyncTestModel : PageModel
{
    public string Nachricht { get; private set; } = "";

    public async Task OnGetAsync()
    {
        await Task.Delay(2000);

        Nachricht = "Die asynchrone Operation ist abgeschlossen!";
    }
}