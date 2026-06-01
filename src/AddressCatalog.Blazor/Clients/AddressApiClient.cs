using System.Net.Http.Json;
using AddressCatalog.Blazor.Models;

namespace AddressCatalog.Blazor.Clients;

public sealed class AddressApiClient(HttpClient httpClient) : IAddressApiClient
{
    public async Task<List<AddressDto>> GetAddressesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<AddressDto>>("api/addresses")
            ?? [];
    }

    public async Task<List<string>> GetCitiesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<string>>("api/addresses/cities")
            ?? [];
    }

    public async Task<List<string>> GetStateProvincesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<string>>("api/addresses/state-provinces")
            ?? [];
    }

    public async Task<UpdateAddressLocationResponse?> UpdateLocationAsync(
        int addressId,
        UpdateAddressLocationRequest request)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"api/addresses/{addressId}/location",
            request);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<UpdateAddressLocationResponse>();
    }
}
