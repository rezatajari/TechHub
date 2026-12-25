using Microsoft.EntityFrameworkCore;
using TechHub.Data.Infrastructure;

namespace TechHub.Data.Features.Categories;

public class CategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db) => _db = db;

    public IReadOnlyList<Category> GetAll()
    {
        return _db.Categories.AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Id)
            .ToList();
    }

    /// <summary>
    /// Adds (Id = 0) or updates a category. Returns an empty list on success,
    /// or Persian error messages if input is not valid.
    /// </summary>
    public IReadOnlyList<string> Save(Category input)
    {
        var errors = Validate(input);
        if (errors.Count > 0)
            return errors;

        input.Name = input.Name.Trim();
        input.UpdatedAt = DateTime.Now;

        if (input.Id == 0)
        {
            input.CreatedAt = input.UpdatedAt;
            _db.Categories.Add(input);
        }
        else
        {
            var existing = _db.Categories.FirstOrDefault(c => c.Id == input.Id);
            if (existing is null)
                return new[] { "دسته‌بندی پیدا نشد." };

            _db.Entry(existing).CurrentValues.SetValues(input);
        }

        _db.SaveChanges();
        return Array.Empty<string>();
    }

    public void ToggleActive(int id)
    {
        var category = _db.Categories.FirstOrDefault(c => c.Id == id);
        if (category is null)
            return;

        category.IsActive = !category.IsActive;
        category.UpdatedAt = DateTime.Now;
        _db.SaveChanges();
    }

    private List<string> Validate(Category input)
    {
        var errors = new List<string>();
        var name = input.Name.Trim();

        if (name.Length == 0)
            errors.Add("نام دسته‌بندی را وارد کنید.");
        else if (name.Length > 100)
            errors.Add("نام دسته‌بندی حداکثر ۱۰۰ کاراکتر است.");
        else
        {
            var otherNames = _db.Categories.AsNoTracking()
                .Where(c => c.Id != input.Id)
                .Select(c => c.Name)
                .ToList();

            if (otherNames.Any(n => string.Equals(n.Trim(), name, StringComparison.OrdinalIgnoreCase)))
                errors.Add("دسته‌بندی با این نام قبلاً وجود دارد.");
        }

        if (input.SortOrder < 0)
            errors.Add("ترتیب نمایش نمی‌تواند منفی باشد.");

        return errors;
    }
}
