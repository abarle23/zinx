namespace zinXApp.Models;

public class Package
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int IncludedChildren { get; set; }
    public decimal ExtraChildPrice { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BirthdayOrder> BirthdayOrders { get; set; } = new List<BirthdayOrder>();
}
