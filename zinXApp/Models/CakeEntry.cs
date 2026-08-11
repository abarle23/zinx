namespace zinXApp.Models;

public class CakeEntry
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public string CakeType { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int FreeQuantity { get; set; }
    public bool IsFree { get; set; }
    public decimal UnitPrice { get; set; }
}
