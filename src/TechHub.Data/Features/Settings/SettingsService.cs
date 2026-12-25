using Microsoft.EntityFrameworkCore;
using TechHub.Data.Infrastructure;

namespace TechHub.Data.Features.Settings;

public class SettingsService
{
    private const string MainId = "main";

    private readonly AppDbContext _db;

    public SettingsService(AppDbContext db) => _db = db;

    /// <summary>Returns the single settings row, or defaults for first run.</summary>
    public AppSettings Get()
    {
        return _db.Settings.AsNoTracking().FirstOrDefault(s => s.Id == MainId)
               ?? new AppSettings { Id = MainId };
    }

    /// <summary>
    /// Validates and saves settings. Returns an empty list on success,
    /// or Persian error messages if input is not valid.
    /// </summary>
    public IReadOnlyList<string> Save(AppSettings input)
    {
        var errors = Validate(input);
        if (errors.Count > 0)
            return errors;

        input.Id = MainId;
        input.BrandName = input.BrandName.Trim();
        input.OwnerName = input.OwnerName.Trim();
        input.Phone = input.Phone.Trim();
        input.Address = input.Address.Trim();
        input.PaymentInfo = input.PaymentInfo.Trim();
        input.DefaultInvoiceNote = input.DefaultInvoiceNote.Trim();
        input.UpdatedAt = DateTime.Now;

        var current = _db.Settings.FirstOrDefault(s => s.Id == MainId);
        if (current is null)
            _db.Settings.Add(input);
        else
            _db.Entry(current).CurrentValues.SetValues(input);

        _db.SaveChanges();
        return Array.Empty<string>();
    }

    private static List<string> Validate(AppSettings s)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(s.BrandName))
            errors.Add("نام کسب‌وکار را وارد کنید.");
        else if (s.BrandName.Trim().Length > 100)
            errors.Add("نام کسب‌وکار حداکثر ۱۰۰ کاراکتر است.");

        if (s.OwnerName.Trim().Length > 100)
            errors.Add("نام ارائه‌دهنده حداکثر ۱۰۰ کاراکتر است.");

        if (!string.IsNullOrWhiteSpace(s.Phone) &&
            !s.Phone.All(c => char.IsDigit(c) || c is '+' or '-' or ' ' or '(' or ')'))
            errors.Add("شماره تلفن فقط می‌تواند شامل اعداد، فاصله، +، - و پرانتز باشد.");

        if (s.Address.Trim().Length > 500)
            errors.Add("آدرس حداکثر ۵۰۰ کاراکتر است.");

        if (s.PaymentInfo.Trim().Length > 500)
            errors.Add("اطلاعات پرداخت حداکثر ۵۰۰ کاراکتر است.");

        if (s.DefaultDiscountRial < 0)
            errors.Add("تخفیف پیش‌فرض نمی‌تواند منفی باشد.");

        if (s.DefaultInvoiceNote.Trim().Length > 1000)
            errors.Add("توضیح پیش‌فرض فاکتور حداکثر ۱۰۰۰ کاراکتر است.");

        return errors;
    }
}
