using AddressCatalog.Application.DTOs;
using AddressCatalog.Application.Interfaces;

namespace AddressCatalog.Application.Services;

public sealed class AddressService(IAddressRepository addressRepository) : IAddressService
{
    public Task<List<AddressDto>> GetAddressesAsync()
    {
        return addressRepository.GetAddressesAsync();
    }

    public Task<List<string>> GetCitiesAsync()
    {
        return addressRepository.GetCitiesAsync();
    }

    public Task<List<string>> GetStateProvincesAsync()
    {
        return addressRepository.GetStateProvincesAsync();
    }

    public async Task<UpdateAddressLocationResponse> UpdateLocationAsync(
        int addressId,
        UpdateAddressLocationRequest request)
    {
        if (addressId <= 0)
        {
            throw new ArgumentException("El AddressID debe ser mayor que cero.", nameof(addressId));
        }

        if (string.IsNullOrWhiteSpace(request.City))
        {
            throw new ArgumentException("La ciudad es obligatoria.", nameof(request.City));
        }

        if (string.IsNullOrWhiteSpace(request.StateProvince))
        {
            throw new ArgumentException("El estado o provincia es obligatorio.", nameof(request.StateProvince));
        }

        request.City = request.City.Trim();
        request.StateProvince = request.StateProvince.Trim();

        var result = await addressRepository.UpdateLocationAsync(addressId, request);

        return result ?? throw new KeyNotFoundException("No se encontró la dirección indicada.");
    }
}
