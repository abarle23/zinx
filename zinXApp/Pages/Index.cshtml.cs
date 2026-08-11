using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using zinXApp.Data;
using zinXApp.Services;

namespace zinXApp.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly IPinHasher _pinHasher;

    public IndexModel(ApplicationDbContext db, IPinHasher pinHasher)
    {
        _db = db;
        _pinHasher = pinHasher;
    }

    [BindProperty]
    [Required(ErrorMessage = "Molimo odaberite ulogu.")]
    public string? OdabranaUloga { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Molimo unesite PIN.")]
    [RegularExpression("^\\d{4}$", ErrorMessage = "PIN mora sadržavati točno 4 znamenke.")]
    public string? Pin { get; set; }

    public void OnGet()
    {

    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var candidates = await _db.AppUsers
            .Where(u => u.Role == OdabranaUloga && u.IsActive)
            .ToListAsync();

        var user = candidates.FirstOrDefault(u => _pinHasher.Verify(Pin!, u.PinHash));

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Uloga ili PIN nisu ispravni.");
            return Page();
        }

        return OdabranaUloga switch
        {
            "Animator" => RedirectToPage("/Animator"),
            "Recepcija" => RedirectToPage("/Recepcija"),
            "Administrator" => RedirectToPage("/Administrator"),
            _ => Page()
        };
    }
}
