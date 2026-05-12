using Azure;
using WebApplication13.Models.Base;

namespace WebApplication13.Models
{
    public class Product: BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string SKU { get; set; }
        public List<Category> Categories { get; set; }
        public List<Tag> Tags { get; set; }
        public List<Review> Reviews { get; set; }
        public string ImageUrl { get; set; }
        //public IFormFile ImageFile { get; set; }
    }
}



