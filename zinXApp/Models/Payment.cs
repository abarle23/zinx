namespace zinXApp.Models;

public class Payment
{
    public int Id { get; set; }

    public int BirthdayOrderId { get; set; }
    public BirthdayOrder? BirthdayOrder { get; set; }

    public decimal Deposit { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime? PaidAt { get; set; }

    public ICollection<RemarisInvoice> RemarisInvoices { get; set; } = new List<RemarisInvoice>();
}
