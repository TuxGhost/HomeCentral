using Home_Central.Areas.Identity;
using HomeCentral.Data;
using Home_Central.Data;
using Home_Central.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Net.Mail;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using HomeCentral.Services;
using HomeCentral.ConfigurationModels;
#if NET10_0_OR_GREATER
using HomeCentral.Core.Entities;
#endif



var builder = WebApplication.CreateBuilder(args);
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
#if NET8
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.net8.json", optional: true, reloadOnChange: true)
#endif
#if NET10_0_OR_GREATER
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.net10.json", optional: true, reloadOnChange: true)
#endif
    .AddEnvironmentVariables();

builder.Logging.AddConsole();
builder.Logging.AddDebug();
// Add services to the container.
string? connectionString=null;
string? connectionStringApplication = null; // Use specific connectionstring for user management database (ApplicationDbContext) if specified in appsettings.json
connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
        throw new InvalidOperationException("Could not connect to database");
Database? database = builder.Configuration.GetSection("Databases:Default").Get<Database>();
if (connectionString == null)
{    
    if (database != null)
    {
        connectionString ??= database.connectionString!;
    }
    if (connectionString == null)
    {
        connectionString ??= builder.Configuration.GetConnectionString("DefaultConnection") ??
            throw new InvalidOperationException("Could not connect to database");
    }
}



var connectionStringSqLite = builder.Configuration.GetConnectionString("Sqlite") ?? "";
// Use specific connectionstring for userManagement database (ApplicationDbContext) if specified in appsettings.json
Database? ApplicationConnection = builder.Configuration.GetSection("Databases:Application").Get<Database>();
if(ApplicationConnection != null)
{
    connectionStringApplication = ApplicationConnection.connectionString;
}
else
{
    connectionStringApplication = connectionString;
}


var logging = builder.Configuration.GetValue<string>("LoggingEnabled", "false");
var swtKey = builder.Configuration.GetValue<string>("Jwt:SecretKey", "");

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddSingleton<IEmailSender,SmtpService>();
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//options.UseSqlite(connectionString,o => o.MaxBatchSize(20)));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (connectionStringApplication != null)
    {
#if NET8_0
     
        if (connectionString.ToLower().Contains(".db"))
        {
            options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
        }
        else
        {
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), o => o.MaxBatchSize(20));
        }
#else
        options.UseSqlite(connectionString, o => {
            o.MaxBatchSize(20);
            o.MigrationsAssembly("HomeCentral.Migrations.SQLite");
        });
#endif
    } else
    {
        switch (database?.provider.ToLower().Trim())
        {
            case "mysql":
                //options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), o => o.MaxBatchSize(20));
                options.UseSqlite(connectionStringSqLite, o => o.MaxBatchSize(20));
                break;
            case "sqlite":
                options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
                break;
            default:
#if NET8_0
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), o => o.MaxBatchSize(20));
#endif
                //throw new InvalidOperationException($"Unsupported database provider: {database.provider}");
                break;
        }
    }    
}
);
/// New DbContext
/// 
#if NET10_0_OR_GREATER
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (connectionString.ToLower().Contains(".db"))
    {
        options.UseSqlite(connectionString, o =>
        {
            o.MaxBatchSize(20);
            o.MigrationsAssembly("HomeCentral.Data.SQLite");

        }).ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }
});
builder.Services.AddDbContext<HomeCentralDbContext>(options =>
{
    if (connectionString.ToLower().Contains(".db"))
    {
        options.UseSqlite(connectionString, o =>
        {
            o.MaxBatchSize(20);
            o.MigrationsAssembly("HomeCentral.Data.SQLite");
        });
    }
});
builder.Services.AddDbContext<HouseDbContext>(options =>
{
    if (connectionString.ToLower().Contains(".db"))
    {
        options.UseSqlite(connectionString, o =>
        {
            o.MaxBatchSize(20);
            o.MigrationsAssembly("HomeCentral.Data.SQLite");
        });
    }
});
#endif

//options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), o => o.MaxBatchSize(20)));
builder.Services.AddDbContext<WoningDbContext>(options => {


    if (connectionString.ToLower().Contains(".db"))
    {
#if NET8_0
        options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
#endif
#if NET10_0_OR_GREATER
        options.UseSqlite(connectionString, o => {
            o.MaxBatchSize(20);
            o.MigrationsAssembly("HomeCentral.Migrations.SQLite");
        });
#endif
    }
    else
    {
        switch (database?.provider.ToLower().Trim())
        {
            case "mysql":
#if NET8_0
            if (connectionString.ToLower().Contains(".db"))
            {
                options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
            }
            else {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), o => o.MaxBatchSize(20));
            }                
#endif
                break;
            case "sqlite":
                options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
                break;
            default:
#if NET8_0
            if (connectionString.ToLower().Contains(".db"))
            {
                options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
            }
            else
            {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), o => o.MaxBatchSize(20));
            }
#endif
                //throw new InvalidOperationException($"Unsupported database provider: {database.provider}");
                break;
        }
    }    
});
if(connectionStringSqLite != "")
{
    /*builder.Services.AddDbContext<ApplicationDbContextSqlite>(options => 
        options.UseSqlite(connectionStringSqLite, o => o.MaxBatchSize(20)));*/
}
// add language services
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new List<CultureInfo>
    {
        new ("en"),
        new ("en-US"),
        new ("nl"),
        new ("nl-BE"),
    };
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.DefaultRequestCulture = new RequestCulture("en");
});
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews()
        .AddViewLocalization(LanguageViewLocationExpanderFormat.SubFolder)
    .AddDataAnnotationsLocalization();
// enable logging depending on  value in appsettings.json (not standard)
if (logging == "true")
{
#if NET8_0
    builder.Services.AddDbContext<HomeDbContext>(options =>
        //options.UseSqlite(connectionString)

        options.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString))

        .LogTo(Console.WriteLine ,
            new[] { DbLoggerCategory.Database.Command.Name } ,
            Microsoft.Extensions.Logging.LogLevel.Information,
            Microsoft.EntityFrameworkCore.Diagnostics.DbContextLoggerOptions.Level | 
            Microsoft.EntityFrameworkCore.Diagnostics.DbContextLoggerOptions.LocalTime)
        .EnableSensitiveDataLogging()

    );
    builder.Services.AddDbContext<HomeDbContextUpdate>(options =>

        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
        .LogTo(Console.WriteLine,
            new[] { DbLoggerCategory.Database.Command.Name },
            Microsoft.Extensions.Logging.LogLevel.Information,
            Microsoft.EntityFrameworkCore.Diagnostics.DbContextLoggerOptions.Level |
            Microsoft.EntityFrameworkCore.Diagnostics.DbContextLoggerOptions.LocalTime)
        .EnableSensitiveDataLogging()

    );
#endif
} else
{
    builder.Services.AddDbContext<HomeDbContext>(options =>
    {
        if (connectionString != null)
        {
            if (connectionStringApplication.ToLower().Contains(".db"))
            {
#if NET8_0
                options.UseSqlite(connectionString, o => o.MaxBatchSize(20));
#endif
#if NET10_0_OR_GREATER
                options.UseSqlite(connectionString, o => {
                    o.MaxBatchSize(20);
                    o.MigrationsAssembly("HomeCentral.Migrations.SQLite");
                }); 
#endif
            }
            else
            {
#if NET8_0
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
#endif
            }
                
        } else
        {
            switch (database?.provider.ToLower().Trim())
            {
                case "mysql":
#if NET8_0
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
#endif
                    break;
                case "sqlite":
                    options.UseSqlite(connectionString);
                    break;
                default:
#if NET8_0
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
#endif
                    //throw new InvalidOperationException($"Unsupported database provider: {database.provider}");
                    break;
            }
        }
    }
            
    );
}

builder.Services.AddTransient<IHomeService, HomeService>();
builder.Services.AddScoped<IUrlService, UrlService>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
#if NET10_0_OR_GREATER
builder.Services.AddIdentityCore<AppUser>(options =>
    options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<AppDbContext>();
#endif

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
})
    .AddCookie(options =>
    {
        options.LoginPath = "/Identity/Account/Login";
        options.LogoutPath = "/Identity/Account/Logout";
        options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    }).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(swtKey!)),
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddProblemDetails();

builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseMigrationsEndPoint();
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    //app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseRequestLocalization();
app.Use(async (context, next) =>
{
    var requestCultureFeature = context.Features.Get<IRequestCultureFeature>();    
    if(requestCultureFeature != null)
    {
        var currentCulture = context!.Features.Get<IRequestCultureFeature>()!.RequestCulture.Culture;
        var currentUICulture = context!.Features.Get<IRequestCultureFeature>()!.RequestCulture.UICulture;
        //console.writeline(localizer!.tostring());
        //console.writeline($"current culture : {cultureinfo.currentculture.name} , {cultureinfo.currentuiculture.name}");
        //console.writeline($"{requestculture.culture.name} , {requestculture.uiculture.name}");
        Console.WriteLine($"Request path: {context.Request.Path}");
        Console.WriteLine($"Request path: {context.Request.Host}");
        Console.WriteLine($"Request path: {context.Request.Method}");

        Console.WriteLine($"{currentCulture.Name} , {currentUICulture.Name}");
    }    
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.UseStaticFiles("/ui5");

// initialize database 
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
#if NET8_0
        var context = services.GetRequiredService<ApplicationDbContext>();        
        var homeContext = services.GetRequiredService<HomeDbContext>();        
        var woningContext = services.GetRequiredService<WoningDbContext>();


        context.Database.Migrate();
        homeContext.Database.Migrate();
        woningContext.Database.Migrate();
#endif
#if NET10_0_OR_GREATER        
        //context.Database.Migrate();
        //homeContext.Database.Migrate();
        //woningContext.Database.Migrate();
        var appDbContext = services.GetRequiredService<AppDbContext>();
        appDbContext.Database.Migrate();
        var homeDbContext = services.GetRequiredService<HomeCentralDbContext>();
        homeDbContext.Database.Migrate();
        var houseDbContext = services.GetRequiredService<HouseDbContext>(); // Migration not yet created. @deprecated ?
        houseDbContext.Database.Migrate();

        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        if(await userManager.FindByEmailAsync("root@localhost") is null)
        {
            var user = new AppUser
            {
                UserName = "root@localhost",
                Email = "root@localhost",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, "Administrator123!");
            if (!result.Succeeded) throw new InvalidOperationException("Creation administror cancelled");
        }
#endif

        //        var homeContextUpdate = services.GetRequiredService<HomeDbContextUpdate>();
        //        homeContextUpdate.Database.EnsureCreated();
        //        homeContextUpdate.Database.Migrate();

        //var applicationDbContext = services.GetRequiredService<ApplicationDbContextSqlite>();
        //applicationDbContext.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
     }
}

app.Run();
