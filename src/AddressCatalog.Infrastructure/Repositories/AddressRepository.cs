using System.Data;
using AddressCatalog.Application.DTOs;
using AddressCatalog.Application.Interfaces;
using AddressCatalog.Infrastructure.Data;
using Dapper;

namespace AddressCatalog.Infrastructure.Repositories;

public sealed class AddressRepository(SqlConnectionFactory connectionFactory) : IAddressRepository
{
    public async Task<List<AddressDto>> GetAddressesAsync()
    {
        await using var connection = connectionFactory.CreateConnection();
        var addresses = await connection.QueryAsync<AddressDto>(
            "[SalesLT].[usp_Address_GetAll]",
            commandType: CommandType.StoredProcedure);

        return addresses.ToList();
    }

    public async Task<List<string>> GetCitiesAsync()
    {
        await using var connection = connectionFactory.CreateConnection();
        var cities = await connection.QueryAsync<string>(
            "[SalesLT].[usp_Address_GetCities]",
            commandType: CommandType.StoredProcedure);

        return cities.ToList();
    }

    public async Task<List<string>> GetStateProvincesAsync()
    {
        await using var connection = connectionFactory.CreateConnection();
        var stateProvinces = await connection.QueryAsync<string>(
            "[SalesLT].[usp_Address_GetStateProvinces]",
            commandType: CommandType.StoredProcedure);

        return stateProvinces.ToList();
    }

    public async Task<UpdateAddressLocationResponse?> UpdateLocationAsync(
        int addressId,
        UpdateAddressLocationRequest request)
    {
        await using var connection = connectionFactory.CreateConnection();

        var response = await connection.QueryFirstOrDefaultAsync<UpdateAddressLocationResponse>(
            "[SalesLT].[usp_Address_UpdateLocation]",
            new
            {
                AddressID = addressId,
                City = request.City,
                StateProvince = request.StateProvince
            },
            commandType: CommandType.StoredProcedure);

        if (response is not null && string.IsNullOrWhiteSpace(response.Message))
        {
            response.Message = "Dirección actualizada correctamente.";
        }

        return response;
    }
}
