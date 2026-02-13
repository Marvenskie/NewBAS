using Microsoft.EntityFrameworkCore;
using System;

namespace NewBAS.Models
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options)
     : base(options)
        {
        }

        public DbSet<Register> Register { get; set; }

    }
}
