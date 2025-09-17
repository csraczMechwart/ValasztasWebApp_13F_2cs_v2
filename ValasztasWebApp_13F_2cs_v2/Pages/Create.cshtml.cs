using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ValasztasWebApp_13F_2cs_v2.Data;
using ValasztasWebApp_13F_2cs_v2.Models;

namespace ValasztasWebApp_13F_2cs_v2.Pages
{
    public class CreateModel : PageModel
    {
        private readonly ValasztasWebApp_13F_2cs_v2.Data.ValasztasDbContext _context;

        public CreateModel(ValasztasWebApp_13F_2cs_v2.Data.ValasztasDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Jelolt Jelolt { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Jeloltek.Add(Jelolt);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
