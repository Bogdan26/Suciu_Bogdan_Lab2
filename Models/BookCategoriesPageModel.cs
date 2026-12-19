using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Suciu_Bogdan_Lab2.Models;

namespace Suciu_Bogdan_Lab2.Models
{
    public class BookCategoriesPageModel : PageModel
    {
        public List<AssignedCategoryData> AssignedCategoryDataList { get; set; } = new();

        public void PopulateAssignedCategoryData(Suciu_Bogdan_Lab2Context context, Book book)
        {
            var allCategories = context.Category.AsNoTracking().ToList();
            var bookCategories = new HashSet<int>(
                book.BookCategories?.Select(c => c.CategoryID) ?? Enumerable.Empty<int>());

            AssignedCategoryDataList = allCategories.Select(cat => new AssignedCategoryData
            {
                CategoryID = cat.ID,
                Name = cat.CategoryName,
                Assigned = bookCategories.Contains(cat.ID)
            }).ToList();
        }

        public void UpdateBookCategories(Suciu_Bogdan_Lab2Context context, string[]? selectedCategories, Book bookToUpdate)
        {
            bookToUpdate.BookCategories ??= new List<BookCategory>();

            if (selectedCategories == null)
            {
                var toRemoveAll = bookToUpdate.BookCategories.ToList();
                foreach (var item in toRemoveAll)
                {
                    context.Remove(item);
                }
                bookToUpdate.BookCategories.Clear();
                return;
            }

            var selectedCategoriesHS = new HashSet<string>(selectedCategories);
            var existingCategoryIds = new HashSet<int>(bookToUpdate.BookCategories.Select(c => c.CategoryID));

            foreach (var cat in context.Category)
            {
                if (selectedCategoriesHS.Contains(cat.ID.ToString()))
                {
                    if (!existingCategoryIds.Contains(cat.ID))
                    {
                        bookToUpdate.BookCategories.Add(new BookCategory
                        {
                            BookID = bookToUpdate.ID,
                            CategoryID = cat.ID
                        });
                    }
                }
                else if (existingCategoryIds.Contains(cat.ID))
                {
                    var bookToRemove = bookToUpdate.BookCategories
                        .SingleOrDefault(i => i.CategoryID == cat.ID);
                    if (bookToRemove != null)
                    {
                        context.Remove(bookToRemove);
                    }
                }
            }
        }
    }
}