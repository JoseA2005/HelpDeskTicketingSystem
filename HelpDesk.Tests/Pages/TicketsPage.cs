using Microsoft.Playwright;

namespace HelpDesk.Tests.Pages;

public class TicketsPage
{
    private readonly IPage _page;

    public TicketsPage(IPage page)
    {
        _page = page;
    }

    // Layout & Dashboard
    public ILocator AppShell => _page.Locator(".hd-app");
    public ILocator Sidebar => _page.Locator("#hdSidebar");
    public ILocator PageHeading => _page.Locator(".hd-page-head h2");
    public ILocator DashboardNewTicketButton => _page.Locator("#btnDashboardNewTicket");
    public ILocator ModernCards => _page.Locator(".card-modern");

    public ILocator SidebarLink(string text) =>
        _page.Locator("#hdSidebar .hd-side-nav a", new() { HasTextString = text });

    // Tickets List & Filters
    public ILocator NewTicketButton => _page.Locator("#btnNewTicket");
    public ILocator TicketsTable => _page.Locator("#ticketsTable");
    public ILocator TicketRows => _page.Locator("#ticketsTable tbody tr:not(.hd-skel-row)");
    public ILocator SearchInput => _page.Locator("input[name='search']");
    public ILocator StatusFilterSelect => _page.Locator("select[name='status']");
    public ILocator FilterSubmitButton => _page.Locator(".hd-toolbar button[type='submit']");
    public ILocator EmptyStateHeading => _page.Locator(".hd-wait-box h6");

    // Create Form
    public ILocator TicketCodeInput => _page.Locator("input[name='TicketCode']");
    public ILocator SubjectInput => _page.Locator("#Subject");
    public ILocator PrioritySelect => _page.Locator("select[name='Priority']");
    public ILocator DescriptionInput => _page.Locator("#Description");
    public ILocator SubmitTicketButton => _page.Locator("#btnSubmitTicket");
    public ILocator SubjectValidationError => _page.Locator("span[data-valmsg-for='Subject']");

    // Details & AJAX
    public ILocator AjaxStatusSelect => _page.Locator("select#ajaxStatus");
    public ILocator AjaxNoteInput => _page.Locator("#ajaxNote");
    public ILocator AjaxUpdateButton => _page.Locator("#btnAjaxUpdate");
    public ILocator AjaxFeedback => _page.Locator("#ajaxFeedback");
    public ILocator StatusBadge => _page.Locator("#statusBadge");
    public ILocator UpdatesTimeline => _page.Locator("#updatesTimeline");

    public ILocator RowByText(string text) =>
        _page.Locator("#ticketsTable tbody tr", new() { HasTextString = text });
} 