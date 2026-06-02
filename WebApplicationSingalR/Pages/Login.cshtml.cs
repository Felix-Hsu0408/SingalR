using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplicationSingalR.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(ILogger<LoginModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public string strID { get; set; } = string.Empty;

        [BindProperty]
        public string strPW { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            // 已登入才導回首頁
            if (User?.Identity?.IsAuthenticated ?? false)
            {
                return RedirectToPage("/Index");
            }
            // 未登入就停留在登入頁
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 範例驗證：請改為實際驗證邏輯
            if (strID == "demo" && strPW == "demo")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, strID),
                    new Claim(ClaimTypes.Name, strID)
                };
                var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                var authProperties = new AuthenticationProperties { IsPersistent = true };

                await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectToPage("/Index");
            }
            else
            {
                ErrorMessage = "帳號或密碼錯誤";
                return Page();
            }
        }
    }
}
