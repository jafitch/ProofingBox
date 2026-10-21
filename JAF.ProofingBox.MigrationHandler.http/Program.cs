using JAF.ProofingBox.PL.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProofingBoxEntities>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ProofingBoxConnection"),
    npgsqlBuilder =>
    {
        npgsqlBuilder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    })
);
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
