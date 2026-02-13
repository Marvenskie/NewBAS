using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NewBAS.Models;

namespace NewBAS.Data
{
    public class NewBASContext : DbContext
    {
        public NewBASContext (DbContextOptions<NewBASContext> options)
            : base(options)
        {
        }

        public DbSet<NewBAS.Models.Book> Book { get; set; } = default!;
        public DbSet<NewBAS.Models.Register> Register { get; set; } = default!;
        public DbSet<NewBAS.Models.Payment> Payment { get; set; } = default!;
    }
}
