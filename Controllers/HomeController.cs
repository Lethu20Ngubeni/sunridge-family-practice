
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Sunridge_Family_Practice.Models;
using Sunridge_Family_Practice.Services;
using Sunridge_Family_Practice.ViewModels;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Sunridge_Family_Practice.Controllers;

public class HomeController(
    EmailSender email,
    IDataProtectionProvider protection) : Controller
{
    private readonly IDataProtector protector =
        protection.CreateProtector("contact-form");

    public IActionResult Index() => View();

    public IActionResult About() => View();

    public IActionResult Services() => View();

    public IActionResult PatientInfo() => View();

    public IActionResult Privacy() => View();

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactViewModel
        {
            Stamp = protector.Protect(DateTime.UtcNow.Ticks.ToString())
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("contact")]
    public async Task<IActionResult> Contact(ContactViewModel model)
    {
        // Bots: pretend the submission succeeded.
        if (!string.IsNullOrEmpty(model.Website) ||
            SubmittedTooFast(model.Stamp))
        {
            return RedirectToAction(nameof(ThankYou));
        }

        if (!ContactViewModel.Reasons.Contains(model.Reason))
        {
            ModelState.AddModelError(
                nameof(model.Reason),
                "Choose a reason from the list.");
        }

        if (Regex.IsMatch(
            model.Message ?? "",
            @"https?://|www\.",
            RegexOptions.IgnoreCase))
        {
            ModelState.AddModelError(
                nameof(model.Message),
                "Please remove web links from your message.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await email.SendEnquiryAsync(model))
        {
            ModelState.AddModelError(
                "",
                "We could not send your message. Please phone the practice.");

            return View(model);
        }

        return RedirectToAction(nameof(ThankYou));
    }

    public IActionResult ThankYou() => View();

    private bool SubmittedTooFast(string? stamp)
    {
        try
        {
            var opened = new DateTime(
                long.Parse(protector.Unprotect(stamp ?? "")),
                DateTimeKind.Utc);

            return DateTime.UtcNow - opened < TimeSpan.FromSeconds(3);
        }
        catch
        {
            return true;
        }
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ??
                        HttpContext.TraceIdentifier
        });
    }
}
