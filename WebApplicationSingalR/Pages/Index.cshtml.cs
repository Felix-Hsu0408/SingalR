using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplicationSingalR.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _loggerI;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _loggerI = logger;
        }

        public string UserId { get; private set; } = string.Empty;

        public IActionResult OnGet()
        {
            // 未登入則導向 Login 頁
            if (User?.Identity == null || !User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Login");
            }

            // 取得使用者識別資訊
            UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.Identity?.Name
                     ?? string.Empty;

            return Page();
        }
    }
}
