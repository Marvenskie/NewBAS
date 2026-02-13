using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewBAS.Models;

namespace NewBAS.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDBContext _context;

        public LoginModel(AppDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Login login { get; set; } = new Login();

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var dbUser = _context.Register
                .FirstOrDefault(u => u.UserName == login.Username);

            if (dbUser != null && dbUser.Password == login.Password)
            {
                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return Page();
        }
    }
}
