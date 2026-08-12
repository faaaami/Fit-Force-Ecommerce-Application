using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.DTOs.Wishlist
{
    public class AddToWishlistRequest
    {
        public Guid ProductId { get; set; }
    }
}
