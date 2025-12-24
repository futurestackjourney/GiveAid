using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Logging;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Common;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using GiveAid.Infrastructure.Logging;
using GiveAid.Infrastructure.Repositories;
using GiveAid.Infrastructure.Seed;
using GiveAid.Infrastructure.Services;
using GiveAid.Web.Middlewares;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
//using GiveAid.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


//REGISTER SQL SERVER
builder.Services.AddDbContext<AppDbContext>
    (options => options.UseSqlServer(builder.Configuration.GetConnectionString("ctr"),
    b => b.MigrationsAssembly("GiveAid.Infrastructure") //specify infrastructure
));

//REGISTER IDENTITY
builder.Services.AddIdentity<ApplicationUser, IdentityRole>
    (options =>
    {
        //add password validation
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireDigit = true;

        //add email validation
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

//REGISTER REPOSITORY DI
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IDonationRepository, DonationRepository>();
builder.Services.AddScoped<IDonationCauseRepository, DonationCauseRepository>();
builder.Services.AddScoped<INgoRepository, NgoRepository>();
builder.Services.AddScoped<IGalleryRepository, GalleryRepository>();
builder.Services.AddScoped<IPartnerCompanyRepository, PartnerCompanyRepository>();
builder.Services.AddScoped<IProgramEventRepository, ProgramEventRepository>();

builder.Services.AddScoped<IQueryRepository, QueryRepository>();
builder.Services.AddScoped<ISupporterRepository, SupporterRepository>();
builder.Services.AddScoped<IAboutSectionRepository, AboutSectionRepository>();
builder.Services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();
builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
builder.Services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();


//REGISTER SERVICES BL DI
builder.Services.AddScoped<INgoService, NgoService>();
builder.Services.AddScoped<IDonationCauseService, DonationCauseService>();
builder.Services.AddScoped<IDonationService, DonationService>();
builder.Services.AddScoped<IGalleryService, GalleryService>();
builder.Services.AddScoped<IPartnerCompanyService, PartnerCompanyService>();
builder.Services.AddScoped<IProgramEventService, ProgramEventService>();
builder.Services.AddScoped<IProgramEventInterestRepository, ProgramEventInterestRepository>();
//builder.Services.AddScoped<IQueryRepository, QueryRepository>();
builder.Services.AddScoped<IQueryService, QueryService>();
builder.Services.AddScoped<IAboutSectionService, AboutSectionService>();
builder.Services.AddScoped<IContactMessageService, ContactMessageService>();
builder.Services.AddScoped<IInviteFriendService, InviteFriendService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IPaymentTransactionService, PaymentTransactionService>();




//MODEL REGITER FOR AUTHORIZE LINKS
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/AccessDenied";
});


//REGISTER SIRI LOGGINS
// Configure Serilog from appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();
// Register DI for logger
builder.Services.AddScoped(typeof(IAppLogger<>), typeof(SerilogLogger<>));


//REGISTER CACHE 
builder.Services.AddMemoryCache();
builder.Services.AddScoped<ICacheService, CacheService>();



//REGISTER EMAIL SERVICES DI
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();


//REGISTER IMAGE SERVICE DI
builder.Services.AddSingleton<IImageService>(sp =>
    new ImageService(Path.Combine(builder.Environment.ContentRootPath, "wwwroot"))
);


// Built-in memory cache
builder.Services.AddMemoryCache();

// Your custom cache service
builder.Services.AddScoped<ICacheService, CacheService>();


var app = builder.Build();

// Middleware for request/response logging
app.UseMiddleware<RequestResponseLoggingMiddleware>();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//CALL SEED INITIALIZE
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    await DbInitializer.SeedAdminUser(userManager, roleManager);
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
