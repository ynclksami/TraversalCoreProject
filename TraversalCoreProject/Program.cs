using BusinessLayer.Container;
using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using TraversalCoreProject.CQRS.Handlers.DestinationHandlers;
using TraversalCoreProject.Areas.Member.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// CQRS yapýsý için
builder.Services.AddScoped<GetAllDestinationQueryHandler>();
builder.Services.AddScoped<GetDestinationByIDQueryHandler>();
builder.Services.AddScoped<CreateDestinationCommandHandler>();
builder.Services.AddScoped<RemoveDestinationCommandHandler>();
builder.Services.AddScoped<UpdateDestinationCommandHandler>();

//// MediatR kütüphanesi ile CQRS
builder.Services.AddMediatR(typeof(Program));  // typeof operatörü, bir argüman olarak alýnan deðerin veri türünü bir dize olarak döndürür. Startup dosyasýyla ayný namespace'de olan dosyalar için verdiðimiz dependency injection çalýþsýn demek istiyoruz.
//builder.Services.AddMediatR(Assembly.GetExecutingAssembly()); //mediatR bu kodda olur

//identity yapýlandýrýlmasý ekleniyor
builder.Services.AddDbContext<Context>();
//AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider) þifremi unuttum komutu
builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<Context>().AddErrorDescriber<CustomIdentityValidator>().AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider).AddEntityFrameworkStores<Context>();
builder.Services.AddHttpClient(); // api isteklerini karþýlamak için
                                  //log kayýtý tutuyor.
builder.Services.AddLogging(x =>
{
    //log kayýtý tutuyor.
    builder.Services.AddLogging(log =>
    {
        log.ClearProviders();
        log.SetMinimumLevel(LogLevel.Debug);// log iþlemi nerden baþlasýn(debugdan baþlasýn)
        log.AddDebug();
        //log kaydý dosya yoluna veriliyor.
        //Dosyaya loglama
        log.AddFile($"{Directory.GetCurrentDirectory()}\\LogFile\\log.txt", LogLevel.Error);
    });
});
//log kayýtý tutuyor.

//New leme için
// Extensionss extensionss = new Extensionss();
//extensionss.ContainerDependencies(services);
builder.Services.ContainerDependencies();// baðýmlýlýktan kurtulmak için Extension metod yazdýk
                                         //New leme için
builder.Services.AddAutoMapper(typeof(Program)); //mapping klasöründeki sýnýfý çaðýrýr.DTO daki sýnýf ile Entity deki sýnýfý eþleþtirir.
//builder.Services.AddTransient<IValidator<AnnouncementAddDto>, AnnouncementValidator>();
//builder.Services.AddTransient<IValidator<AnnouncementUpdateDto>, AnnouncementUpdateValidator>();
//Yukarýdaki 2 satýrý extensionss sýnýfýna metot yazarak dahil ettik ve aþaðýdaki tek satýrlýk kod ile çaðýrdýk. 
builder.Services.CustomValidator();//DTO ile ValidationRules teki sýnýflarý iliþkilendiriyoruz ve container içindeki sýnýfa metot yazýlýyor.
// Routing => programda urldeki tüm ifadelerin lowercase olmasý için yani küçük harfe dönüþtürür.
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});
builder.Services.AddControllersWithViews().AddFluentValidation(); //validation larý çaðýrýr.
//identity  // proje seviyesinde authentication için
builder.Services.AddMvc(config =>
{
    var policy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()   // kullanýcý mutlaka authenticate olacak
    .Build();
    config.Filters.Add(new AuthorizeFilter(policy));
});

//Dil yüklemesi komutlarý
builder.Services.AddLocalization(opt =>
{
    opt.ResourcesPath = "Resources";  // Resources adlý klasörden bilgileri çekecek
    //klasörü oluþtururken ona göre ayarlama yapýlýyor örnek-->_MemberLayout Areas/Member/Views/Shared þeklinde yapý oluþturulmalýdýr.
});
builder.Services.AddMvc().AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix).AddDataAnnotationsLocalization();
//Dil yüklemesi komutlarý

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Member/Login/SignIn/";  // eðer kullanýcý sisteme giriþ yapmamýþsa buraya yönlendirsin
});
//identity yapýlandýrýlmasý ekleniyor

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Admin/ErrorPage/Error404", "?code={0}");//404 sayfasýný çaðýrýr.
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseRouting();

app.UseAuthorization();

//Dil yüklemesi çaðýrma
//sað tuþ add newitemden Resource.resx seçilip ismi Index.es.resx yapýldý.
//builder.Services.Configure<RequestLocalizationOptions>(options =>
//{
//    options.SetDefaultCulture("fr");
//    options.AddSupportedUICultures("tr", "en", "fr");
//    options.FallBackToParentUICultures = true;
//    options.RequestCultureProviders.Clear();
//});


//app.UseRequestLocalization();
var supportedCultures = new[] { "en", "fr", "es", "gr", "tr", "de" };  // desteklenen diller
var localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(supportedCultures[1]).AddSupportedCultures(supportedCultures).AddSupportedUICultures(supportedCultures); // dillerin görünüm sayfasýna eklenmesi
app.UseRequestLocalization(localizationOptions);
//Dil yüklemesi çaðýrma

app.MapControllerRoute(
           name: "areas",
           pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
         );
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();