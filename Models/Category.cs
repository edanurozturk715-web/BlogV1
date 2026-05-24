using System.Collections.Generic;

namespace BlogV1.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public List<Blog>? Blogs { get; set; }
    }
}