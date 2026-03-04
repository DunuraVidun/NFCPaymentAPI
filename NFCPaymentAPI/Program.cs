using NFCPaymentAPI.DataAccess;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Mappers;
using NFCPaymentAPI.Services;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:5012");

// Set Stripe API key 
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

// Dependency Injection
builder.Services.AddScoped<ILoginRepository, AuthRepository>();
builder.Services.AddScoped<IRegisterPassengerRepository, RegisterPassengerRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IRouteDataRepository, RouteDataRepository > ();
builder.Services.AddScoped<IReportRepository, ReportRepository>();

builder.Services.AddScoped<WalletTopupService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<RouteDataService>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<RegisterPassengerService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddAutoMapper(typeof(AuthMapper));
builder.Services.AddAutoMapper(typeof(RegisterPassengerMapper));


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
