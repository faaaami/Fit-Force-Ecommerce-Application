using SupplementStore.Application.DTOs.Addresses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IAddressService
    {
        Task CreateAsync(
            Guid userId,
            CreateAddressRequest request);

        Task<List<AddressResponse>> GetAllAsync(
            Guid userId);

        Task DeleteAsync(Guid userId, Guid addressId);
    }
}
