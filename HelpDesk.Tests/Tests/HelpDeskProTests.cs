using System.Text.RegularExpressions;
using HelpDesk.Tests.Pages;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace HelpDesk.Tests.Tests;

[TestFixture]
public class HelpDeskProTests : PageTest
{
    private LoginPage _loginPage = null!;
    private RegisterPage _registerPage = null!;
    private TicketsPage _ticketsPage = null!;

    [SetUp]
    public void SetupPages()
    {
        _loginPage = new LoginPage(Page);
        _registerPage = new RegisterPage(Page);
        _ticketsPage = new TicketsPage(Page);
    }

    private async Task SignInAsNewUserAsync(string fullName, string role)
    {
        var email = $"{role.ToLower().Replace(" ", ".")}.{Guid.NewGuid():N}@test.local";
        await _registerPage.RegisterAndSignInAsync(fullName, email, role);
        await Expect(_ticketsPage.PageHeading).ToContainTextAsync($"Welcome back, {fullName.Split(' ')[0]}");
    }

    // 1. AUTHENTICATION & NAVIGATION (2 tests)

    [Test]
    public async Task TC01_LoginPage_DisplaysUpdatedLabelsAndRoleDropdown()
    {
        await _loginPage.GotoAsync();

        await Expect(_loginPage.Subtitle).ToHaveTextAsync("Log in to access your account");
        await Expect(_loginPage.LoginButton).ToContainTextAsync("Log In");
        await Expect(_loginPage.SwitchText).ToContainTextAsync("Create new account?");
        await Expect(_loginPage.SignUpLink).ToHaveTextAsync("Sign Up");

        await Expect(_loginPage.RoleSelect).ToBeVisibleAsync();
        await Expect(_loginPage.RoleSelect.Locator("option[value='Employee']")).ToHaveCountAsync(1);
        await Expect(_loginPage.RoleSelect.Locator("option[value='IT Technician']")).ToHaveCountAsync(1);
        await Expect(_loginPage.RoleSelect.Locator("option[value='IT Administrator']")).ToHaveCountAsync(1);
    }

    [Test]
    public async Task TC02_LoginWithUnmatchedRole_ShowsValidationError()
    {
        await _loginPage.GotoAsync();
        await _loginPage.LoginAsync("nonexistent.user@company.com", "WrongPass123!", "IT Administrator");

        await Expect(_loginPage.ValidationSummary)
            .ToContainTextAsync("Invalid email, password, or selected role.");
    }

    // 2. ROLE-BASED ACCESS & SIDEBAR VISIBILITY (2 tests)

    [Test]
    public async Task TC03_TechnicianRole_HidesSubmitTicketAndShowsAssignedTickets()
    {
        await SignInAsNewUserAsync("Marco Tech", "IT Technician");

        await Expect(_ticketsPage.Sidebar).ToBeVisibleAsync();
        await Expect(_ticketsPage.SidebarLink("Assigned Tickets")).ToBeVisibleAsync();
        await Expect(_ticketsPage.SidebarLink("Submit Ticket")).ToHaveCountAsync(0);
        await Expect(_ticketsPage.DashboardNewTicketButton).ToHaveCountAsync(0);

        await _ticketsPage.SidebarLink("Assigned Tickets").ClickAsync();
        await Expect(_ticketsPage.NewTicketButton).ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC04_AdminRole_SeesAllTicketsAndDeleteAction()
    {
        await SignInAsNewUserAsync("Dana Admin", "IT Administrator");

        await Expect(_ticketsPage.SidebarLink("All Tickets")).ToBeVisibleAsync();
        await _ticketsPage.SidebarLink("All Tickets").ClickAsync();

        await Expect(_ticketsPage.TicketsTable).ToBeVisibleAsync();
        var count = await _ticketsPage.TicketRows.CountAsync();
        if (count > 0)
        {
            await Expect(_ticketsPage.TicketRows.First.Locator("a", new() { HasTextString = "Delete" })).ToBeVisibleAsync();
        }
    }

    // 3. TICKET CREATION (CRUD - CREATE) (2 tests)

    [Test]
    public async Task TC05_EmployeeCreatesTicket_AppearsInTicketsList()
    {
        await SignInAsNewUserAsync("Leo Employee", "Employee");

        var subject = $"VPN Timeout {Guid.NewGuid().ToString()[..6]}";
        await _ticketsPage.DashboardNewTicketButton.ClickAsync();

        await Expect(_ticketsPage.TicketCodeInput).ToHaveAttributeAsync("readonly", "");
        await _ticketsPage.SubjectInput.FillAsync(subject);
        await _ticketsPage.PrioritySelect.SelectOptionAsync("High");
        await _ticketsPage.DescriptionInput.FillAsync("Cannot stay connected to company VPN.");
        await _ticketsPage.SubmitTicketButton.ClickAsync();

        await Expect(_ticketsPage.TicketsTable).ToContainTextAsync(subject);
    }

    [Test]
    public async Task TC06_CreateTicketWithMissingSubject_ShowsValidationMessage()
    {
        await SignInAsNewUserAsync("Nora Employee", "Employee");

        await _ticketsPage.DashboardNewTicketButton.ClickAsync();
        await _ticketsPage.DescriptionInput.FillAsync("Missing subject test.");
        await _ticketsPage.SubmitTicketButton.ClickAsync();

        await Expect(_ticketsPage.SubjectValidationError).Not.ToBeEmptyAsync();
    }

    // 4. TICKET SEARCH & STATUS FILTERING (2 tests)

    [Test]
    public async Task TC07_FilterTicketsByNonMatchingKeyword_ShowsNoMatchMessage()
    {
        await SignInAsNewUserAsync("Paolo Filter", "Employee");

        await _ticketsPage.SidebarLink("My Tickets").ClickAsync();
        await _ticketsPage.SearchInput.FillAsync("ZZZ-NO-MATCH-99999");
        await _ticketsPage.FilterSubmitButton.ClickAsync();

        await Expect(_ticketsPage.EmptyStateHeading).ToHaveTextAsync("No tickets match your filters");
    }

    [Test]
    public async Task TC08_FilterTicketsByStatusDropdown_SubmitsStatusQuery()
    {
        await SignInAsNewUserAsync("Rhea Status", "Employee");

        await _ticketsPage.SidebarLink("My Tickets").ClickAsync();
        await _ticketsPage.StatusFilterSelect.SelectOptionAsync("Open");
        await _ticketsPage.FilterSubmitButton.ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex(@"status=Open", RegexOptions.IgnoreCase));
        await Expect(_ticketsPage.TicketsTable).ToBeVisibleAsync();
    }

    // 5. AJAX DETAILS UPDATE & UI/CSS DESIGN INTEGRITY (2 tests)

    [Test]
    public async Task TC09_TicketDetailsAjaxPost_UpdatesStatusBadgeAndTimeline()
    {
        await SignInAsNewUserAsync("Sonia Ajax", "IT Administrator");

        var subject = $"Printer Jam {Guid.NewGuid().ToString()[..6]}";
        await _ticketsPage.DashboardNewTicketButton.ClickAsync();
        await _ticketsPage.SubjectInput.FillAsync(subject);
        await _ticketsPage.DescriptionInput.FillAsync("Floor 2 printer paper jam.");
        await _ticketsPage.SubmitTicketButton.ClickAsync();

        await _ticketsPage.RowByText(subject).Locator("a", new() { HasTextString = "Details" }).ClickAsync();

        await _ticketsPage.AjaxStatusSelect.SelectOptionAsync("In Progress");
        await _ticketsPage.AjaxNoteInput.FillAsync("Cleared paper tray via AJAX.");
        await _ticketsPage.AjaxUpdateButton.ClickAsync();

        await Expect(_ticketsPage.AjaxFeedback).ToHaveTextAsync("Ticket updated asynchronously!");
        await Expect(_ticketsPage.StatusBadge).ToHaveTextAsync("In Progress");
        await Expect(_ticketsPage.UpdatesTimeline).ToContainTextAsync("Cleared paper tray via AJAX.");
    }

    [Test]
    public async Task TC10_HelpDeskProDesignIntegrity_PreservesLayoutAndStylesheets()
    {
        await SignInAsNewUserAsync("Toby Style", "Employee");

        await Expect(_ticketsPage.AppShell).ToBeVisibleAsync();
        await Expect(_ticketsPage.Sidebar).ToBeVisibleAsync();
        await Expect(_ticketsPage.ModernCards.First).ToBeVisibleAsync();

        var hasAppCss = await Page.EvaluateAsync<bool>(
            "Array.from(document.styleSheets).some(s => s.href && s.href.includes('/css/app.css'))");
        var hasSiteCss = await Page.EvaluateAsync<bool>(
            "Array.from(document.styleSheets).some(s => s.href && s.href.includes('/css/site.css'))");

        Assert.That(hasAppCss, Is.True, "Expected /css/app.css to be loaded.");
        Assert.That(hasSiteCss, Is.True, "Expected /css/site.css to be loaded.");
    }
} 