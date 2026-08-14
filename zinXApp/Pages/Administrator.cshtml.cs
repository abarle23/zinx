using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using zinXApp.Data;

namespace zinXApp.Pages;

public class AdministratorModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public AdministratorModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public string PrijavljeniAdministrator { get; set; } = "Marko Kovač";
    public string? PorukaUspjeha { get; set; }

    public List<KorisnikPrikaz> Korisnici { get; set; } = new();

    [BindProperty]
    public List<PaketUredjivanje> Paketi { get; set; } = new();

    [BindProperty]
    public List<CjenikUredjivanje> StavkeCjenika { get; set; } = new();

    public async Task OnGetAsync()
    {
        await UcitajPodatkeAsync();
    }

    public async Task<IActionResult> OnPostPromijeniStatusAsync(int userId)
    {
        var korisnik = await _db.AppUsers.FirstOrDefaultAsync(u => u.Id == userId);

        if (korisnik is null)
        {
            ModelState.AddModelError(string.Empty, "Korisnik nije pronađen.");
            await UcitajPodatkeAsync();
            return Page();
        }

        korisnik.IsActive = !korisnik.IsActive;
        await _db.SaveChangesAsync();

        PorukaUspjeha = korisnik.IsActive
            ? "Korisnik je uspješno aktiviran."
            : "Korisnik je uspješno deaktiviran.";

        await UcitajPodatkeAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSpremiPaketeAsync()
    {
        if (Paketi.Count == 0)
        {
            await UcitajPodatkeAsync();
            return Page();
        }

        for (var i = 0; i < Paketi.Count; i++)
        {
            if (Paketi[i].BasePrice < 0)
            {
                ModelState.AddModelError($"Paketi[{i}].BasePrice", "Cijena paketa ne smije biti negativna.");
            }
        }

        if (!ModelState.IsValid)
        {
            await UcitajKorisnikeAsync();
            await UcitajCjenikAsync();
            return Page();
        }

        var packageIds = Paketi.Select(p => p.Id).ToList();
        var paketiDb = await _db.Packages
            .Where(p => packageIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        foreach (var paket in Paketi)
        {
            if (paketiDb.TryGetValue(paket.Id, out var paketDb))
            {
                paketDb.BasePrice = paket.BasePrice;
            }
        }

        await _db.SaveChangesAsync();
        PorukaUspjeha = "Cijene paketa su uspješno spremljene.";

        await UcitajPodatkeAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSpremiCjenikAsync()
    {
        if (StavkeCjenika.Count == 0)
        {
            await UcitajPodatkeAsync();
            return Page();
        }

        for (var i = 0; i < StavkeCjenika.Count; i++)
        {
            if (StavkeCjenika[i].Price < 0)
            {
                ModelState.AddModelError($"StavkeCjenika[{i}].Price", "Cijena stavke ne smije biti negativna.");
            }
        }

        if (!ModelState.IsValid)
        {
            await UcitajKorisnikeAsync();
            await UcitajPaketeAsync();
            return Page();
        }

        var itemIds = StavkeCjenika.Select(s => s.Id).ToList();
        var stavkeDb = await _db.PriceItems
            .Where(s => itemIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        foreach (var stavka in StavkeCjenika)
        {
            if (stavkeDb.TryGetValue(stavka.Id, out var stavkaDb))
            {
                stavkaDb.Price = stavka.Price;
            }
        }

        await _db.SaveChangesAsync();
        PorukaUspjeha = "Cjenik je uspješno spremljen.";

        await UcitajPodatkeAsync();
        return Page();
    }

    private async Task UcitajPodatkeAsync()
    {
        await UcitajKorisnikeAsync();
        await UcitajPaketeAsync();
        await UcitajCjenikAsync();
    }

    private async Task UcitajKorisnikeAsync()
    {
        Korisnici = await _db.AppUsers
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .Select(u => new KorisnikPrikaz
            {
                Id = u.Id,
                PunoIme = u.FirstName + " " + u.LastName,
                Uloga = u.Role,
                IsActive = u.IsActive
            })
            .ToListAsync();
    }

    private async Task UcitajPaketeAsync()
    {
        Paketi = await _db.Packages
            .OrderBy(p => p.Name)
            .Select(p => new PaketUredjivanje
            {
                Id = p.Id,
                Name = p.Name,
                IncludedChildren = p.IncludedChildren,
                BasePrice = p.BasePrice
            })
            .ToListAsync();
    }

    private async Task UcitajCjenikAsync()
    {
        StavkeCjenika = await _db.PriceItems
            .OrderBy(p => p.Type)
            .ThenBy(p => p.Name)
            .Select(p => new CjenikUredjivanje
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type,
                Price = p.Price
            })
            .ToListAsync();
    }

    public class KorisnikPrikaz
    {
        public int Id { get; set; }
        public string PunoIme { get; set; } = string.Empty;
        public string Uloga { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class PaketUredjivanje
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int IncludedChildren { get; set; }
        public decimal BasePrice { get; set; }
    }

    public class CjenikUredjivanje
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
