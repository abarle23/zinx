using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace zinXApp.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Molimo odaberite ulogu.")]
    public string? OdabranaUloga { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Molimo unesite PIN.")]
    [RegularExpression("^\\d{4}$", ErrorMessage = "PIN mora sadržavati točno 4 znamenke.")]
    public string? Pin { get; set; }

    public string? PorukaStatusa { get; set; }

    public void OnGet()
    {

    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        PorukaStatusa = "Privremena prijava je uspješna. Stvarna logika prijave bit će implementirana kasnije.";
    }
}
