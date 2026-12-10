using HelpDesk.Tests.Utils;
using Microsoft.Playwright;

namespace HelpDesk.Tests.Pages;

public class RegisterPage
{
    private readonly IPage _page;

    public RegisterPage(IPage page)
    {
        _page = page;
    }

    public ILocator FullNameInput => _page.Locator("input[name='FullName']");
    public ILocator EmailInput => _page.Locator("input[name='Email']");
    public ILocator DepartmentInput => _page.Locator("input[name='Department']");
    public ILocator RoleSelect => _page.Locator("select[name='Role']");
    public ILocator PasswordInput => _page.Locator("input[name='Password']");
    public ILocator ConfirmPasswordInput => _page.Locator("input[name='ConfirmPassword']");
    public ILocator RegisterButton => _page.Locator("#btnRegister");

    public async Task RegisterAndSignInAsync(
        string fullName,
        string email,
        string role,
        string department = "IT",
        string password = "Password123!")
    {
        await _page.GotoAsync($"{TestConfig.BaseUrl}/Account/Register");
        await FullNameInput.FillAsync(fullName);
        await EmailInput.FillAsync(email);
        await DepartmentInput.FillAsync(department);
        await RoleSelect.SelectOptionAsync(role);
        await PasswordInput.FillAsync(password);
        await ConfirmPasswordInput.FillAsync(password);
        await RegisterButton.ClickAsync();
    }
} 