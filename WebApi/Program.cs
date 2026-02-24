using DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using Bussines.Services;
using Bussines.Background;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EcommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddXmlSerializerFormatters();

builder.Services.AddHttpClient<TcmbService>();

builder.Services.AddScoped<TcmbService>();
builder.Services.AddHostedService<DailyCurrencyBackgroundService>();

builder.Services.AddHttpClient<XmlProductFetcher>();
builder.Services.AddScoped<ProductImportService>();
builder.Services.AddHostedService<XmlImportBackgroundService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();
app.Run();
