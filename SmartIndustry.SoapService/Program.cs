using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.EntityFrameworkCore;
using SmartIndustry.SoapService;
using SmartIndustry.SoapService.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Add CoreWCF Services
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

// 2. Database Connection (Mesma do Docker)
var connectionString = "Host=localhost;Port=5432;Database=iotdb;Username=admin;Password=changeme";
builder.Services.AddDbContext<SoapDbContext>(options => options.UseNpgsql(connectionString));

// 3. Register the Service
builder.Services.AddTransient<InventoryService>();

var app = builder.Build();

// 4. Configure SOAP Endpoint
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<InventoryService>();
    serviceBuilder.AddServiceEndpoint<InventoryService, IInventoryService>(new BasicHttpBinding(), "/Inventory");

    // Ativar WSDL (Para o professor conseguir testar)
    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true;
});

app.Run();