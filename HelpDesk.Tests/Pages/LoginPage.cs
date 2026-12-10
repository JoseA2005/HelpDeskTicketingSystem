using HelpDesk.Tests.Utils;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace HelpDesk.Tests.Pages;

public class LoginPage : PageTest
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public ILocator Subtitle => _page.Locator(".hd-card-subtitle");
    public ILocator EmailInput => _page.Locator("input[name='Email']");
    public ILocator PasswordInput => _page.Locator("#hdPassword");
    public ILocator RoleSelect => _page.Locator("select[name='Role']");
    public ILocator LoginButton => _page.Locator(".hd-signin-button");
    public ILocator ValidationSummary => _page.Locator(".hd-validation-summary");
    public ILocator SwitchText => _page.Locator(".hd-switch");
    public ILocator SignUpLink => _page.Locator(".hd-switch a");

    public async Task GotoAsync()
    {
        await _page.GotoAsync($"{TestConfig.BaseUrl}/Account/Login");
    }

    public async Task LoginAsync(string email, string password, string role)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await RoleSelect.SelectOptionAsync(role);
        await LoginButton.ClickAsync();
    }
} 