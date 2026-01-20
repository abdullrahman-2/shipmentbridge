using BL.Services.Payment;
using BussinesLayer.Contrect;
using BussinesLayer.Services;
using BussinesLayer.Services.ManageStatus;
using BussinesLayer.Services.PayPalServices;
using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using DataACessing.GenericReposirtyInterface;
using DataACessing.UserModel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

 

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
builder.Services.AddHttpClient("ApiClient", client =>
{
   
     client.DefaultRequestHeaders.Add("User-Agent", "YourMvcApp");

    // client.Timeout = TimeSpan.FromSeconds(30); // تحديد مهلة للطلب (اختياري)
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "YourAppCookie";
     options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.LoginPath = "/Admin/Account/LoginPage";
    options.AccessDeniedPath = "/Admin/Account/AccessDenide";
    options.SlidingExpiration = true;
});

//builder.Services.AddControllers().AddJsonOptions(option => {

//    option.JsonSerializerOptions.PropertyNamingPolicy = null;

//});


// Add Razor Pages services (crucial if you use scaffolded Identity UI or any other Razor Pages)
builder.Services.AddRazorPages();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins"; // اسم للسياسة

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      builder =>
                      {
                          builder.WithOrigins("https://localhost:7264")
                                 .AllowAnyHeader()
                                 .AllowAnyMethod()
                                 .AllowCredentials();
                      });
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ShippingContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

});
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);



var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, // التحقق من المصدر
        ValidateAudience = true, // التحقق من الجمهور المستهدف
        ValidateLifetime = true, // التحقق من صلاحية التوكن
        ValidateIssuerSigningKey = true, // التحقق من المفتاح السري

        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero // لإزالة أي انحراف زمني محتمل (يعني التوكن ينتهي صلاحيته في الثانية بالظبط)
    };
});
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddScoped(typeof(IGenericBl<,>), typeof(BaseService<,>));
builder.Services.AddScoped(typeof(IviewRepositry<>), typeof(ViewRepositry<>));
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped(typeof(DataACessing.GenericRepo.ITableGeneric<>), typeof(DataACessing.GenericReposirtyClasses.GenericRepositry<>));
builder.Services.AddScoped<IShipmentType, ShipmentTypeServise>();
builder.Services.AddScoped<IShippmentStatus, ShippmentStatusServices>();
builder.Services.AddScoped<IShipmentCommands, ShipmentCommands >();
builder.Services.AddScoped<IShipmentQuery, ShipmentQuery>();
builder.Services.AddScoped<IPackgingTypes, ShipingPackgingService>();

builder.Services.AddScoped<ICountry, CountryServices>();
builder.Services.AddScoped<Icarrier, CarrierServices>();
builder.Services.AddScoped<ISetting, SettingServices>();

builder.Services.AddScoped<Icity, CityServices>();
builder.Services.AddScoped<IUserSebderr, UserSebderrServices>();
builder.Services.AddHttpClient<PayPalGateway>();
builder.Services.AddHttpClient<PaymobGateway>();
builder.Services.AddScoped<PaymentFactory>();
builder.Services.AddScoped<IShipmentStatusFactory, ShipmentStatusFactory>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<RefreshTokenRetreval, RefreshTokenRetrevalServices>();
builder.Services.AddScoped<IRefreshToken, RefreshTokenServices>();
builder.Services.AddScoped<ITrackingNumberCreatorServices, TrackingNumberCreatorServices>();
builder.Services.AddScoped<IRateCalculator,RateCalculatorServices>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserReceiver, UserReceiverServices>();
builder.Services.AddScoped<IShipmentStatusFactory, ShipmentStatusFactory>();
builder.Services.AddScoped<AproveStatus>();
builder.Services.AddScoped<ReadyForShipStatus>();
builder.Services.AddScoped<ShipedStatus>();
builder.Services.AddScoped<DeliverdStatus>();
builder.Services.AddScoped<ReturnedStatus>();
builder.Services.AddScoped<IPackgingTypes, ShipingPackgingService>();
builder.Services.AddSingleton<AccessTokenService>();
builder.Services.AddScoped<GenericApiClient>();
builder.Services.AddHttpClient<GenericApiClient>();


var app = builder.Build();
var supportedCultures = new[] { "ar-EG", "en-US" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("ar-EG") // خليه عربي كديفولت
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    try
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var context = serviceProvider.GetRequiredService<ShippingContext>(); 

        await ContextConfig.SeedDataAsync(serviceProvider); // Pass the serviceProvider
    }
    catch (Exception ex)
    {
        // Log any errors that occur during seeding
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(MyAllowSpecificOrigins);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
