using CalcApi.Data;
using CalcApi.Repositories;
using CalcApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<OdbcConnectionFactory>();

builder.Services.AddScoped<
    ICalculationRepository,
    CalculationRepository>();

builder.Services.AddScoped<
    ICalculatorService,
    CalculatorService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AngularPolicy");

app.MapControllers();

app.Run();