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
    public class JeloltekKeruletenkentModel : PageModel
    {
        private readonly ValasztasWebApp_13F_2cs_v2.Data.ValasztasDbContext _context;

        public JeloltekKeruletenkentModel(ValasztasWebApp_13F_2cs_v2.Data.ValasztasDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int KivalasztottKerulet { get; set; }

        public IList<int> Keruletek { get; set; }
        public IList<Jelolt> Jelolt { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Keruletek = _context.Jeloltek.Select(x => x.Kerulet).Distinct().OrderBy(x => x).ToList();
            if(KivalasztottKerulet == 0)            
                Jelolt = await _context.Jeloltek.ToListAsync();
            else
                Jelolt = _context.Jeloltek.Where(x => x.Kerulet == KivalasztottKerulet).ToList();
        }
    }
}
