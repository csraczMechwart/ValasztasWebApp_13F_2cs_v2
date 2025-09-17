using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ValasztasWebApp_13F_2cs_v2.Data;
using ValasztasWebApp_13F_2cs_v2.Models;

namespace ValasztasWebApp_13F_2cs_v2.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ValasztasWebApp_13F_2cs_v2.Data.ValasztasDbContext _context;

        public IndexModel(ValasztasWebApp_13F_2cs_v2.Data.ValasztasDbContext context)
        {
            _context = context;
        }

        public IList<Jelolt> Jelolt { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Jelolt = await _context.Jeloltek.ToListAsync();
        }
    }
}
