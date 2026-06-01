using AddressCatalog.Application.DTOs;
using AddressCatalog.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AddressCatalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AddressesController(IAddressService addressService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AddressDto>>> GetAddresses()
    {
        var addresses = await addressService.GetAddressesAsync();
        return Ok(addresses);
    }

    [HttpGet("cities")]
    public async Task<ActionResult<List<string>>> GetCities()
    {
        var cities = await addressService.GetCitiesAsync();
        return Ok(cities);
    }

    [HttpGet("state-provinces")]
    public async Task<ActionResult<List<string>>> GetStateProvinces()
    {
        var stateProvinces = await addressService.GetStateProvincesAsync();
        return Ok(stateProvinces);
    }

    [HttpPut("{addressId:int}/location")]
    public async Task<ActionResult<UpdateAddressLocationResponse>> UpdateLocation(
        int addressId,
        UpdateAddressLocationRequest request)
    {
        try
        {
            var response = await addressService.UpdateLocationAsync(addressId, request);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
