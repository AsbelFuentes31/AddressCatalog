using AddressCatalog.Application.DTOs;

namespace AddressCatalog.Application.Interfaces;

public interface IAddressRepository
{
    Task<List<AddressDto>> GetAddressesAsync();
    Task<List<string>> GetCitiesAsync();
    Task<List<string>> GetStateProvincesAsync();
    Task<UpdateAddressLocationResponse?> UpdateLocationAsync(int addressId, UpdateAddressLocationRequest request);
}
