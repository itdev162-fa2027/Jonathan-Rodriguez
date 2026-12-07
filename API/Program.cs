using Persistence;
using Stripe;


var builder = WebApplication.CreateBuilder(args);

// Configure Stripe API key
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];


// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddDbContext<DataContext>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Use CORS
app.UseCors("AllowReactApp");



if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.MapControllers();
app.Run();