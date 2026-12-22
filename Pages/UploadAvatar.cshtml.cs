using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Projekt_Login.Pages;

public class UploadAvatarModel : PageModel
{
    private readonly IWebHostEnvironment _env;

    public UploadAvatarModel(IWebHostEnvironment env)
    {
        _env = env;
    }
    [BindProperty]
    public IFormFile? AvatarFile { get; set; }
    public void OnGet()
    {
    }
    public async Task<IActionResult> OnPost()
    {
        if (AvatarFile == null || AvatarFile.Length == 0)
        {
            return Page();
        }
        if (AvatarFile.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError(
                "AvatarFile",
                "Die Datei darf maximal 2 MB groß sein."
            );

            return Page();
        }
        string endung = Path.GetExtension(AvatarFile.FileName).ToLowerInvariant();

        string[] erlaubteEndungen = { ".jpg", ".jpeg", ".png" };

        if (!erlaubteEndungen.Contains(endung))
        {
            return Page();
        }
        if (!HatBildSignatur(AvatarFile))
        {
            return Page();
        }
        System.Console.WriteLine("Wir sind hier!");
        System.Console.WriteLine($"Dateiname: {AvatarFile?.FileName}");
        string fileName = Guid.NewGuid().ToString() + endung;

        string uploadFolder = Path.Combine(_env.WebRootPath, "upload", "avatars");

        Directory.CreateDirectory(uploadFolder);

        string filePath = Path.Combine(uploadFolder, fileName);
        System.Console.WriteLine($"Dateiname: {filePath}");
        using var stream = new FileStream(filePath, FileMode.Create);
        await AvatarFile.CopyToAsync(stream);
        return RedirectToPage("AvatarPage", new { datei = fileName });
    }
    private static bool HatBildSignatur(IFormFile datei)
    {
        byte[] kopf = new byte[4];

        using var stream = datei.OpenReadStream();

        int gelesen = stream.ReadAtLeast(
            kopf,
            kopf.Length,
            throwOnEndOfStream: false
        );

        if (gelesen < 4)
        {
            return false;
        }

        bool istPng =
            kopf[0] == 0x89 &&
            kopf[1] == 0x50 &&
            kopf[2] == 0x4E &&
            kopf[3] == 0x47;

        bool istJpeg =
            kopf[0] == 0xFF &&
            kopf[1] == 0xD8 &&
            kopf[2] == 0xFF;

        return istPng || istJpeg;
    }
}

