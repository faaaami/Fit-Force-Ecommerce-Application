using SupplementStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Repositories
{
    public interface IAddressRepository
    {
        Task AddAsync(Address address);

        Task<List<Address>> GetByUserIdAsync(Guid userId);

        Task<Address?> GetByIdAsync(Guid id);

        Task DeleteAsync(Address address);

        Task SaveChangesAsync();
    }
}
