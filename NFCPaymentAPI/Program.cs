using NFCPaymentAPI.DataAccess;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Mappers;
using NFCPaymentAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<ILoginRepository, AuthRepository>();
builder.Services.AddScoped<IFareCalculateRepository, FareCalculateRepository>();
builder.Services.AddScoped<IRegisterPassengerRepository, RegisterPassengerRepository>();
builder.Services.AddScoped<RegisterPassengerService>();
builder.Services.AddScoped<FareCalculateService>();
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
