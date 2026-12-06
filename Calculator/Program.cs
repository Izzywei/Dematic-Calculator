using Calculator.OperationActions;
using Calculator.Models;
using Calculator.Service;
using Calculator.Parsing;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddXmlSerializerFormatters();

var inputFormat = new InputFormatOptions();

builder.Configuration
    .GetSection("InputFormat")
    .Bind(inputFormat);

builder.Services.AddSingleton(inputFormat);

builder.Services.AddScoped<CalculatorService>();
builder.Services.AddScoped<XmlRequestParser>();
builder.Services.AddScoped<JsonRequestParser>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/calculate", () =>
{
    MathOperation operation = new Add();
    operation.PrintLog();
    return operation.Calculate(5, 4);
});


app.MapControllers();
app.Run();
