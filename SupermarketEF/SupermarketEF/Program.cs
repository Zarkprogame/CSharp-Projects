using SupermarketEF.Data;
using SupermarketEF.Models;

internal class Program
{
    static void Main(string[] args)
    {
        using SupermarketContext context = new SupermarketContext();

        Product prueba = new Product()
        {
            Name = "Camilo",
            Price = 1200,
            Stock = 12,
            CategoryId = 1,
        };
        context.Products.Add(prueba);

        context.SaveChanges();

        //var grainCategory = context.Categories.Where(p => p.Name == "Grains").FirstOrDefault();
        //if (grainCategory is Category)
        //{
        //    grainCategory.Description = "new Description Applied";
        //    context.Remove(grainCategory);
        //}
        //context.SaveChanges();
            
        //var categories = context.Categories.OrderBy(p => p.Name);
        //foreach (var category in categories)
        //{
        //    Console.WriteLine($"{category.Name} | {category.Description}");
        //}
    }
}