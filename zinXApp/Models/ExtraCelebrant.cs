namespace zinXApp.Models;

public class ExtraCelebrant
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public int Quantity { get; set; }
    public bool IsCharged { get; set; }
    public decimal UnitPrice { get; set; }
}
