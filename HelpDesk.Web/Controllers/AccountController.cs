using System.Security.Claims;
using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using HelpDesk.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

public class AccountController : Controller
{
    // Opening the Sign Up page starts from a signed-out state, so public pages stay public.
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        // TEMP (design preview): IT Administrator is allowed on Sign Up so the admin pages can be previewed.
        // Once the database login is ready, remove "IT Administrator" here and in Register.cshtml.
        if (model.Role != "Employee" && model.Role != "IT Technician" && model.Role != "IT Administrator")
            ModelState.AddModelError(nameof(model.Role), "Please select a valid role.");

        if (!ModelState.IsValid)
            return View(model);

        if (MockHelpDeskStore.Users.Any(u => u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
            return View(model);
        }

        var newUser = new User
        {
            UserId = MockHelpDeskStore.Users.Any() ? MockHelpDeskStore.Users.Max(u => u.UserId) + 1 : 1,
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            Department = model.Department.Trim(),
            Role = model.Role,
            PasswordHash = model.Password,
            IsActive = true
        };

        MockHelpDeskStore.Users.Add(newUser);

        if (model.Role == "IT Technician")
        {
            MockHelpDeskStore.Technicians.Add(new ItPersonnel
            {
                TechnicianId = MockHelpDeskStore.Technicians.Any() ? MockHelpDeskStore.Technicians.Max(t => t.TechnicianId) + 1 : 1,
                FullName = newUser.FullName,
                Email = newUser.Email,
                Specialization = model.Department.Trim(),
                AvailabilityStatus = "Available"
            });
        }

        await SignInUserAsync(newUser, rememberMe: false);
        TempData["SuccessMessage"] = $"Welcome, {newUser.FullName}! Signed in as {newUser.Role}.";
        return RedirectToAction("Index", "Home");
    }

    // Opening the Log In page starts from a signed-out state.
    [HttpGet]
    public async Task<IActionResult> Login()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = MockHelpDeskStore.Users.FirstOrDefault(u =>
            u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == model.Password &&
            u.Role == model.Role &&
            u.IsActive);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email, password, or selected role.");
            return View(model);
        }

        await SignInUserAsync(user, model.RememberMe);
        TempData["SuccessMessage"] = $"Logged in as {user.FullName} ({user.Role}).";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Register", "Account");
    }

    private async Task SignInUserAsync(User user, bool rememberMe)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = rememberMe });
    }
}