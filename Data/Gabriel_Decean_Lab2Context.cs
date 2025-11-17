using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Gabriel_Decean_Lab2.Models;

namespace Gabriel_Decean_Lab2.Data
{
    public class Gabriel_Decean_Lab2Context : DbContext
    {
        public Gabriel_Decean_Lab2Context (DbContextOptions<Gabriel_Decean_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Gabriel_Decean_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Gabriel_Decean_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    }
}
