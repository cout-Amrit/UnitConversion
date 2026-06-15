using UnitConversion.Api.Extensions;
using UnitConversion.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename =
        $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";

    options.IncludeXmlComments(
        Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseGlobalExceptionMiddleware();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();