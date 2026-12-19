namespace Suciu_Bogdan_Lab2.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();
        public IEnumerable<Book> Books { get; set; } = Enumerable.Empty<Book>();
    }
}
