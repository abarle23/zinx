namespace zinXApp.Models;

public class ExtraOptionEntry
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsSelected { get; set; }
}
