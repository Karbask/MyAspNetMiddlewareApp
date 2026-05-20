var builder = WebApplication.CreateBuilder(args);

// Add services to the container. Logging, authentication, and authorization services are added here.
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    logging.requestBodyLogLimit = 4096;
    logging.responseBodyLogLimit = 4096;
});

builder.Services.AddAuthentication(); // Add authentication services (e.g., JWT, cookie authentication, etc.)
builder.Services.AddAuthorization(); // Add authorization services (e.g., policies, roles, etc.)

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // Use a custom error handling page in production
}else
{
    app.UseDeveloperExceptionPage(); // Use the developer exception page in development
}

app.UseAuthentication(); // Enable authentication middleware
app.UseAuthorization(); // Enable authorization middleware

app.UseHttpLogging(); // Enable HTTP logging middleware

app.MapGet("/", () => "Hello ASP.NET Core Middleware!!");

app.Use(async (context, next) =>
{
    // Custom middleware logic before calling the next middleware
    Console.WriteLine($"Request path: {context.Request.Path}"); // Log the request path

    await next(); // Call the next middleware in the pipeline

    // Custom middleware logic after the next middleware
    Console.WriteLine($"response status code: {context.Response.StatusCode}"); // Log the response status code
});

app.Use(async (context, next) =>
{
    var startTime = DateTime.UtcNow; // Record the start time of the request
    // Custom middleware logic before calling the next middleware
    Console.WriteLine($"Start time: {DateTime.UtcNow}"); // Log the start time

    await next(); // Call the next middleware in the pipeline

    var duration = DateTime.UtcNow - startTime; // Calculate the duration of the request
    // Custom middleware logic after the next middleware
    Console.WriteLine($"Duration: {duration.TotalMilliseconds} ms"); // Log the duration
});

app.Run();
