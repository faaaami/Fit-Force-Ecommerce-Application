using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Addresses;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class AddressService : IAddressService
{
    private readonly IAddressRepository _addressRepository;

    public AddressService(
        IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task CreateAsync(
        Guid userId,
        CreateAddressRequest request)
    {
        var address = new Address
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            AddressLine = request.AddressLine,
            City = request.City,
            State = request.State,
            PostalCode = request.PostalCode,
            IsDefault = request.IsDefault
        };

        await _addressRepository.AddAsync(address);

        await _addressRepository.SaveChangesAsync();
    }

    public async Task<List<AddressResponse>> GetAllAsync(
        Guid userId)
    {
        var addresses =
            await _addressRepository.GetByUserIdAsync(userId);

        return addresses.Select(x => new AddressResponse
        {
            Id = x.Id,
            FullName = x.FullName,
            PhoneNumber = x.PhoneNumber,
            AddressLine = x.AddressLine,
            City = x.City,
            State = x.State,
            PostalCode = x.PostalCode,
            IsDefault = x.IsDefault
        }).ToList();
    }

    public async Task DeleteAsync(Guid userId, Guid addressId)
    {
        var address =
            await _addressRepository.GetByIdAsync(addressId);

        if (address == null || address.UserId != userId)
            throw new NotFoundException("Address not found");

        await _addressRepository.DeleteAsync(address);

        await _addressRepository.SaveChangesAsync();
    }
}