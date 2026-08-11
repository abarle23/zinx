using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using zinXApp.Data;
using zinXApp.Models;

namespace zinXApp.Pages;

public class AnimatorModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public AnimatorModel(ApplicationDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public List<int> SelectedAnimatorIds { get; set; } = new();

    [BindProperty]
    public int? PackageId { get; set; }

    [BindProperty]
    public int? TotalChildren { get; set; }

    [BindProperty]
    public int? SocksCount { get; set; }

    [BindProperty]
    public int? HotDogPommesQuantity { get; set; }

    [BindProperty]
    public int? NuggetsPommesQuantity { get; set; }

    [BindProperty]
    public int? VegeMeniQuantity { get; set; }

    [BindProperty]
    public string? CakeType { get; set; }

    [BindProperty]
    public bool CakeIsFree { get; set; }

    [BindProperty]
    public int? ExtraCelebrantCount { get; set; }

    [BindProperty]
    public bool ExtraCelebrantIsCharged { get; set; }

    [BindProperty]
    public int? ExtraAnimatorCount { get; set; }

    [BindProperty]
    public decimal? ExtraAnimatorHours { get; set; }

    [BindProperty]
    public bool ExtraAnimatorIsCharged { get; set; }

    [BindProperty]
    public string? Note { get; set; }

    [BindProperty]
    public List<string> SelectedExtraOptions { get; set; } = new();

    public static readonly string[] DostupneDodatneOpcije =
    {
        "Šampanjac", "Pinjata", "Maskota", "Fotograf", "Prskalice"
    };

    public string? PorukaUspjeha { get; set; }

    public List<AppUser> DostupniAnimatori { get; set; } = new();
    public List<Package> DostupniPaketi { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadLookupsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadLookupsAsync();
        ValidirajUnos();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var order = new BirthdayOrder
        {
            PackageId = PackageId!.Value,
            // No login session exists yet; the first selected animator is recorded as the order's author.
            CreatedByUserId = SelectedAnimatorIds[0],
            ReservationLastName = string.Empty,
            CelebrantName = string.Empty,
            StartTime = DateTime.Now,
            EndTime = DateTime.Now,
            TotalChildren = TotalChildren!.Value,
            SocksCount = SocksCount ?? 0,
            Status = "U izradi",
            Note = Note,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var animatorId in SelectedAnimatorIds.Distinct())
        {
            order.OrderAnimators.Add(new OrderAnimator { AppUserId = animatorId });
        }

        if ((HotDogPommesQuantity ?? 0) > 0)
        {
            order.FoodEntries.Add(new FoodEntry { FoodType = "Hot dog + pomfrit", Quantity = HotDogPommesQuantity!.Value, UnitPrice = 0m });
        }

        if ((NuggetsPommesQuantity ?? 0) > 0)
        {
            order.FoodEntries.Add(new FoodEntry { FoodType = "Nuggetsi + pomfrit", Quantity = NuggetsPommesQuantity!.Value, UnitPrice = 0m });
        }

        if ((VegeMeniQuantity ?? 0) > 0)
        {
            order.FoodEntries.Add(new FoodEntry { FoodType = "Vege meni", Quantity = VegeMeniQuantity!.Value, UnitPrice = 0m });
        }

        if (!string.IsNullOrWhiteSpace(CakeType))
        {
            order.CakeEntries.Add(new CakeEntry { CakeType = CakeType, Quantity = 1, IsFree = CakeIsFree, UnitPrice = 0m });
        }

        if ((ExtraCelebrantCount ?? 0) > 0)
        {
            order.ExtraCelebrant = new ExtraCelebrant { Quantity = ExtraCelebrantCount!.Value, IsCharged = ExtraCelebrantIsCharged, UnitPrice = 0m };
        }

        if ((ExtraAnimatorCount ?? 0) > 0)
        {
            order.ExtraAnimator = new ExtraAnimator
            {
                Quantity = ExtraAnimatorCount!.Value,
                Hours = ExtraAnimatorHours ?? 0m,
                IsCharged = ExtraAnimatorIsCharged,
                HourlyRate = 0m
            };
        }

        foreach (var opcija in SelectedExtraOptions.Where(o => DostupneDodatneOpcije.Contains(o)).Distinct())
        {
            order.ExtraOptionEntries.Add(new ExtraOptionEntry { Name = opcija, Price = 0m, IsSelected = true });
        }

        _db.BirthdayOrders.Add(order);
        await _db.SaveChangesAsync();

        PorukaUspjeha = "Narudžba rođendana je uspješno spremljena.";
        ModelState.Clear();
        PonistiFormu();

        return Page();
    }

    private void ValidirajUnos()
    {
        if (SelectedAnimatorIds.Count == 0)
        {
            ModelState.AddModelError(nameof(SelectedAnimatorIds), "Potrebno je odabrati barem jednog animatora.");
        }

        if (PackageId is null || PackageId <= 0)
        {
            ModelState.AddModelError(nameof(PackageId), "Potrebno je odabrati paket.");
        }

        if (TotalChildren is null || TotalChildren <= 0)
        {
            ModelState.AddModelError(nameof(TotalChildren), "Broj djece je obavezan i mora biti veći od 0.");
        }

        if (SocksCount < 0)
        {
            ModelState.AddModelError(nameof(SocksCount), "Broj čarapa ne smije biti negativan.");
        }

        if (HotDogPommesQuantity < 0)
        {
            ModelState.AddModelError(nameof(HotDogPommesQuantity), "Količina ne smije biti negativna.");
        }

        if (NuggetsPommesQuantity < 0)
        {
            ModelState.AddModelError(nameof(NuggetsPommesQuantity), "Količina ne smije biti negativna.");
        }

        if (VegeMeniQuantity < 0)
        {
            ModelState.AddModelError(nameof(VegeMeniQuantity), "Količina ne smije biti negativna.");
        }

        if (ExtraCelebrantCount < 0)
        {
            ModelState.AddModelError(nameof(ExtraCelebrantCount), "Broj slavljenika ne smije biti negativan.");
        }

        if (ExtraAnimatorCount < 0)
        {
            ModelState.AddModelError(nameof(ExtraAnimatorCount), "Broj animatora ne smije biti negativan.");
        }

        if (ExtraAnimatorHours < 0)
        {
            ModelState.AddModelError(nameof(ExtraAnimatorHours), "Broj sati ne smije biti negativan.");
        }
    }

    private void PonistiFormu()
    {
        SelectedAnimatorIds = new List<int>();
        PackageId = null;
        TotalChildren = null;
        SocksCount = null;
        HotDogPommesQuantity = null;
        NuggetsPommesQuantity = null;
        VegeMeniQuantity = null;
        CakeType = null;
        CakeIsFree = false;
        ExtraCelebrantCount = null;
        ExtraCelebrantIsCharged = false;
        ExtraAnimatorCount = null;
        ExtraAnimatorHours = null;
        ExtraAnimatorIsCharged = false;
        Note = null;
        SelectedExtraOptions = new List<string>();
    }

    private async Task LoadLookupsAsync()
    {
        DostupniAnimatori = await _db.AppUsers
            .Where(u => u.Role == "Animator" && u.IsActive)
            .OrderBy(u => u.FirstName)
            .ToListAsync();

        DostupniPaketi = await _db.Packages
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}
