using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Gabriel_Decean_Lab2.Data;
using Gabriel_Decean_Lab2.Models;

namespace Gabriel_Decean_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Gabriel_Decean_Lab2.Data.Gabriel_Decean_Lab2Context _context;

        public DetailsModel(Gabriel_Decean_Lab2.Data.Gabriel_Decean_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
