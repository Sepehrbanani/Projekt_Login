using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class AvatarPageModel : PageModel
{
    public string? AvatarPfad { get; set; }

    public void OnGet(string? datei)
    {
        if (string.IsNullOrEmpty(datei))
        {
            return;
        }

        string endung = Path.GetExtension(datei).ToLowerInvariant();
        string name = Path.GetFileNameWithoutExtension(datei);

        string[] erlaubteEndungen = { ".jpg", ".jpeg", ".png" };

        if (Guid.TryParseExact(name, "D", out _) &&
            erlaubteEndungen.Contains(endung))
        {
            AvatarPfad = "/upload/avatars/" + name + endung;
        }
    }
}