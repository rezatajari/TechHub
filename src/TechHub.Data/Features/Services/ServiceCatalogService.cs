using Microsoft.EntityFrameworkCore;
using TechHub.Data.Infrastructure;

namespace TechHub.Data.Features.Services;

public class ServiceCatalogService
{
    private readonly AppDbContext _db;

    public ServiceCatalogService(AppDbContext db) => _db = db;

    public IReadOnlyList<ServiceItem> GetAll(string? search = null, int? categoryId = null)
    {
        var query = _db.ServiceItems.AsNoTracking().Include(s => s.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s =>
                s.Code.Contains(term) ||
                s.Name.Contains(term) ||
                s.DefaultDescription.Contains(term));
        }

        if (categoryId.HasValue)
            query = query.Where(s => s.CategoryId == categoryId.Value);

        return query.OrderBy(s => s.Name).ThenBy(s => s.Id).ToList();
    }

    /// <summary>
    /// Adds (Id = 0) or updates a service item. Returns an empty list on success,
    /// or Persian error messages if input is not valid.
    /// </summary>
    public IReadOnlyList<string> Save(ServiceItem input)
    {
        var errors = Validate(input);
        if (errors.Count > 0)
            return errors;

        input.Code = input.Code.Trim();
        input.Name = input.Name.Trim();
        input.DefaultDescription = input.DefaultDescription.Trim();
        input.Unit = input.Unit.Trim();
        input.UpdatedAt = DateTime.Now;

        if (input.Id == 0)
        {
            input.CreatedAt = input.UpdatedAt;
            // EF must not try to insert a detached Category instance from the form.
            input.Category = null;
            _db.ServiceItems.Add(input);
        }
        else
        {
            var existing = _db.ServiceItems.FirstOrDefault(s => s.Id == input.Id);
            if (existing is null)
                return new[] { "سرویس پیدا نشد." };

            input.Category = null;
            _db.Entry(existing).CurrentValues.SetValues(input);
        }

        _db.SaveChanges();
        return Array.Empty<string>();
    }

    public void ToggleActive(int id)
    {
        var service = _db.ServiceItems.FirstOrDefault(s => s.Id == id);
        if (service is null)
            return;

        service.IsActive = !service.IsActive;
        service.UpdatedAt = DateTime.Now;
        _db.SaveChanges();
    }

    private List<string> Validate(ServiceItem input)
    {
        var errors = new List<string>();
        var code = input.Code.Trim();
        var name = input.Name.Trim();

        if (code.Length == 0)
            errors.Add("کد سرویس را وارد کنید.");
        else if (code.Length > 32)
            errors.Add("کد سرویس حداکثر ۳۲ کاراکتر است.");
        else
        {
            var otherCodes = _db.ServiceItems.AsNoTracking()
                .Where(s => s.Id != input.Id)
                .Select(s => s.Code)
                .ToList();

            if (otherCodes.Any(c => string.Equals(c.Trim(), code, StringComparison.OrdinalIgnoreCase)))
                errors.Add("سرویس با این کد قبلاً وجود دارد.");
        }

        if (name.Length == 0)
            errors.Add("نام سرویس را وارد کنید.");
        else if (name.Length > 100)
            errors.Add("نام سرویس حداکثر ۱۰۰ کاراکتر است.");

        if (input.DefaultDescription.Trim().Length > 500)
            errors.Add("توضیح پیش‌فرض حداکثر ۵۰۰ کاراکتر است.");

        if (input.DefaultPriceRial < 0)
            errors.Add("قیمت پیش‌فرض نمی‌تواند منفی باشد.");

        if (input.Unit.Trim().Length > 32)
            errors.Add("واحد حداکثر ۳۲ کاراکتر است.");

        if (input.CategoryId.HasValue && !_db.Categories.Any(c => c.Id == input.CategoryId.Value))
            errors.Add("دسته‌بندی انتخاب‌شده پیدا نشد.");

        return errors;
    }
}
