using System.Security.Claims;
using HelpDesk.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => BuildDashboardView();

    public IActionResult Dashboard() => BuildDashboardView();

    private IActionResult BuildDashboardView()
    {
        var allTickets = MockHelpDeskStore.GetHydratedTickets();
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "Guest";
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(userIdStr, out var userId);
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

        ViewBag.CurrentRole = role;

        var visibleTickets = role switch
        {
            "Employee" => allTickets.Where(t => t.UserId == userId).ToList(),
            "IT Technician" => allTickets.Where(t => t.Technician != null &&
                t.Technician.Email.Equals(email, StringComparison.OrdinalIgnoreCase)).ToList(),
            _ => allTickets
        };

        ViewBag.TotalTickets = visibleTickets.Count;
        ViewBag.OpenTickets = visibleTickets.Count(t => t.Status == "Open");
        ViewBag.InProgressTickets = visibleTickets.Count(t => t.Status == "In Progress");
        ViewBag.ResolvedTickets = visibleTickets.Count(t => t.Status == "Resolved" || t.Status == "Closed");

        return View("~/Views/Home/Index.cshtml", visibleTickets.Take(5).ToList());
    }

    public IActionResult About() => View();

    public IActionResult Contact() => View();
} 