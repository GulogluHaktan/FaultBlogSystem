using FaultBlogSystem.Data;
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Services;

public class CarPartService(ApplicationDbContext dbContext)
{
    public async Task<List<string>> SearchAsync(string? term)
    {
        var search = (term ?? string.Empty).Trim();
        if (search.Length < 1)
        {
            return [];
        }

        var parts = await dbContext.CarParts
            .AsNoTracking()
            .OrderBy(part => part.PartName)
            .Select(part => part.PartName)
            .ToListAsync();

        var foldedSearch = Fold(search);
        return parts
            .Where(part => Fold(part).Contains(foldedSearch, StringComparison.Ordinal))
            .Take(8)
            .ToList();
    }

    private static string Fold(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var letters = decomposed.Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark);
        return new string(letters.ToArray()).Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }
}
