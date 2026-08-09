namespace zinXApp.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string PinHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<BirthdayOrder> BirthdayOrders { get; set; } = new List<BirthdayOrder>();
}
