namespace zinXApp.Models;

public class FoodEntry
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public string FoodType { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
