namespace zinXApp.Models;

public class BirthdayOrder
{
    public int Id { get; set; }

    public int PackageId { get; set; }
    public Package? Package { get; set; }

    public int CreatedByUserId { get; set; }
    public AppUser? CreatedByUser { get; set; }

    public string ReservationLastName { get; set; } = string.Empty;
    public string CelebrantName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int TotalChildren { get; set; }
    public int SocksCount { get; set; }
    public string? KitchenReceiptNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool HasPhysicalDifficulties { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Payment? Payment { get; set; }

    public ICollection<OrderAnimator> OrderAnimators { get; set; } = new List<OrderAnimator>();
    public ICollection<FoodEntry> FoodEntries { get; set; } = new List<FoodEntry>();
    public ICollection<CakeEntry> CakeEntries { get; set; } = new List<CakeEntry>();
    public ICollection<ExtraOptionEntry> ExtraOptionEntries { get; set; } = new List<ExtraOptionEntry>();

    public ExtraCelebrant? ExtraCelebrant { get; set; }
    public ExtraAnimator? ExtraAnimator { get; set; }
}
