using BL.Services.Payment;
using BussinesLayer.Contrect;
using BussinesLayer.Services;
using BussinesLayer.Services.ManageStatus;
using BussinesLayer.Services.PayPalServices;
using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using DataACessing.GenericReposirtyInterface;
using DataACessing.UserModel; // Assuming ApplicationUser is here
using Microsoft.AspNetCore.Authentication.Cookies; // Still needed for CookieAuthenticationDefaults
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using UiProject.Services;
 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- DbContext Configuration ---
builder.Services.AddDbContext<ShippingContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddHttpClient("ApiClient", client =>
{

    client.DefaultRequestHeaders.Add("User-Agent", "YourMvcApp");
 });

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    // Add other password, lockout, and user options as needed
})
.AddEntityFrameworkStores<ShippingContext>() // Tell Identity to use your ShippingContext
.AddDefaultTokenProviders(); // IMPORTANT: Added this for password resets, email confirmations etc.

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "YourAppCookie"; 
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); 
    options.LoginPath = "/Account/LoginPage"; 
    options.AccessDeniedPath = "/Account/AccessDenide"; 
    options.SlidingExpiration = true; 
});

// Add Razor Pages services (crucial if you use scaffolded Identity UI or any other Razor Pages)
builder.Services.AddRazorPages();


// --- Serilog Configuration ---
Log.Logger = new LoggerConfiguration()
     .WriteTo.Console()
    .WriteTo.MSSqlServer(
    connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
    tableName: "Log",
    autoCreateSqlTable: true

        ).CreateLogger();
builder.Host.UseSerilog();

// --- Other Services ---
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddScoped(typeof(IGenericBl<,>), typeof(BaseService<,>));
builder.Services.AddScoped(typeof(IviewRepositry<>), typeof(ViewRepositry<>));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IPackgingTypes,ShipingPackgingService>();
builder.Services.AddScoped(typeof(DataACessing.GenericRepo.ITableGeneric<>), typeof(DataACessing.GenericReposirtyClasses.GenericRepositry<>));
builder.Services.AddScoped<IShipmentType,ShipmentTypeServise>();
builder.Services.AddScoped<ICountry, CountryServices>();
builder.Services.AddScoped<Icity, CityServices>();
builder.Services.AddScoped<RefreshTokenRetreval, RefreshTokenRetrevalServices>();
builder.Services.AddScoped<IShipmentCommands, ShipmentCommands>();
builder.Services.AddScoped<IShipmentQuery, ShipmentQuery>(); builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserSebderr, UserSebderrServices>();
builder.Services.AddScoped<IShippmentStatus, ShippmentStatusServices>();
builder.Services.AddScoped<Icarrier, CarrierServices>();
builder.Services.AddScoped<IShipmentStatusFactory,ShipmentStatusFactory>();
builder.Services.AddScoped<AproveStatus>();
builder.Services.AddScoped<ReadyForShipStatus>();
builder.Services.AddScoped<ShipedStatus>();
builder.Services.AddScoped<DeliverdStatus>();
builder.Services.AddScoped<ReturnedStatus>();
builder.Services.AddHttpClient<PayPalGateway>();
builder.Services.AddHttpClient<PaymobGateway>();
builder.Services.AddScoped<PaymentFactory>();
builder.Services.AddScoped<ISetting, SettingServices>();

 
builder.Services.AddScoped<IRefreshToken, RefreshTokenServices>();
builder.Services.AddScoped<IRateCalculator, RateCalculatorServices>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserReceiver, UserReceiverServices>();
builder.Services.AddScoped<IPackgingTypes, ShipingPackgingService>();
builder.Services.AddScoped<ITrackingNumberCreatorServices,TrackingNumberCreatorServices>();
builder.Services.AddHttpClient<GenericApiClient>((sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var baseUrl = config["ApiSettings:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl);
});








var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    try
    {
        // Get the necessary managers for seeding
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var context = serviceProvider.GetRequiredService<ShippingContext>(); // If you need the context directly

        // Call your static seeding method
        await ContextConfig.SeedDataAsync(serviceProvider); // Pass the serviceProvider
    }
    catch (Exception ex)
    {
        // Log any errors that occur during seeding
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}
;


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) // Typically use UseDeveloperExceptionPage for dev
{
    app.UseDeveloperExceptionPage(); // Good for detailed errors in development
    // app.UseMigrationsEndPoint(); // If you use EF Core Migrations dashboard
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
// --- Authentication and Authorization Middleware (Order is Crucial) ---
app.UseAuthentication(); // Must come before UseAuthorization
app.UseAuthorization();

// --- Endpoint Routing ---
app.MapControllerRoute(
               name: "admin",
               pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();