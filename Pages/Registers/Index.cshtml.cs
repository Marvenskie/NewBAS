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
    public class IndexModel : PageModel
    {
        private readonly NewBAS.Data.NewBASContext _context;

        public IndexModel(NewBAS.Data.NewBASContext context)
        {
            _context = context;
        }

        public IList<Register> Register { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Register = await _context.Register.ToListAsync();
        }
    }
}
