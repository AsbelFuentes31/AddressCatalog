namespace AddressCatalog.Application.DTOs;

public sealed class UpdateAddressLocationResponse
{
    public int AddressID { get; set; }
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public DateTime ModifiedDate { get; set; }
    public string Message { get; set; } = string.Empty;
}
