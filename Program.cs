using RateLimit.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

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

app.UseMiddleware<RateLimitMiddleware>();

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        status = "UP",
        timestamp = DateTime.UtcNow,
    });
});

app.Run();
