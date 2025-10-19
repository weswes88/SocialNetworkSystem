using Microsoft.AspNetCore.Builder;
using Social.Infrastructure.Configuration;
using Social.Application.Configuration;
using Social.PL.API.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructureService();
builder.Services.AddApllciationService();
builder.Services.AddAPIService(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.AddInFrastructureWeb();
app.AddAPIWeb();

app.Run();
