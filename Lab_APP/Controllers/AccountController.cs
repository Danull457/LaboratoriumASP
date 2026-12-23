using Lab_APP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Lab_APP.Controllers;

public class AccountController(
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn) : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var user = new IdentityUser
        {
            UserName = vm.Email,
            Email = vm.Email
        };

        var result = await users.CreateAsync(
            user, vm.Password);

        if (result.Succeeded)
        {
            await signIn.SignInAsync(user, false);
            return RedirectToAction("Index", "Book");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(
                "", error.Description);
        }

        return View(vm);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var result = await signIn.PasswordSignInAsync(
            vm.Email,
            vm.Password,
            vm.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return Url.IsLocalUrl(vm.ReturnUrl)
                ? LocalRedirect(vm.ReturnUrl!)
                : RedirectToAction("Index", "Book");
        }

        ModelState.AddModelError(
            "",
            result.IsLockedOut
                ? "Konto zablokowane."
                : "Nieprawidłowy e-mail lub hasło.");

        return View(vm);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();

        return RedirectToAction("Index", "Book");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }
}