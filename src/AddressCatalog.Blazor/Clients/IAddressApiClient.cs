using AddressCatalog.Blazor.Models;

namespace AddressCatalog.Blazor.Clients;

public interface IAddressApiClient
{
    Task<List<AddressDto>> GetAddressesAsync();
    Task<List<string>> GetCitiesAsync();
    Task<List<string>> GetStateProvincesAsync();
    Task<UpdateAddressLocationResponse?> UpdateLocationAsync(
        int addressId,
        UpdateAddressLocationRequest request);
}
