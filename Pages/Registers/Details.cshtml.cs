using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NewBAS.Data;
using NewBAS.Models;

namespace NewBAS.Pages.Registers
{
    public class DetailsModel : PageModel
    {
        private readonly NewBAS.Data.NewBASContext _context;

        public DetailsModel(NewBAS.Data.NewBASContext context)
        {
            _context = context;
        }

        public Register Register { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var register = await _context.Register.FirstOrDefaultAsync(m => m.RegistrationID == id);
            if (register == null)
            {
                return NotFound();
            }
            else
            {
                Register = register;
            }
            return Page();
        }
    }
}
