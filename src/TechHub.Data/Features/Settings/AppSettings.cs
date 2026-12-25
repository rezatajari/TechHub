namespace TechHub.Data.Features.Settings;

/// <summary>
/// Single settings row (key = "main").
/// </summary>
public class AppSettings
{
    public string Id { get; set; } = "main";
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Provider / brand info
    public string BrandName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // Payment info
    public string PaymentInfo { get; set; } = string.Empty;

    // Invoice defaults (money is integer Rial)
    public long DefaultDiscountRial { get; set; }
    public string DefaultInvoiceNote { get; set; } = string.Empty;
}
