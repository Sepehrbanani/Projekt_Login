using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;
namespace Projekt_Login.Pages
{
    public class FeedbackModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public FeedbackModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public int intCount { get; private set; }
        public void OnGet()
        {
            intCount = HttpContext.Session.GetInt32("visitCount") ?? 0;
            intCount++;
            HttpContext.Session.SetInt32("visitCount", intCount);
            HttpContext.Session.GetInt32("visitCount");
        }
        public bool Gesendet { get; set; }
        [BindProperty]
        [Required(ErrorMessage = "Bitte gib deinen Namen ein.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Bitte gib eine Nachricht ein.")]
        [Display(Name = "Nachricht")]
        public string Nachricht { get; set; } = string.Empty;

        public string JsonInhalt { get; set; } = "";

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var host = _configuration["Mailpit:Host"] ?? "localhost";
            var port = _configuration.GetValue<int?>("Mailpit:Port") ?? 1025;
            var absender = _configuration["Mailpit:From"] ?? "noreply@projekt-login.local";
            var empfaenger = _configuration["Mailpit:To"] ?? "feedback@projekt-login.local";

            using var mail = new MailMessage(absender, empfaenger)
            {
                Subject = $"Neues Feedback von {Name}",

                Body = $"Name: {Name}{Environment.NewLine}{Environment.NewLine}Nachricht:{Environment.NewLine}{Nachricht}",

                IsBodyHtml = false
            };
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = false,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
            try
            {
                await client.SendMailAsync(mail);
            }
            catch (SmtpException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Die Nachricht konnte nicht versendet werden. Bitte prüfe, ob Mailpit läuft."
                );

                return Page();
            }
            return RedirectToPage("Danke");
        }
    }
}
