using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Suciu_Bogdan_Lab2.Models;
using Suciu_Bogdan_Lab2.Models.ViewModels;

namespace Suciu_Bogdan_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Suciu_Bogdan_Lab2Context _context;

    public IndexModel(Suciu_Bogdan_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;
    public CategoryIndexData CategoryData { get; set; } = default!;
    public int CategoryID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        CategoryData = new CategoryIndexData
        {
            Categories = await _context.Category
                .AsNoTracking()
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync()
        };

        Category = CategoryData.Categories.ToList();

        if (id != null)
        {
            CategoryID = id.Value;
            Category? selectedCategory = CategoryData.Categories
                .SingleOrDefault(c => c.ID == id.Value);

            if (selectedCategory != null)
            {
                CategoryData.Books = selectedCategory.BookCategories?
                    .Where(bc => bc.Book != null)
                    .Select(bc => bc.Book!)
                    .OrderBy(b => b.Title)
                    .ToList() ?? Enumerable.Empty<Book>();
            }
        }
    }
}