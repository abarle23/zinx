namespace zinXApp.Models;

public class RemarisInvoice
{
    public int Id { get; set; }

    public int PaymentId { get; set; }
    public Payment? Payment { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;
}
