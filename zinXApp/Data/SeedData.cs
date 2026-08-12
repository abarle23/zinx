using zinXApp.Models;
using zinXApp.Services;

namespace zinXApp.Data;

/// <summary>
/// Seeds a minimal set of prototype data. PINs are hashed before being stored, never kept in plain text.
/// </summary>
public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        var pinHasher = new PinHasher();

        if (!context.AppUsers.Any())
        {
            context.AppUsers.AddRange(
                new AppUser
                {
                    FirstName = "Ana",
                    LastName = "Animatorica",
                    Role = "Animator",
                    PinHash = pinHasher.Hash("1111"),
                    IsActive = true
                },
                new AppUser
                {
                    FirstName = "Petra",
                    LastName = "Horvat",
                    Role = "Animator",
                    PinHash = pinHasher.Hash("1112"),
                    IsActive = true
                },
                new AppUser
                {
                    FirstName = "Luka",
                    LastName = "Kovačević",
                    Role = "Animator",
                    PinHash = pinHasher.Hash("1113"),
                    IsActive = true
                },
                new AppUser
                {
                    FirstName = "Iva",
                    LastName = "Recepcionerka",
                    Role = "Recepcija",
                    PinHash = pinHasher.Hash("2222"),
                    IsActive = true
                },
                new AppUser
                {
                    FirstName = "Marko",
                    LastName = "Administratorović",
                    Role = "Administrator",
                    PinHash = pinHasher.Hash("3333"),
                    IsActive = true
                });
        }

        UpsertPackages(context);
        UpsertPriceItems(context);

        context.SaveChanges();
    }

    private static void UpsertPackages(ApplicationDbContext context)
    {
        var trazeniPaketi = new List<Package>
        {
            new()
            {
                Name = "Trampoline Pack",
                Category = "Rođendan",
                BasePrice = 215.00m,
                IncludedChildren = 8,
                ExtraChildPrice = 22.50m,
                IsActive = true
            },
            new()
            {
                Name = "Cyber Pack",
                Category = "Rođendan",
                BasePrice = 269.00m,
                IncludedChildren = 8,
                ExtraChildPrice = 27.00m,
                IsActive = true
            },
            new()
            {
                Name = "Adventure Pack",
                Category = "Rođendan",
                BasePrice = 269.00m,
                IncludedChildren = 8,
                ExtraChildPrice = 27.00m,
                IsActive = true
            },
            new()
            {
                Name = "Amazinga Pack",
                Category = "Rođendan",
                BasePrice = 299.00m,
                IncludedChildren = 8,
                ExtraChildPrice = 30.00m,
                IsActive = true
            },
            new()
            {
                Name = "Disco Party",
                Category = "Rođendan",
                BasePrice = 245.00m,
                IncludedChildren = 8,
                ExtraChildPrice = 27.00m,
                IsActive = true
            },
            new()
            {
                Name = "After School Adventure",
                Category = "Rođendan",
                BasePrice = 215.00m,
                IncludedChildren = 8,
                ExtraChildPrice = 27.00m,
                IsActive = true
            }
        };

        var postojeci = context.Packages.ToList();

        var demoNazivi = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Osnovni paket",
            "Standardni paket",
            "Premium paket"
        };

        var zaBrisanje = postojeci
            .Where(p => demoNazivi.Contains(p.Name))
            .ToList();

        if (zaBrisanje.Count > 0)
        {
            context.Packages.RemoveRange(zaBrisanje);
        }

        foreach (var paket in trazeniPaketi)
        {
            var postojeciPaket = postojeci.FirstOrDefault(p => p.Name == paket.Name);

            if (postojeciPaket is null)
            {
                context.Packages.Add(paket);
                continue;
            }

            postojeciPaket.Category = paket.Category;
            postojeciPaket.BasePrice = paket.BasePrice;
            postojeciPaket.IncludedChildren = paket.IncludedChildren;
            postojeciPaket.ExtraChildPrice = paket.ExtraChildPrice;
            postojeciPaket.IsActive = true;
        }
    }

    private static void UpsertPriceItems(ApplicationDbContext context)
    {
        var trazeneCijene = new List<PriceItem>
        {
            new() { Name = "Čarape eventi", Type = "Eventi", Price = 2.70m, IsActive = true },
            new() { Name = "Hrana eventi", Type = "Eventi", Price = 12.00m, IsActive = true },
            new() { Name = "Dječji šampanjac", Type = "Dodatna usluga", Price = 10.00m, IsActive = true },
            new() { Name = "Prskalice", Type = "Dodatna usluga", Price = 8.00m, IsActive = true },
            new() { Name = "Pinjata", Type = "Dodatna usluga", Price = 50.00m, IsActive = true },
            new() { Name = "Maskota", Type = "Dodatna usluga", Price = 50.00m, IsActive = true },
            new() { Name = "Dodatni slavljenik", Type = "Dodatna osoba", Price = 50.00m, IsActive = true },
            new() { Name = "Ledo torta Rođendanska", Type = "Torta", Price = 25.00m, IsActive = true },
            new() { Name = "Ledo torta Čokoladna", Type = "Torta", Price = 25.00m, IsActive = true },
            new() { Name = "Usluge fotografa", Type = "Dodatna usluga", Price = 150.00m, IsActive = true },
            new() { Name = "Dodatni animator po satu", Type = "Dodatna usluga", Price = 15.00m, IsActive = true },
            new() { Name = "Dodatna osoba Trampoline Pack", Type = "Dodatna osoba po paketu", Price = 22.50m, IsActive = true },
            new() { Name = "Dodatna osoba Cyber Pack", Type = "Dodatna osoba po paketu", Price = 27.00m, IsActive = true },
            new() { Name = "Dodatna osoba Adventure Pack", Type = "Dodatna osoba po paketu", Price = 27.00m, IsActive = true },
            new() { Name = "Dodatna osoba Amazinga Pack", Type = "Dodatna osoba po paketu", Price = 30.00m, IsActive = true },
            new() { Name = "Dodatna osoba Disco Party", Type = "Dodatna osoba po paketu", Price = 27.00m, IsActive = true },
            new() { Name = "Dodatna osoba After School Adventure", Type = "Dodatna osoba po paketu", Price = 27.00m, IsActive = true }
        };

        var postojeci = context.PriceItems.ToList();

        var demoNazivi = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Dodatne čarape",
            "Torta",
            "Sok"
        };

        var zaBrisanje = postojeci
            .Where(c => demoNazivi.Contains(c.Name))
            .ToList();

        if (zaBrisanje.Count > 0)
        {
            context.PriceItems.RemoveRange(zaBrisanje);
        }

        foreach (var cijena in trazeneCijene)
        {
            var postojecaCijena = postojeci.FirstOrDefault(c => c.Name == cijena.Name);

            if (postojecaCijena is null)
            {
                context.PriceItems.Add(cijena);
                continue;
            }

            postojecaCijena.Type = cijena.Type;
            postojecaCijena.Price = cijena.Price;
            postojecaCijena.IsActive = true;
        }
    }
}
