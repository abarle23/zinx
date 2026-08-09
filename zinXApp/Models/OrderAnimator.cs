namespace zinXApp.Models;

/// <summary>
/// Links an AppUser as an assigned animator on a BirthdayOrder.
/// </summary>
public class OrderAnimator
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public int AppUserId { get; set; }
    public AppUser? AppUser { get; set; }
}
