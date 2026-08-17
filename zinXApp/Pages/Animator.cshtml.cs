using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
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
    public string? ReservationLastName { get; set; }

    [BindProperty]
    public int? PackageId { get; set; }

    [BindProperty]
    public int? TotalChildren { get; set; }

    [BindProperty]
    public int? SocksCount { get; set; }

    [BindProperty]
    public string? BirthdayStartTime { get; set; }

    [BindProperty]
    public string? BirthdayEndTime { get; set; }

    [BindProperty]
    public string? KitchenReceiptNumber { get; set; }

    [BindProperty]
    public int? HotDogPommesQuantity { get; set; }

    [BindProperty]
    public int? NuggetsPommesQuantity { get; set; }

    [BindProperty]
    public int? VegeMeniQuantity { get; set; }

    [BindProperty]
    public int? RodjendanskaTortaQuantity { get; set; }

    [BindProperty]
    public int? RodjendanskaTortaFreeQuantity { get; set; }

    [BindProperty]
    public int? CokoladnaTortaQuantity { get; set; }

    [BindProperty]
    public int? CokoladnaTortaFreeQuantity { get; set; }

    [BindProperty]
    public int? ExtraCelebrantCount { get; set; }

    [BindProperty]
    public bool ExtraCelebrantIsNotCharged { get; set; }

    [BindProperty]
    public int? ExtraAnimatorCount { get; set; }

    [BindProperty]
    public decimal? ExtraAnimatorHours { get; set; }

    [BindProperty]
    public bool ExtraAnimatorIsNotCharged { get; set; }

    [BindProperty]
    public string? Note { get; set; }

    [BindProperty]
    public List<string> SelectedExtraOptions { get; set; } = new();

    public static readonly string[] DostupneDodatneOpcije =
    {
        "Šampanjac", "Pinjata", "Maskota", "Fotograf", "Prskalice"
    };

    public int? EditingOrderId { get; set; }
    public string? PorukaUspjeha { get; set; }
    public string? PorukaGreske { get; set; }
    public string PrijavljeniKorisnik { get; set; } = "Petra Horvat";

    public List<AppUser> DostupniAnimatori { get; set; } = new();
    public List<Package> DostupniPaketi { get; set; } = new();
    public List<BirthdayOrder> AktivniNalozi { get; set; } = new();

    public async Task OnGetAsync(int? id)
    {
        await LoadLookupsAsync();
        await LoadAktivniNaloziAsync();

        if (id.HasValue)
        {
            var narudzba = await UcitajNarudzbuZaUredivanjeAsync(id.Value);

            if (narudzba is not null && MozeAnimatorUredjivati(narudzba.Status))
            {
                UcitajPoljaIzNarudzbe(narudzba);
            }
            else
            {
                PorukaGreske = "Narudžba se više ne može uređivati jer joj je status promijenjen.";
            }
        }
    }

    public async Task<IActionResult> OnPostAsync(int? id, string? akcija)
    {
        await LoadLookupsAsync();
        await LoadAktivniNaloziAsync();
        var spremiKaoNacrt = string.Equals(akcija, "nacrt", StringComparison.OrdinalIgnoreCase);
        var statusZaSpremanje = spremiKaoNacrt ? "U izradi" : "Spreman za naplatu";

        if (!string.IsNullOrWhiteSpace(ReservationLastName))
        {
            ReservationLastName = NormalizirajPrezimeRezervacije(ReservationLastName);
        }

        ValidirajUnos(spremiKaoNacrt);

        if (!ModelState.IsValid)
        {
            EditingOrderId = id;
            return Page();
        }

        if (id.HasValue)
        {
            var narudzba = await UcitajNarudzbuZaUredivanjeAsync(id.Value);

            if (narudzba is null || !MozeAnimatorUredjivati(narudzba.Status))
            {
                PorukaGreske = "Narudžba se više ne može uređivati jer joj je status promijenjen.";
                return Page();
            }

            narudzba.ReservationLastName = ReservationLastName!.Trim();
            narudzba.PackageId = PackageId!.Value;
            narudzba.TotalChildren = TotalChildren!.Value;
            narudzba.SocksCount = SocksCount ?? 0;
            narudzba.StartTime = KreirajVrijeme(BirthdayStartTime);
            narudzba.EndTime = KreirajVrijeme(BirthdayEndTime);
            narudzba.KitchenReceiptNumber = OcistiKitchenReceiptNumber(KitchenReceiptNumber);
            narudzba.Note = Note;
            narudzba.Status = statusZaSpremanje;

            PopuniPovezaneZapise(narudzba);

            await _db.SaveChangesAsync();
            await LoadAktivniNaloziAsync();

            EditingOrderId = narudzba.Id;
            PorukaUspjeha = "Narudžba je uspješno ažurirana.";

            return Page();
        }

        var order = new BirthdayOrder
        {
            PackageId = PackageId!.Value,
            // No login session exists yet; if no animator is selected on draft save,
            // use the first available active animator as technical order owner.
            CreatedByUserId = SelectedAnimatorIds.FirstOrDefault() != 0
                ? SelectedAnimatorIds.First()
                : DostupniAnimatori.Select(a => a.Id).FirstOrDefault(),
            ReservationLastName = ReservationLastName!.Trim(),
            CelebrantName = string.Empty,
            StartTime = KreirajVrijeme(BirthdayStartTime),
            EndTime = KreirajVrijeme(BirthdayEndTime),
            TotalChildren = TotalChildren!.Value,
            SocksCount = SocksCount ?? 0,
            KitchenReceiptNumber = OcistiKitchenReceiptNumber(KitchenReceiptNumber),
            Status = statusZaSpremanje,
            Note = Note,
            CreatedAt = DateTime.UtcNow
        };

        if (order.CreatedByUserId == 0)
        {
            ModelState.AddModelError(nameof(SelectedAnimatorIds), "Nije moguće spremiti nalog jer nema aktivnih animatora.");
            return Page();
        }

        PopuniPovezaneZapise(order);

        _db.BirthdayOrders.Add(order);
        await _db.SaveChangesAsync();
        await LoadAktivniNaloziAsync();

        PorukaUspjeha = "Narudžba rođendana je uspješno spremljena.";
        ModelState.Clear();
        PonistiFormu();

        return Page();
    }

    private void PopuniPovezaneZapise(BirthdayOrder order)
    {
        order.OrderAnimators.Clear();
        foreach (var animatorId in SelectedAnimatorIds.Distinct())
        {
            order.OrderAnimators.Add(new OrderAnimator { AppUserId = animatorId });
        }

        order.FoodEntries.Clear();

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

        order.CakeEntries.Clear();

        if ((RodjendanskaTortaQuantity ?? 0) > 0)
        {
            order.CakeEntries.Add(new CakeEntry
            {
                CakeType = "Rođendanska",
                Quantity = RodjendanskaTortaQuantity!.Value,
                FreeQuantity = RodjendanskaTortaFreeQuantity ?? 0,
                IsFree = (RodjendanskaTortaFreeQuantity ?? 0) > 0,
                UnitPrice = 0m
            });
        }

        if ((CokoladnaTortaQuantity ?? 0) > 0)
        {
            order.CakeEntries.Add(new CakeEntry
            {
                CakeType = "Čokoladna",
                Quantity = CokoladnaTortaQuantity!.Value,
                FreeQuantity = CokoladnaTortaFreeQuantity ?? 0,
                IsFree = (CokoladnaTortaFreeQuantity ?? 0) > 0,
                UnitPrice = 0m
            });
        }

        order.ExtraCelebrant = (ExtraCelebrantCount ?? 0) > 0
            ? new ExtraCelebrant { Quantity = ExtraCelebrantCount!.Value, IsCharged = !ExtraCelebrantIsNotCharged, UnitPrice = 0m }
            : null;

        order.ExtraAnimator = (ExtraAnimatorCount ?? 0) > 0
            ? new ExtraAnimator
            {
                Quantity = ExtraAnimatorCount!.Value,
                Hours = ExtraAnimatorHours ?? 0m,
                IsCharged = !ExtraAnimatorIsNotCharged,
                HourlyRate = 0m
            }
            : null;

        order.ExtraOptionEntries.Clear();

        foreach (var opcija in SelectedExtraOptions.Where(o => DostupneDodatneOpcije.Contains(o)).Distinct())
        {
            order.ExtraOptionEntries.Add(new ExtraOptionEntry { Name = opcija, Price = 0m, IsSelected = true });
        }
    }

    private void ValidirajUnos(bool jeNacrt)
    {
        if (!jeNacrt && SelectedAnimatorIds.Count == 0)
        {
            ModelState.AddModelError(nameof(SelectedAnimatorIds), "Potrebno je odabrati barem jednog animatora.");
        }

        if (string.IsNullOrWhiteSpace(ReservationLastName))
        {
            ModelState.AddModelError(nameof(ReservationLastName), "Prezime rezervacije je obavezno.");
        }

        if (PackageId is null || PackageId <= 0)
        {
            ModelState.AddModelError(nameof(PackageId), "Potrebno je odabrati paket.");
        }

        if (TotalChildren is null || TotalChildren <= 0)
        {
            ModelState.AddModelError(nameof(TotalChildren), "Broj djece je obavezan i mora biti veći od 0.");
        }

        if (SocksCount is null)
        {
            ModelState.AddModelError(nameof(SocksCount), "Broj čarapa je obavezan.");
        }

        if (SocksCount < 0)
        {
            ModelState.AddModelError(nameof(SocksCount), "Broj čarapa ne smije biti negativan.");
        }

        var imaPocetak = TryProcitajVrijeme(BirthdayStartTime, out var pocetak);
        var imaKraj = TryProcitajVrijeme(BirthdayEndTime, out var kraj);

        if (!jeNacrt)
        {
            if (!imaPocetak)
            {
                ModelState.AddModelError(nameof(BirthdayStartTime), "Vrijeme početka rođendana je obavezno.");
            }

            if (!imaKraj)
            {
                ModelState.AddModelError(nameof(BirthdayEndTime), "Vrijeme završetka rođendana je obavezno.");
            }
        }

        if (imaPocetak && imaKraj && kraj <= pocetak)
        {
            ModelState.AddModelError(nameof(BirthdayEndTime), "Vrijeme završetka mora biti nakon vremena početka.");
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

        if (RodjendanskaTortaQuantity < 0)
        {
            ModelState.AddModelError(nameof(RodjendanskaTortaQuantity), "Količina ne smije biti negativna.");
        }

        if (CokoladnaTortaQuantity < 0)
        {
            ModelState.AddModelError(nameof(CokoladnaTortaQuantity), "Količina ne smije biti negativna.");
        }

        if (RodjendanskaTortaFreeQuantity < 0)
        {
            ModelState.AddModelError(nameof(RodjendanskaTortaFreeQuantity), "Količina ne smije biti negativna.");
        }

        if (CokoladnaTortaFreeQuantity < 0)
        {
            ModelState.AddModelError(nameof(CokoladnaTortaFreeQuantity), "Količina ne smije biti negativna.");
        }

        if ((RodjendanskaTortaFreeQuantity ?? 0) > (RodjendanskaTortaQuantity ?? 0))
        {
            ModelState.AddModelError(nameof(RodjendanskaTortaFreeQuantity), "Besplatna količina ne smije biti veća od ukupne količine.");
        }

        if ((CokoladnaTortaFreeQuantity ?? 0) > (CokoladnaTortaQuantity ?? 0))
        {
            ModelState.AddModelError(nameof(CokoladnaTortaFreeQuantity), "Besplatna količina ne smije biti veća od ukupne količine.");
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
        ReservationLastName = null;
        PackageId = null;
        TotalChildren = null;
        SocksCount = null;
        BirthdayStartTime = null;
        BirthdayEndTime = null;
        KitchenReceiptNumber = null;
        HotDogPommesQuantity = null;
        NuggetsPommesQuantity = null;
        VegeMeniQuantity = null;
        RodjendanskaTortaQuantity = null;
        CokoladnaTortaQuantity = null;
        RodjendanskaTortaFreeQuantity = null;
        CokoladnaTortaFreeQuantity = null;
        ExtraCelebrantCount = null;
        ExtraCelebrantIsNotCharged = false;
        ExtraAnimatorCount = null;
        ExtraAnimatorHours = null;
        ExtraAnimatorIsNotCharged = false;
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

    private async Task LoadAktivniNaloziAsync()
    {
        AktivniNalozi = await _db.BirthdayOrders
            .Include(o => o.Package)
            .Include(o => o.OrderAnimators).ThenInclude(a => a.AppUser)
            .Where(o => o.Status == "Spreman za naplatu" || o.Status == "U izradi")
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    private async Task<BirthdayOrder?> UcitajNarudzbuZaUredivanjeAsync(int id)
    {
        return await _db.BirthdayOrders
            .Include(o => o.OrderAnimators)
            .Include(o => o.FoodEntries)
            .Include(o => o.CakeEntries)
            .Include(o => o.ExtraCelebrant)
            .Include(o => o.ExtraAnimator)
            .Include(o => o.ExtraOptionEntries)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    private void UcitajPoljaIzNarudzbe(BirthdayOrder narudzba)
    {
        EditingOrderId = narudzba.Id;
        SelectedAnimatorIds = narudzba.OrderAnimators.Select(a => a.AppUserId).ToList();
        ReservationLastName = narudzba.ReservationLastName;
        PackageId = narudzba.PackageId;
        TotalChildren = narudzba.TotalChildren;
        SocksCount = narudzba.SocksCount;
        BirthdayStartTime = FormatirajVrijeme(narudzba.StartTime);
        BirthdayEndTime = FormatirajVrijeme(narudzba.EndTime);
        KitchenReceiptNumber = narudzba.KitchenReceiptNumber;
        HotDogPommesQuantity = narudzba.FoodEntries.FirstOrDefault(f => f.FoodType == "Hot dog + pomfrit")?.Quantity ?? 0;
        NuggetsPommesQuantity = narudzba.FoodEntries.FirstOrDefault(f => f.FoodType == "Nuggetsi + pomfrit")?.Quantity ?? 0;
        VegeMeniQuantity = narudzba.FoodEntries.FirstOrDefault(f => f.FoodType == "Vege meni")?.Quantity ?? 0;

        var rodjendanska = narudzba.CakeEntries.FirstOrDefault(c => c.CakeType == "Rođendanska");
        RodjendanskaTortaQuantity = rodjendanska?.Quantity ?? 0;
        RodjendanskaTortaFreeQuantity = rodjendanska?.FreeQuantity ?? 0;

        var cokoladna = narudzba.CakeEntries.FirstOrDefault(c => c.CakeType == "Čokoladna");
        CokoladnaTortaQuantity = cokoladna?.Quantity ?? 0;
        CokoladnaTortaFreeQuantity = cokoladna?.FreeQuantity ?? 0;

        ExtraCelebrantCount = narudzba.ExtraCelebrant?.Quantity ?? 0;
        ExtraCelebrantIsNotCharged = narudzba.ExtraCelebrant is not null && !narudzba.ExtraCelebrant.IsCharged;

        ExtraAnimatorCount = narudzba.ExtraAnimator?.Quantity ?? 0;
        ExtraAnimatorHours = narudzba.ExtraAnimator?.Hours ?? 0m;
        ExtraAnimatorIsNotCharged = narudzba.ExtraAnimator is not null && !narudzba.ExtraAnimator.IsCharged;

        SelectedExtraOptions = narudzba.ExtraOptionEntries.Select(e => e.Name).ToList();
        Note = narudzba.Note;
    }

    private static bool MozeAnimatorUredjivati(string? status)
    {
        return status == "U izradi" || status == "Spreman za naplatu";
    }

    private static string? OcistiKitchenReceiptNumber(string? vrijednost)
    {
        return string.IsNullOrWhiteSpace(vrijednost) ? null : vrijednost.Trim();
    }

    private static string NormalizirajPrezimeRezervacije(string vrijednost)
    {
        var ocisceno = vrijednost.Trim();

        if (ocisceno.Length == 0)
        {
            return ocisceno;
        }

        var prvoSlovo = ocisceno[..1];
        var ostatak = ocisceno.Length > 1 ? ocisceno[1..] : string.Empty;
        return CultureInfo.CurrentCulture.TextInfo.ToUpper(prvoSlovo) + ostatak;
    }

    private static bool TryProcitajVrijeme(string? vrijednost, out TimeSpan vrijeme)
    {
        if (string.IsNullOrWhiteSpace(vrijednost))
        {
            vrijeme = default;
            return false;
        }

        return TimeSpan.TryParse(vrijednost, out vrijeme);
    }

    private static DateTime KreirajVrijeme(string? vrijednost)
    {
        return TryProcitajVrijeme(vrijednost, out var vrijeme)
            ? DateTime.Today.Add(vrijeme)
            : DateTime.MinValue;
    }

    private static string? FormatirajVrijeme(DateTime vrijeme)
    {
        return vrijeme == DateTime.MinValue ? null : vrijeme.ToString("HH:mm");
    }
}
