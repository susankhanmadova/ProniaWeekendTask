using WebApplication13.Models.Base;

namespace WebApplication13.Models
{
    public class Review: BaseEntity
    {
        public string Comment { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        
    }
}
