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
        if (context.AppUsers.Any() || context.Packages.Any() || context.PriceItems.Any())
        {
            return;
        }

        var pinHasher = new PinHasher();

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

        context.Packages.AddRange(
            new Package
            {
                Name = "Osnovni paket",
                Category = "Rođendan",
                BasePrice = 100m,
                IncludedChildren = 10,
                ExtraChildPrice = 8m,
                IsActive = true
            },
            new Package
            {
                Name = "Standardni paket",
                Category = "Rođendan",
                BasePrice = 150m,
                IncludedChildren = 15,
                ExtraChildPrice = 8m,
                IsActive = true
            },
            new Package
            {
                Name = "Premium paket",
                Category = "Rođendan",
                BasePrice = 220m,
                IncludedChildren = 20,
                ExtraChildPrice = 9m,
                IsActive = true
            });

        context.PriceItems.AddRange(
            new PriceItem { Name = "Dodatne čarape", Type = "Dodatak", Price = 3m, IsActive = true },
            new PriceItem { Name = "Torta", Type = "Hrana", Price = 25m, IsActive = true },
            new PriceItem { Name = "Sok", Type = "Piće", Price = 2m, IsActive = true });

        context.SaveChanges();
    }
}
