using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using zinXApp.Data;
using zinXApp.Models;

namespace zinXApp.Pages;

public class RecepcijaModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public RecepcijaModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<BirthdayOrder> Narudzbe { get; set; } = new();
    public BirthdayOrder? OdabranaNarudzba { get; set; }
    public string? PorukaUspjeha { get; set; }
    public bool PrikaziObrazacUredivanja { get; set; }
    public string PrijavljenaRecepcija { get; set; } = "Martina Babić";

    [BindProperty]
    public int? EditTotalChildren { get; set; }

    [BindProperty]
    public int? EditSocksCount { get; set; }

    [BindProperty]
    public string? EditKitchenReceiptNumber { get; set; }

    [BindProperty]
    public int? EditHotDogPommesQuantity { get; set; }

    [BindProperty]
    public int? EditNuggetsPommesQuantity { get; set; }

    [BindProperty]
    public int? EditVegeMeniQuantity { get; set; }

    [BindProperty]
    public int? EditRodjendanskaTortaQuantity { get; set; }

    [BindProperty]
    public int? EditRodjendanskaTortaFreeQuantity { get; set; }

    [BindProperty]
    public int? EditCokoladnaTortaQuantity { get; set; }

    [BindProperty]
    public int? EditCokoladnaTortaFreeQuantity { get; set; }

    [BindProperty]
    public int? EditExtraCelebrantCount { get; set; }

    [BindProperty]
    public bool EditExtraCelebrantIsNotCharged { get; set; }

    [BindProperty]
    public int? EditExtraAnimatorCount { get; set; }

    [BindProperty]
    public decimal? EditExtraAnimatorHours { get; set; }

    [BindProperty]
    public bool EditExtraAnimatorIsNotCharged { get; set; }

    [BindProperty]
    public List<string> EditSelectedExtraOptions { get; set; } = new();

    [BindProperty]
    public string? EditNote { get; set; }

    public async Task OnGetAsync(int? id, bool prikaziUredi = false)
    {
        await UcitajNarudzbeAsync();

        if (id.HasValue)
        {
            OdabranaNarudzba = Narudzbe.FirstOrDefault(o => o.Id == id.Value);

            if (OdabranaNarudzba is not null)
            {
                PopuniPoljaZaUredivanje(OdabranaNarudzba);
                PrikaziObrazacUredivanja = prikaziUredi;
            }
        }
    }

    public async Task<IActionResult> OnPostOtvoriAsync(int id)
    {
        var narudzba = await _db.BirthdayOrders.FirstOrDefaultAsync(o => o.Id == id);

        if (narudzba is not null && narudzba.Status == "Spreman za naplatu")
        {
            narudzba.Status = "U naplati";
            await _db.SaveChangesAsync();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostSpremiIzmjeneAsync(int id)
    {
        await UcitajNarudzbeAsync();
        OdabranaNarudzba = Narudzbe.FirstOrDefault(o => o.Id == id);

        if (OdabranaNarudzba is null)
        {
            return RedirectToPage();
        }

        ValidirajIzmjene();

        if (!ModelState.IsValid)
        {
            PrikaziObrazacUredivanja = true;
            return Page();
        }

        var narudzba = await _db.BirthdayOrders
            .Include(o => o.FoodEntries)
            .Include(o => o.CakeEntries)
            .Include(o => o.ExtraCelebrant)
            .Include(o => o.ExtraAnimator)
            .Include(o => o.ExtraOptionEntries)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (narudzba is null)
        {
            return RedirectToPage();
        }

        narudzba.TotalChildren = EditTotalChildren!.Value;
        narudzba.SocksCount = EditSocksCount ?? 0;
        narudzba.KitchenReceiptNumber = OcistiKitchenReceiptNumber(EditKitchenReceiptNumber);
        narudzba.Note = EditNote;

        narudzba.FoodEntries.Clear();

        if ((EditHotDogPommesQuantity ?? 0) > 0)
        {
            narudzba.FoodEntries.Add(new FoodEntry { FoodType = "Hot dog + pomfrit", Quantity = EditHotDogPommesQuantity!.Value, UnitPrice = 0m });
        }

        if ((EditNuggetsPommesQuantity ?? 0) > 0)
        {
            narudzba.FoodEntries.Add(new FoodEntry { FoodType = "Nuggetsi + pomfrit", Quantity = EditNuggetsPommesQuantity!.Value, UnitPrice = 0m });
        }

        if ((EditVegeMeniQuantity ?? 0) > 0)
        {
            narudzba.FoodEntries.Add(new FoodEntry { FoodType = "Vege meni", Quantity = EditVegeMeniQuantity!.Value, UnitPrice = 0m });
        }

        narudzba.CakeEntries.Clear();

        if ((EditRodjendanskaTortaQuantity ?? 0) > 0)
        {
            narudzba.CakeEntries.Add(new CakeEntry
            {
                CakeType = "Rođendanska",
                Quantity = EditRodjendanskaTortaQuantity!.Value,
                FreeQuantity = EditRodjendanskaTortaFreeQuantity ?? 0,
                IsFree = (EditRodjendanskaTortaFreeQuantity ?? 0) > 0,
                UnitPrice = 0m
            });
        }

        if ((EditCokoladnaTortaQuantity ?? 0) > 0)
        {
            narudzba.CakeEntries.Add(new CakeEntry
            {
                CakeType = "Čokoladna",
                Quantity = EditCokoladnaTortaQuantity!.Value,
                FreeQuantity = EditCokoladnaTortaFreeQuantity ?? 0,
                IsFree = (EditCokoladnaTortaFreeQuantity ?? 0) > 0,
                UnitPrice = 0m
            });
        }

        narudzba.ExtraCelebrant = (EditExtraCelebrantCount ?? 0) > 0
            ? new ExtraCelebrant { Quantity = EditExtraCelebrantCount!.Value, IsCharged = !EditExtraCelebrantIsNotCharged, UnitPrice = 0m }
            : null;

        narudzba.ExtraAnimator = (EditExtraAnimatorCount ?? 0) > 0
            ? new ExtraAnimator
            {
                Quantity = EditExtraAnimatorCount!.Value,
                Hours = EditExtraAnimatorHours ?? 0m,
                IsCharged = !EditExtraAnimatorIsNotCharged,
                HourlyRate = 0m
            }
            : null;

        narudzba.ExtraOptionEntries.Clear();

        foreach (var opcija in EditSelectedExtraOptions.Where(o => AnimatorModel.DostupneDodatneOpcije.Contains(o)).Distinct())
        {
            narudzba.ExtraOptionEntries.Add(new ExtraOptionEntry { Name = opcija, Price = 0m, IsSelected = true });
        }

        await _db.SaveChangesAsync();

        await UcitajNarudzbeAsync();
        OdabranaNarudzba = Narudzbe.FirstOrDefault(o => o.Id == id);
        PrikaziObrazacUredivanja = false;
        PorukaUspjeha = "Promjene su uspješno spremljene.";

        if (OdabranaNarudzba is not null)
        {
            PopuniPoljaZaUredivanje(OdabranaNarudzba);
        }

        return Page();
    }

    private void ValidirajIzmjene()
    {
        if (EditTotalChildren is null || EditTotalChildren <= 0)
        {
            ModelState.AddModelError(nameof(EditTotalChildren), "Broj djece je obavezan i mora biti veći od 0.");
        }

        if (EditSocksCount < 0)
        {
            ModelState.AddModelError(nameof(EditSocksCount), "Broj čarapa ne smije biti negativan.");
        }

        if (EditHotDogPommesQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditHotDogPommesQuantity), "Količina ne smije biti negativna.");
        }

        if (EditNuggetsPommesQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditNuggetsPommesQuantity), "Količina ne smije biti negativna.");
        }

        if (EditVegeMeniQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditVegeMeniQuantity), "Količina ne smije biti negativna.");
        }

        if (EditRodjendanskaTortaQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditRodjendanskaTortaQuantity), "Količina ne smije biti negativna.");
        }

        if (EditCokoladnaTortaQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditCokoladnaTortaQuantity), "Količina ne smije biti negativna.");
        }

        if (EditRodjendanskaTortaFreeQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditRodjendanskaTortaFreeQuantity), "Količina ne smije biti negativna.");
        }

        if (EditCokoladnaTortaFreeQuantity < 0)
        {
            ModelState.AddModelError(nameof(EditCokoladnaTortaFreeQuantity), "Količina ne smije biti negativna.");
        }

        if ((EditRodjendanskaTortaFreeQuantity ?? 0) > (EditRodjendanskaTortaQuantity ?? 0))
        {
            ModelState.AddModelError(nameof(EditRodjendanskaTortaFreeQuantity), "Besplatna količina ne smije biti veća od ukupne količine.");
        }

        if ((EditCokoladnaTortaFreeQuantity ?? 0) > (EditCokoladnaTortaQuantity ?? 0))
        {
            ModelState.AddModelError(nameof(EditCokoladnaTortaFreeQuantity), "Besplatna količina ne smije biti veća od ukupne količine.");
        }

        if (EditExtraCelebrantCount < 0)
        {
            ModelState.AddModelError(nameof(EditExtraCelebrantCount), "Broj slavljenika ne smije biti negativan.");
        }

        if (EditExtraAnimatorCount < 0)
        {
            ModelState.AddModelError(nameof(EditExtraAnimatorCount), "Broj animatora ne smije biti negativan.");
        }

        if (EditExtraAnimatorHours < 0)
        {
            ModelState.AddModelError(nameof(EditExtraAnimatorHours), "Broj sati ne smije biti negativan.");
        }
    }

    private void PopuniPoljaZaUredivanje(BirthdayOrder narudzba)
    {
        EditTotalChildren = narudzba.TotalChildren;
        EditSocksCount = narudzba.SocksCount;
        EditKitchenReceiptNumber = narudzba.KitchenReceiptNumber;
        EditHotDogPommesQuantity = narudzba.FoodEntries.FirstOrDefault(f => f.FoodType == "Hot dog + pomfrit")?.Quantity ?? 0;
        EditNuggetsPommesQuantity = narudzba.FoodEntries.FirstOrDefault(f => f.FoodType == "Nuggetsi + pomfrit")?.Quantity ?? 0;
        EditVegeMeniQuantity = narudzba.FoodEntries.FirstOrDefault(f => f.FoodType == "Vege meni")?.Quantity ?? 0;

        var rodjendanska = narudzba.CakeEntries.FirstOrDefault(c => c.CakeType == "Rođendanska");
        EditRodjendanskaTortaQuantity = rodjendanska?.Quantity ?? 0;
        EditRodjendanskaTortaFreeQuantity = rodjendanska?.FreeQuantity ?? 0;

        var cokoladna = narudzba.CakeEntries.FirstOrDefault(c => c.CakeType == "Čokoladna");
        EditCokoladnaTortaQuantity = cokoladna?.Quantity ?? 0;
        EditCokoladnaTortaFreeQuantity = cokoladna?.FreeQuantity ?? 0;

        EditExtraCelebrantCount = narudzba.ExtraCelebrant?.Quantity ?? 0;
        EditExtraCelebrantIsNotCharged = narudzba.ExtraCelebrant is not null && !narudzba.ExtraCelebrant.IsCharged;

        EditExtraAnimatorCount = narudzba.ExtraAnimator?.Quantity ?? 0;
        EditExtraAnimatorHours = narudzba.ExtraAnimator?.Hours ?? 0m;
        EditExtraAnimatorIsNotCharged = narudzba.ExtraAnimator is not null && !narudzba.ExtraAnimator.IsCharged;

        EditSelectedExtraOptions = narudzba.ExtraOptionEntries.Select(e => e.Name).ToList();
        EditNote = narudzba.Note;
    }

    private async Task UcitajNarudzbeAsync()
    {
        Narudzbe = await _db.BirthdayOrders
            .Include(o => o.Package)
            .Include(o => o.OrderAnimators).ThenInclude(a => a.AppUser)
            .Include(o => o.FoodEntries)
            .Include(o => o.CakeEntries)
            .Include(o => o.ExtraCelebrant)
            .Include(o => o.ExtraAnimator)
            .Include(o => o.ExtraOptionEntries)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    private static string? OcistiKitchenReceiptNumber(string? vrijednost)
    {
        return string.IsNullOrWhiteSpace(vrijednost) ? null : vrijednost.Trim();
    }
}


