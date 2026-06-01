namespace AddressCatalog.Application.DTOs;

public sealed class UpdateAddressLocationRequest
{
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
}
