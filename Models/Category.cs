using WebApplication13.Models.Base;

namespace WebApplication13.Models
{
    public class Category: BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
