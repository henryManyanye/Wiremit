namespace Wiremit.Models;

public class Transfer
{
    public string id { get; set; }
    public string customerId { get; set; }
    public string recipientId { get; set; }
    public decimal amount { get; set; }
}
