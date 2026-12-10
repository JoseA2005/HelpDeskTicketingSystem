using System.Security.Claims;
using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HelpDesk.Web.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? "Employee";
    private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    private string CurrentEmail => User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public IActionResult Index(string? status, string? search)
    {
        var tickets = MockHelpDeskStore.GetHydratedTickets().AsEnumerable();

        if (CurrentRole == "Employee")
        {
            tickets = tickets.Where(t => t.UserId == CurrentUserId);
        }
        else if (CurrentRole == "IT Technician")
        {
            tickets = tickets.Where(t => t.Technician != null &&
                t.Technician.Email.Equals(CurrentEmail, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
            tickets = tickets.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
            tickets = tickets.Where(t =>
                t.Subject.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                t.TicketCode.Contains(search, StringComparison.OrdinalIgnoreCase));

        ViewBag.SelectedStatus = status ?? "All";
        ViewBag.SearchTerm = search ?? string.Empty;
        ViewBag.CurrentRole = CurrentRole;
        return View(tickets.OrderByDescending(t => t.CreatedAt).ToList());
    }

    public IActionResult Details(int id)
    {
        var ticket = MockHelpDeskStore.GetHydratedTickets().FirstOrDefault(t => t.TicketId == id);
        if (ticket == null) return NotFound();

        if (CurrentRole == "Employee" && ticket.UserId != CurrentUserId)
            return Forbid();

        if (CurrentRole == "IT Technician" &&
            (ticket.Technician == null || !ticket.Technician.Email.Equals(CurrentEmail, StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        ViewBag.CurrentRole = CurrentRole;
        return View(ticket);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (CurrentRole == "IT Technician")
            return Forbid();

        PopulateDropdowns(userId: CurrentRole == "Employee" ? CurrentUserId : null);
        return View(new SupportTicket
        {
            TicketCode = $"TCK-{1000 + MockHelpDeskStore.Tickets.Count + 1}",
            UserId = CurrentUserId > 0 ? CurrentUserId : 2
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SupportTicket ticket)
    {
        if (CurrentRole == "IT Technician")
            return Forbid();

        if (CurrentRole == "Employee")
        {
            ticket.UserId = CurrentUserId > 0 ? CurrentUserId : ticket.UserId;
            ticket.Status = "Open";
            ticket.TechnicianId = null;
            ModelState.Remove(nameof(SupportTicket.Status));
            ModelState.Remove(nameof(SupportTicket.TechnicianId));
        }

        if (!ModelState.IsValid)
        {
            PopulateDropdowns(ticket.UserId, ticket.CategoryId, ticket.TechnicianId);
            return View(ticket);
        }

        ticket.TicketId = MockHelpDeskStore.Tickets.Any()
            ? MockHelpDeskStore.Tickets.Max(t => t.TicketId) + 1
            : 1;
        ticket.CreatedAt = DateTime.Now;
        ticket.Updates.Add(new TicketUpdate
        {
            UpdateId = Random.Shared.Next(100, 9999),
            TicketId = ticket.TicketId,
            AuthorName = User.Identity?.Name ?? "User",
            UpdateType = "Created",
            Notes = $"Ticket {ticket.TicketCode} created ({ticket.Priority} priority).",
            CreatedAt = DateTime.Now
        });

        MockHelpDeskStore.Tickets.Add(ticket);
        TempData["SuccessMessage"] = $"Ticket {ticket.TicketCode} created successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var ticket = MockHelpDeskStore.Tickets.FirstOrDefault(t => t.TicketId == id);
        if (ticket == null) return NotFound();

        if (CurrentRole == "Employee" && ticket.UserId != CurrentUserId)
            return Forbid();

        if (CurrentRole == "IT Technician" &&
            (ticket.Technician == null || !ticket.Technician.Email.Equals(CurrentEmail, StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        ViewBag.CurrentRole = CurrentRole;
        PopulateDropdowns(ticket.UserId, ticket.CategoryId, ticket.TechnicianId);
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, SupportTicket updated)
    {
        var existing = MockHelpDeskStore.Tickets.FirstOrDefault(t => t.TicketId == id);
        if (existing == null) return NotFound();

        if (CurrentRole == "Employee" && existing.UserId != CurrentUserId)
            return Forbid();

        if (CurrentRole == "IT Technician" &&
            (existing.Technician == null || !existing.Technician.Email.Equals(CurrentEmail, StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        if (CurrentRole == "Employee")
        {
            ModelState.Remove(nameof(SupportTicket.Status));
            ModelState.Remove(nameof(SupportTicket.UserId));
            ModelState.Remove(nameof(SupportTicket.TechnicianId));
        }
        else if (CurrentRole == "IT Technician")
        {
            ModelState.Remove(nameof(SupportTicket.UserId));
            ModelState.Remove(nameof(SupportTicket.TechnicianId));
        }

        if (!ModelState.IsValid)
        {
            ViewBag.CurrentRole = CurrentRole;
            PopulateDropdowns(updated.UserId, updated.CategoryId, updated.TechnicianId);
            return View(updated);
        }

        existing.Subject = updated.Subject;
        existing.Description = updated.Description;
        existing.Priority = updated.Priority;
        existing.CategoryId = updated.CategoryId;
        existing.UpdatedAt = DateTime.Now;

        if (CurrentRole == "IT Administrator")
        {
            existing.Status = updated.Status;
            existing.UserId = updated.UserId;
            existing.TechnicianId = updated.TechnicianId;
        }
        else if (CurrentRole == "IT Technician")
        {
            existing.Status = updated.Status == "Closed" ? "Resolved" : updated.Status;
        }

        if (existing.Status is "Resolved" or "Closed")
            existing.ResolvedAt ??= DateTime.Now;

        TempData["SuccessMessage"] = $"Ticket {existing.TicketCode} updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        if (CurrentRole != "IT Administrator")
            return Forbid();

        var ticket = MockHelpDeskStore.GetHydratedTickets().FirstOrDefault(t => t.TicketId == id);
        if (ticket == null) return NotFound();
        return View(ticket);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (CurrentRole != "IT Administrator")
            return Forbid();

        var ticket = MockHelpDeskStore.Tickets.FirstOrDefault(t => t.TicketId == id);
        if (ticket != null)
        {
            MockHelpDeskStore.Tickets.Remove(ticket);
            TempData["SuccessMessage"] = $"Ticket {ticket.TicketCode} deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult QuickUpdateStatus(int ticketId, string newStatus, string? note)
    {
        var ticket = MockHelpDeskStore.Tickets.FirstOrDefault(t => t.TicketId == ticketId);
        if (ticket == null)
            return Json(new { success = false, message = "Ticket not found." });

        if (CurrentRole == "Employee")
        {
            if (ticket.UserId != CurrentUserId)
                return Json(new { success = false, message = "You can only comment on your own tickets." });

            ticket.Updates.Insert(0, new TicketUpdate
            {
                UpdateId = Random.Shared.Next(100, 9999),
                TicketId = ticketId,
                AuthorName = User.Identity?.Name ?? "Employee",
                UpdateType = "Comment",
                Notes = string.IsNullOrWhiteSpace(note) ? "Added a comment." : note,
                CreatedAt = DateTime.Now
            });

            var latest = ticket.Updates.First();
            return Json(new
            {
                success = true,
                status = ticket.Status,
                author = latest.AuthorName,
                updateType = latest.UpdateType,
                notes = latest.Notes,
                timestamp = latest.CreatedAt.ToString("MMM dd, yyyy h:mm tt")
            });
        }

        if (CurrentRole == "IT Technician" &&
            (ticket.Technician == null || !ticket.Technician.Email.Equals(CurrentEmail, StringComparison.OrdinalIgnoreCase)))
            return Json(new { success = false, message = "This ticket is not assigned to you." });

        if (newStatus == "Closed" && CurrentRole != "IT Administrator")
            return Json(new { success = false, message = "Only an IT Administrator can close tickets." });

        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.Now;
        if (newStatus is "Resolved" or "Closed")
            ticket.ResolvedAt ??= DateTime.Now;

        var updateEntry = new TicketUpdate
        {
            UpdateId = Random.Shared.Next(100, 9999),
            TicketId = ticketId,
            AuthorName = User.Identity?.Name ?? "IT Support",
            UpdateType = newStatus == "Resolved" ? "Resolution" : "Status Update",
            Notes = string.IsNullOrWhiteSpace(note) ? $"Status updated to {newStatus}." : note,
            CreatedAt = DateTime.Now
        };
        ticket.Updates.Insert(0, updateEntry);

        return Json(new
        {
            success = true,
            status = ticket.Status,
            author = updateEntry.AuthorName,
            updateType = updateEntry.UpdateType,
            notes = updateEntry.Notes,
            timestamp = updateEntry.CreatedAt.ToString("MMM dd, yyyy h:mm tt")
        });
    }

    private void PopulateDropdowns(int? userId = null, int? categoryId = null, int? technicianId = null)
    {
        ViewBag.Users = new SelectList(MockHelpDeskStore.Users, "UserId", "FullName", userId);
        ViewBag.Categories = new SelectList(MockHelpDeskStore.Categories, "CategoryId", "CategoryName", categoryId);
        ViewBag.Technicians = new SelectList(MockHelpDeskStore.Technicians, "TechnicianId", "FullName", technicianId);
    }
} 