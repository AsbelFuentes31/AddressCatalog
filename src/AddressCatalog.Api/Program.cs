using AddressCatalog.Application.Interfaces;
using AddressCatalog.Application.Services;
using AddressCatalog.Infrastructure.Data;
using AddressCatalog.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

const string BlazorCorsPolicy = "BlazorCorsPolicy";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("No se encontró la cadena de conexión DefaultConnection.");

    return new SqlConnectionFactory(connectionString);
});
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAddressService, AddressService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(BlazorCorsPolicy, policy =>
    {
        policy
            .WithOrigins()                
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

//app.UseHttpsRedirection();
app.UseCors(BlazorCorsPolicy);
app.MapControllers();

app.Run();
