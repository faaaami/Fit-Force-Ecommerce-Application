using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.DTOs.Products
{
    public class CreateProductRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsFeatured { get; set; } = false;

        public Guid CategoryId { get; set; }
    }
}
