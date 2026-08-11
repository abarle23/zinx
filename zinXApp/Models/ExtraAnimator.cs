namespace zinXApp.Models;

public class ExtraAnimator
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public int Quantity { get; set; }
    public decimal Hours { get; set; }
    public bool IsAnnounced { get; set; }
    public bool IsCharged { get; set; }
    public decimal HourlyRate { get; set; }
}
