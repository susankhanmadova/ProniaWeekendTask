using WebApplication13.Models;

namespace WebApplication13.Areas.Admin.ViewModels.Products
{
    public class CreateProductVM
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string SKU { get; set; }
        public List<int> CategorIds { get; set; }
        public List<int> TagIds { get; set; }
        public int Id { get; internal set; }
    }
}
