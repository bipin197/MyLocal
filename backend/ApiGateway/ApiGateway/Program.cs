var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API Gateway");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

// Gateway routes - proxy to microservices
app.MapPost("/api/auth/send-otp", async (HttpClient client, Shared.DTOs.AuthLoginRequest request) =>
{
    return await client.PostAsJsonAsync("http://localhost:5001/api/auth/send-otp", request);
});

app.MapPost("/api/auth/verify-otp", async (HttpClient client, Shared.DTOs.AuthVerifyOtpRequest request) =>
{
    return await client.PostAsJsonAsync("http://localhost:5001/api/auth/verify-otp", request);
});

app.MapPost("/api/auth/register", async (HttpClient client, Shared.DTOs.AuthRegisterRequest request) =>
{
    return await client.PostAsJsonAsync("http://localhost:5001/api/auth/register", request);
});

app.MapPost("/api/shops", async (HttpClient client, Shared.DTOs.CreateShopRequest request) =>
{
    return await client.PostAsJsonAsync("http://localhost:5002/api/shops", request);
});

app.MapGet("/api/shops/{id}", async (HttpClient client, Guid id) =>
{
    return await client.GetAsync($"http://localhost:5002/api/shops/{id}");
});

app.MapPost("/api/shops/nearby", async (HttpClient client, Shared.DTOs.NearbyShopsRequest request) =>
{
    return await client.PostAsJsonAsync("http://localhost:5002/api/shops/nearby", request);
});

app.MapPost("/api/products/{shopId}", async (HttpClient client, Guid shopId, Shared.DTOs.CreateProductRequest request) =>
{
    return await client.PostAsJsonAsync($"http://localhost:5003/api/products/shop/{shopId}", request);
});

app.MapGet("/api/products/{id}", async (HttpClient client, Guid id) =>
{
    return await client.GetAsync($"http://localhost:5003/api/products/{id}");
});

app.MapPost("/api/orders", async (HttpClient client, Shared.DTOs.CreateOrderRequest request) =>
{
    return await client.PostAsJsonAsync("http://localhost:5004/api/orders", request);
});

app.MapGet("/api/orders/{id}", async (HttpClient client, Guid id) =>
{
    return await client.GetAsync($"http://localhost:5004/api/orders/{id}");
});

app.Run();
