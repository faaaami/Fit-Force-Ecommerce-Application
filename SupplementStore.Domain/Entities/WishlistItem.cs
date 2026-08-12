using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Domain.Entities
{
    public class WishlistItem
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid ProductId { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public Product? Product { get; set; }
    }
}
