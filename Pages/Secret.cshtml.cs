using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

[Authorize]
public class SecretModel : PageModel
{
    public void OnGet()
    {
    }
}