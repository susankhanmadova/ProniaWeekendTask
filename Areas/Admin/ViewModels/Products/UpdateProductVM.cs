namespace WebApplication13.Areas.Admin.ViewModels.Products
{
    public class UpdateProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public List<int> CategorIds { get; set; }
        public List<int> TagIds { get; set; }
    }
}
