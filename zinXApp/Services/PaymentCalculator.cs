using zinXApp.Models;

namespace zinXApp.Services;

public static class PaymentCalculator
{
    private static readonly Dictionary<string, string> OptionPriceNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Šampanjac"] = "Dječji šampanjac",
        ["Prskalice"] = "Prskalice",
        ["Pinjata"] = "Pinjata",
        ["Maskota"] = "Maskota",
        ["Fotograf"] = "Usluge fotografa"
    };

    private static readonly Dictionary<string, string> OptionPreviewNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Šampanjac"] = "Šampanjac",
        ["Prskalice"] = "Prskalice",
        ["Pinjata"] = "Pinjata",
        ["Maskota"] = "Maskota",
        ["Fotograf"] = "Fotograf"
    };

    public static PaymentCalculation Calculate(
        BirthdayOrder order,
        IReadOnlyDictionary<string, decimal> prices,
        decimal discountPercent,
        decimal deposit)
    {
        var package = order.Package ?? throw new InvalidOperationException("Narudžba nema odabrani paket.");
        var chargedExtraCelebrants = order.ExtraCelebrant?.IsCharged == true
            ? order.ExtraCelebrant.Quantity
            : 0;
        var additionalPersons = Math.Max(order.TotalChildren - package.IncludedChildren - chargedExtraCelebrants, 0);
        var additionalPersonUnitPrice = Price(prices, $"Dodatna osoba {package.Name}");
        var additionalPersonCharge = Money(additionalPersons * additionalPersonUnitPrice);

        var socksQuantity = Math.Max(order.SocksCount, 0);
        var socksUnitPrice = Price(prices, "Čarape eventi");
        var socksCharge = Money(socksQuantity * socksUnitPrice);

        var foodQuantity = order.FoodEntries.Sum(entry => Math.Max(entry.Quantity, 0));
        var foodUnitPrice = Price(prices, "Hrana eventi");
        var foodCharge = Money(foodQuantity * foodUnitPrice);

        var extraCelebrantCharge = Money(chargedExtraCelebrants * Price(prices, "Dodatni slavljenik"));
        var extraAnimatorHours = order.ExtraAnimator?.IsCharged == true
            ? order.ExtraAnimator.Quantity * order.ExtraAnimator.Hours
            : 0m;
        var extraAnimatorCharge = Money(extraAnimatorHours * Price(prices, "Dodatni animator po satu"));

        var birthdayBase = Money(
            package.BasePrice
            + additionalPersonCharge
            + extraCelebrantCharge
            + extraAnimatorCharge);
        var discountAmount = Money(birthdayBase * discountPercent / 100m);
        var amountAfterDiscount = Money(birthdayBase - discountAmount);
        var amountAfterDeposit = Money(amountAfterDiscount - deposit);

        var chargedCakeQuantity = 0;
        var cakesTotal = 0m;
        foreach (var cake in order.CakeEntries)
        {
            var quantity = Math.Max(cake.Quantity - cake.FreeQuantity, 0);
            var priceName = cake.CakeType == "Čokoladna"
                ? "Ledo torta Čokoladna"
                : "Ledo torta Rođendanska";

            chargedCakeQuantity += quantity;
            cakesTotal += quantity * Price(prices, priceName);
        }

        cakesTotal = Money(cakesTotal);

        var optionItems = order.ExtraOptionEntries
            .Where(option => option.IsSelected && OptionPriceNames.ContainsKey(option.Name))
            .Select(option => new RemarisPreviewItem(
                OptionPreviewNames[option.Name],
                1m,
                Price(prices, OptionPriceNames[option.Name])))
            .ToList();
        var additionalOptionsTotal = Money(optionItems.Sum(item => item.Total));
        var amBirthdayAmount = Money(amountAfterDeposit - socksCharge - foodCharge);

        if (amBirthdayAmount < 0m)
        {
            throw new InvalidOperationException("Iznos stavke AM rođendan ne smije biti negativan. Smanjite akontaciju ili provjerite količine čarapa i hrane.");
        }

        var finalAmount = Money(amountAfterDeposit + cakesTotal + additionalOptionsTotal);

        var previewItems = new List<RemarisPreviewItem>
        {
            new("Čarape eventi", socksQuantity, socksUnitPrice),
            new("Hrana eventi", foodQuantity, foodUnitPrice)
        };

        previewItems.Add(new RemarisPreviewItem("AM rođendan", 1m, amBirthdayAmount));

        if (chargedCakeQuantity > 0)
        {
            previewItems.Add(new RemarisPreviewItem(
                "Torta",
                chargedCakeQuantity,
                Money(cakesTotal / chargedCakeQuantity)));
        }

        previewItems.AddRange(optionItems);

        return new PaymentCalculation
        {
            PackagePrice = package.BasePrice,
            IncludedPersons = package.IncludedChildren,
            TotalChildren = order.TotalChildren,
            ChargedAdditionalPersons = additionalPersons,
            AdditionalPersonUnitPrice = additionalPersonUnitPrice,
            AdditionalPersonCharge = additionalPersonCharge,
            SocksQuantity = socksQuantity,
            SocksCharge = socksCharge,
            FoodQuantity = foodQuantity,
            FoodCharge = foodCharge,
            ChargedExtraCelebrants = chargedExtraCelebrants,
            ExtraCelebrantCharge = extraCelebrantCharge,
            ExtraAnimatorHours = extraAnimatorHours,
            ExtraAnimatorCharge = extraAnimatorCharge,
            SubtotalBeforeDiscount = birthdayBase,
            DiscountPercent = discountPercent,
            DiscountAmount = discountAmount,
            AmountAfterDiscount = amountAfterDiscount,
            AmountAfterDeposit = amountAfterDeposit,
            Deposit = deposit,
            CakesTotal = cakesTotal,
            AdditionalOptionsTotal = additionalOptionsTotal,
            FinalAmount = finalAmount,
            RemarisItems = previewItems
        };
    }

    private static decimal Price(IReadOnlyDictionary<string, decimal> prices, string name)
    {
        if (!prices.TryGetValue(name, out var price))
        {
            throw new InvalidOperationException($"Nedostaje cjenovna stavka: {name}.");
        }

        return price;
    }

    private static decimal Money(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}

public sealed class PaymentCalculation
{
    public decimal PackagePrice { get; init; }
    public int IncludedPersons { get; init; }
    public int TotalChildren { get; init; }
    public int ChargedAdditionalPersons { get; init; }
    public decimal AdditionalPersonUnitPrice { get; init; }
    public decimal AdditionalPersonCharge { get; init; }
    public int SocksQuantity { get; init; }
    public decimal SocksCharge { get; init; }
    public int FoodQuantity { get; init; }
    public decimal FoodCharge { get; init; }
    public int ChargedExtraCelebrants { get; init; }
    public decimal ExtraCelebrantCharge { get; init; }
    public decimal ExtraAnimatorHours { get; init; }
    public decimal ExtraAnimatorCharge { get; init; }
    public decimal SubtotalBeforeDiscount { get; init; }
    public decimal DiscountPercent { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal AmountAfterDiscount { get; init; }
    public decimal AmountAfterDeposit { get; init; }
    public decimal Deposit { get; init; }
    public decimal CakesTotal { get; init; }
    public decimal AdditionalOptionsTotal { get; init; }
    public decimal FinalAmount { get; init; }
    public IReadOnlyList<RemarisPreviewItem> RemarisItems { get; init; } = Array.Empty<RemarisPreviewItem>();
}

public sealed record RemarisPreviewItem(string Name, decimal Quantity, decimal UnitPrice)
{
    public decimal Total => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}