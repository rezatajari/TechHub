using Microsoft.EntityFrameworkCore;
using TechHub.Data.Infrastructure;

namespace TechHub.Data.Features.Customers;

public class CustomerService
{
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db) => _db = db;

    public IReadOnlyList<Customer> GetAll(string? search = null, bool includeArchived = false)
    {
        var query = _db.Customers.AsNoTracking().AsQueryable();

        if (!includeArchived)
            query = query.Where(c => !c.IsArchived);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = NormalizeDigits(search.Trim());
            query = query.Where(c =>
                c.Name.Contains(term) ||
                c.Phone.Contains(term) ||
                c.Notes.Contains(term));
        }

        return query.OrderBy(c => c.Name).ThenBy(c => c.Id).ToList();
    }

    /// <summary>
    /// Adds (Id = 0) or updates a customer. Returns an empty list on success,
    /// or Persian error messages if input is not valid.
    /// </summary>
    public IReadOnlyList<string> Save(Customer input)
    {
        input.Name = input.Name.Trim();
        input.Phone = NormalizeDigits(input.Phone.Trim());
        input.Notes = input.Notes.Trim();

        var errors = Validate(input);
        if (errors.Count > 0)
            return errors;

        input.UpdatedAt = DateTime.Now;

        if (input.Id == 0)
        {
            input.CreatedAt = input.UpdatedAt;
            _db.Customers.Add(input);
        }
        else
        {
            var existing = _db.Customers.FirstOrDefault(c => c.Id == input.Id);
            if (existing is null)
                return new[] { "مشتری پیدا نشد." };

            _db.Entry(existing).CurrentValues.SetValues(input);
        }

        _db.SaveChanges();
        return Array.Empty<string>();
    }

    public void Archive(int id)
    {
        var customer = _db.Customers.FirstOrDefault(c => c.Id == id);
        if (customer is null || customer.IsArchived)
            return;

        customer.IsArchived = true;
        customer.UpdatedAt = DateTime.Now;
        _db.SaveChanges();
    }

    private static List<string> Validate(Customer input)
    {
        var errors = new List<string>();

        if (input.Name.Length == 0)
            errors.Add("نام مشتری را وارد کنید.");
        else if (input.Name.Length > 100)
            errors.Add("نام مشتری حداکثر ۱۰۰ کاراکتر است.");

        if (input.Phone.Length > 32)
        {
            errors.Add("شماره تلفن حداکثر ۳۲ کاراکتر است.");
        }
        else if (input.Phone.Length > 0)
        {
            if (!input.Phone.All(c => c is >= '0' and <= '9' || c is '+' or '-' or ' ' or '(' or ')'))
            {
                errors.Add("شماره تلفن فقط می‌تواند شامل اعداد، فاصله، +، - و پرانتز باشد.");
            }
            else
            {
                var digitCount = input.Phone.Count(c => c is >= '0' and <= '9');
                if (digitCount < 7 || digitCount > 15)
                    errors.Add("شماره تلفن باید بین ۷ تا ۱۵ رقم داشته باشد.");
            }
        }

        if (input.Notes.Length > 1000)
            errors.Add("یادداشت مشتری حداکثر ۱۰۰۰ کاراکتر است.");

        return errors;
    }

    private static string NormalizeDigits(string value)
    {
        return string.Concat(value.Select(c => c switch
        {
            >= '۰' and <= '۹' => (char)('0' + (c - '۰')),
            >= '٠' and <= '٩' => (char)('0' + (c - '٠')),
            _ => c
        }));
    }
}
