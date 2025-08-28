using ContentStorageService;
using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;

string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var builder = WebApplication.CreateBuilder(args);

// Bind AuthConfig from configuration
var authConfig = new AuthConfig();
builder.Configuration.GetSection("AuthConfig").Bind(authConfig);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null);
    })
    .EnableSensitiveDataLogging(builder.Environment.IsDevelopment())
    .EnableDetailedErrors(builder.Environment.IsDevelopment()));

Startup.ConfigurationServices(builder.Services);
//Startup.ConfigureAutoMapper(builder.Services);

// Register custom services


builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowSpecificOrigins,
    policy =>
    {
        policy.SetIsOriginAllowed(origin => true)  // Allow any origin
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .WithExposedHeaders("*");
    });
    
    // Add a more permissive policy for development
    options.AddPolicy("AllowAll",
    policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

Startup.ConfigureTokenServices(builder.Services);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

// Add additional services for security headers
builder.Services.AddAntiforgery(options =>
{
    options.SuppressXFrameOptionsHeader = true;
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
AppSettingKeys.AppSettingKey(builder.Configuration);

// Note: DinkToPdf registration removed as we're now using PuppeteerSharp

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add CORS before other middleware (using permissive policy for debugging)
app.UseCors("AllowAll");

// Enable serving static files (for our QR code reader HTML and JS)
app.UseDefaultFiles();
app.UseStaticFiles();

// Add custom middleware to handle CORS and referrer policy
app.Use(async (context, next) =>
{
    // Add security and referrer policy headers
    context.Response.Headers.Add("Referrer-Policy", "unsafe-url");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    
    // Handle preflight requests
    if (context.Request.Method == "OPTIONS")
    {
        var origin = context.Request.Headers["Origin"].ToString();
        context.Response.Headers.Add("Access-Control-Allow-Origin", string.IsNullOrEmpty(origin) ? "*" : origin);
        context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS, PATCH");
        context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization, X-Requested-With, Accept, Origin, X-CSRF-Token");
        context.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
        context.Response.Headers.Add("Access-Control-Max-Age", "86400");
        context.Response.StatusCode = 200;
        return;
    }
    
    await next();
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Add a default route to redirect to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
