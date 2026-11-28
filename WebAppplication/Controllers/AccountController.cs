using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.ResultPattern;
using GymManagment.Busniess.ViewModel.AccountViewModel;
using GymManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace GymManagmentPresentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAppEmailSender _emailSender;
        private readonly ILogger<AccountController> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IAppEmailSender emailSender,
            ILogger<AccountController> logger,
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = logger;
            _environment = environment;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var email = model.Email.Trim();
            // Find the user by their email address in database
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }
            //take the user found by email.
            //It ensure that (model.Password) is correct by comparing (PasswordHash) that stored in the database.
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

            if (result.Succeeded)
            {
                //if operation if succeed go to controller home to method index
                return RedirectToAction("Index", "Home");
            }
            else if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account is locked out. Please try again later."
                );
                return View(model);
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please confirm your email before signing in.");
                return View(model);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // to logout
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth-email")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var email = model.Email.Trim();
            var user = new ApplicationUser
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                UserName = email,
                Email = email
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(error =>
                    error.Code is "DuplicateEmail" or "DuplicateUserName"))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Unable to create an account with these details. Try signing in or requesting a confirmation email.");
                    return View(model);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }
            var resultrole = await _userManager.AddToRoleAsync(user, "Member");
            if (!resultrole.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                foreach (var error in resultrole.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            await SendConfirmationIfPossibleAsync(user);
            TempData["PendingEmail"] = email;
            return RedirectToAction(nameof(ConfirmationPending));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ConfirmationPending()
        {
            ViewBag.Email = TempData["PendingEmail"] as string;
            ViewBag.DevelopmentConfirmationLink = TempData["DevelopmentConfirmationLink"] as string;
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string? userId, string? code)
        {
            Response.Headers["Cache-Control"] = "no-store";

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
            {
                TempData["AccountMessage"] = "This confirmation link is invalid or has expired.";
                return RedirectToAction(nameof(Login));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                TempData["AccountMessage"] = "This confirmation link is invalid or has expired.";
                return RedirectToAction(nameof(Login));
            }

            try
            {
                var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                var result = await _userManager.ConfirmEmailAsync(user, token);
                TempData["AccountMessage"] = result.Succeeded
                    ? "Your email is confirmed. You can sign in now."
                    : "This confirmation link is invalid or has expired.";
            }
            catch (FormatException)
            {
                TempData["AccountMessage"] = "This confirmation link is invalid or has expired.";
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth-email")]
        public async Task<IActionResult> ResendConfirmation(string email)
        {
            const string genericMessage = "If that account exists and still needs confirmation, a new email has been sent.";
            var user = string.IsNullOrWhiteSpace(email)
                ? null
                : await _userManager.FindByEmailAsync(email.Trim());

            if (user is not null && !user.EmailConfirmed)
                await SendConfirmationIfPossibleAsync(user);

            TempData["AccountMessage"] = genericMessage;
            TempData["PendingEmail"] = email?.Trim();
            return RedirectToAction(nameof(ConfirmationPending));
        }

        private async Task SendConfirmationIfPossibleAsync(ApplicationUser user)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var relativeLink = Url.Action(
                nameof(ConfirmEmail),
                "Account",
                new { userId = user.Id, code });

            if (string.IsNullOrWhiteSpace(relativeLink)
                || !Uri.TryCreate(GetPublicBaseUrl(), UriKind.Absolute, out var publicBaseUri))
            {
                _logger.LogError("Could not create an email confirmation URL for user {UserId}.", user.Id);
                return;
            }

            var confirmationLink = new Uri(publicBaseUri, relativeLink).AbsoluteUri;

            try
            {
                await _emailSender.SendAsync(
                    user.Email!,
                    "Confirm your Forge account",
                    $"Confirm your email address by opening this link:\n\n{confirmationLink}\n\nIf you did not create this account, you can ignore this message.");
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Could not send an email confirmation for user {UserId}.", user.Id);
                if (_environment.IsDevelopment())
                    TempData["DevelopmentConfirmationLink"] = confirmationLink;
            }
        }

        private string? GetPublicBaseUrl()
        {
            var configuredBaseUrl = _configuration["App:PublicBaseUrl"];
            if (!string.IsNullOrWhiteSpace(configuredBaseUrl))
            {
                if (Uri.TryCreate(configuredBaseUrl, UriKind.Absolute, out var configuredUri)
                    && (_environment.IsDevelopment()
                        || string.Equals(configuredUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)))
                {
                    return configuredUri.ToString().TrimEnd('/') + "/";
                }

                return null;
            }

            if (_environment.IsDevelopment() && Request.Host.HasValue)
                return $"{Request.Scheme}://{Request.Host.Value}/";

            return null;
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
