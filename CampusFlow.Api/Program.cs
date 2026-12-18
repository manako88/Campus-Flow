using CampusFlow.Core;
using CampusFlow.Core.Resources;
using CampusFlow.Core.Bookings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//AddSingleton tells ASP.NET Core to create one shared Graph instance and reuse it.if 100 requiest so no need to load all location for 100 requests
builder.Services.AddControllers();
builder.Services.AddSingleton<Graph>(serviceProvider =>
{
    CampusMapData mapData = new CampusMapData();
    return mapData.CreateMap();
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ResourceCatalog>(serviceProvider =>
{
    return ResourceData.CreateResources();
});
builder.Services.AddSingleton<BookingManager>();
builder.Services.AddSingleton<BookingService>();
var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
