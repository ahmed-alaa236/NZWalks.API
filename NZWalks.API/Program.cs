using NZWalks.API.Data;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.DTOS.Regions;
using NZWalks.API.Controllers;
using NZWalks.API.Mapping;
using NZWalks.API.Repositories.RegionRepository;
using NZWalks.API.Repositories.WaikRepository;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


// Add DbContext to the container
builder.Services.AddDbContext<NZWalksDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("NZWalksConnectionString")));


builder.Services.AddScoped<IRegionRepository, SQLRegionRepository>();
builder.Services.AddScoped<IWalkRepository, SQLWalkRepository>();
builder.Services.AddAutoMapper( cfg => { },typeof(AutoMapperProfiles)); //add AutoMapperProfiles to the container

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
