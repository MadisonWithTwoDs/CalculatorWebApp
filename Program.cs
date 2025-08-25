/* var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(); // ✅ Lets index.html load automatically
app.UseStaticFiles();  // ✅ Serves files from wwwroot

app.MapGet("/add", (int a, int b) => Results.Ok(a + b));
app.MapGet("/subtract", (int a, int b) => Results.Ok(a - b));
app.MapGet("/multiply", (int a, int b) => Results.Ok(a * b));
app.MapGet("/divide", (int a, int b) =>
{
    if (b == 0)
        return Results.BadRequest("Cannot divide by zero!");
    return Results.Ok string)a / b);
});

app.Run(); */
//http://localhost:5055/divide?a=9&b=0
//http://localhost:5055/add?a=5&b=3
//Above is the original code very simple code. 
//Below is more in depth code so I can start understanding dependency injection and services.
//This is using index.html in wwwroot folder which will also be updated but include original code for reference.

using System.Net.Http.Headers;
using Microsoft.VisualBasic;

var builder = WebApplication.CreateBuilder(args);

// Register the service with DI
builder.Services.AddSingleton<CalculatorService>();

var app = builder.Build();

// If you have an index.html in wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Endpoints now use the injected CalculatorService
app.MapGet("/add", (CalculatorService calc, string a, string b) =>
{
    if (!InputValidator.TryGetNumbers(a, b, out double numA, out double numB, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.Add(numA, numB);
    return Results.Ok(new { operation = "add", numA, numB, result });
});

app.MapGet("/subtract", (CalculatorService calc, string a, string b) =>
{
    if (!InputValidator.TryGetNumbers(a, b, out double numA, out double numB, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.Subtract(numA, numB);
    return Results.Ok(new { operation = "subtract", numA, numB, result });
});

app.MapGet("/multiply", (CalculatorService calc, string a, string b) =>
{
    if (!InputValidator.TryGetNumbers(a, b, out double numA, out double numB, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.Multiply(numA, numB);
    return Results.Ok(new { operation = "multiply", numA, numB, result });
});

app.MapGet("/divide", (CalculatorService calc, string a, string b) =>
{   
    if (!InputValidator.TryGetNumbers(a, b, out double numA, out double numB, out string error))
    {
        return Results.BadRequest(new { error });
    }
    try
    {
        var result = calc.Divide(numA, numB);
        return Results.Ok(new { operation = "divide", numA, numB, result });
    }
    catch (DivideByZeroException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/modulus", (CalculatorService calc, string a, string b) =>
{
    if (!InputValidator.TryGetNumbers(a, b, out double numA, out double numB, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.Modulus(numA, numB);
    return Results.Ok(new { operation = "modulus", numA, numB, result });
});

app.MapGet("/power", (CalculatorService calc, string a, string b) =>
{
    if (!InputValidator.TryGetNumbers(a, b, out double numA, out double numB, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.Power(numA, numB);
    return Results.Ok(new { operation = "power", numA, numB, result });
});

app.MapGet("/sqrt", (CalculatorService calc, string a) =>
{
    if (!InputValidator.TryGetNumbers(a, "0", out double numA, out _, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.squareRoot(numA);
    return Results.Ok(new { operation = "squareRoot", numA, result });
});

app.MapGet("/abs", (CalculatorService calc, string a) =>
{
    if (!InputValidator.TryGetNumbers(a, "0", out double numA, out _, out string error))
    {
        return Results.BadRequest(new { error });
    }
    var result = calc.absoluteValue(numA);
    return Results.Ok(new { operation = "absoluteValue", numA, result });
});

app.MapGet("/factorial", (CalculatorService calc, string a) =>
{
    if (!int.TryParse(a, out int intA))
    {
        return Results.BadRequest(new { error = $"'{a}' is not a valid integer." });
    }
    try
    {
        var result = calc.Factorial(intA);
        return Results.Ok(new { operation = "factorial", intA, result });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }

});

app.Run();
