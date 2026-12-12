using CondoPackages.Web.Data;
using CondoPackages.Web.Filters;
using CondoPackages.Web.Models.Users;
using CondoPackages.Web.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
                                         {
                                             options.Filters.Add<RequirePasswordChangeFilter>();

                                             // Todo POST/PUT/PATCH/DELETE exige o token antifalsificação, mesmo que o atributo seja esquecido (D-030, item 2).
                                             // Os [ValidateAntiForgeryToken] explícitos continuam; vale a política mais próxima da action.
                                             options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
                                         });

builder.Services.AddDbContext<AppDbContext>(options =>
                                            options.UseNpgsql(builder.Configuration.GetConnectionString("Default")).UseSnakeCaseNamingConvention());

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
                                                            {
                                                                options.Password.RequiredLength = 10;
                                                                options.Lockout.AllowedForNewUsers = true;
                                                                options.Lockout.MaxFailedAccessAttempts = 5;
                                                                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                                                            })
    .AddEntityFrameworkStores<AppDbContext>();

// Endpoint sem nenhuma regra de autorização passa a exigir usuário autenticado, e não a ficar públic (a não ser os [AllowAnonymous])
builder.Services.AddAuthorization(options =>
                                  options.FallbackPolicy = new AuthorizationPolicyBuilder()
                                  .RequireAuthenticatedUser()
                                  .Build());

// Quanto tempo uma conta desativada ainda age com a sessão antiga
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
                                                          options.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.AddScoped<UserAdministrationService>();

builder.Services.ConfigureApplicationCookie(options =>
                                            {
                                                options.LoginPath = "/Account/Login";
                                                options.AccessDeniedPath = "/Account/AccessDenied";

                                                options.ExpireTimeSpan = TimeSpan.FromHours(12);
                                                options.SlidingExpiration = true;

                                                options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                                                    ? CookieSecurePolicy.SameAsRequest
                                                    : CookieSecurePolicy.Always;
                                            });

var app = builder.Build();

await IdentityBootstrap.RunAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();

app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
