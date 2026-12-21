using FitnessCenter.Core.Domain;
using FitnessCenter.Core.Patterns;
using FitnessCenter.Core.Repositories;
using FitnessCenter.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IAppConfiguration, AppConfiguration>();
builder.Services.AddSingleton<IMembershipPlanFactory, MembershipPlanFactory>();
builder.Services.AddSingleton<IFeeCalculationStrategy, StandardFeeStrategy>();

builder.Services.AddSingleton<IClassNotificationObserver, EmailNotificationObserver>();
builder.Services.AddSingleton<IClassNotificationObserver, SmsNotificationObserver>();
builder.Services.AddSingleton<IClassNotificationObserver, PushNotificationObserver>();

builder.Services.AddSingleton<IRepository<Member>, InMemoryRepository<Member>>();
builder.Services.AddSingleton<IRepository<FitnessClass>, InMemoryRepository<FitnessClass>>();
builder.Services.AddSingleton<IRepository<Booking>, InMemoryRepository<Booking>>();
builder.Services.AddSingleton<IRepository<Payment>, InMemoryRepository<Payment>>();

builder.Services.AddSingleton<FitnessCenterService>();
builder.Services.AddSingleton<IFitnessCenterService>(sp =>
    new CachedFitnessCenterService(
        sp.GetRequiredService<FitnessCenterService>(),
        sp.GetRequiredService<IAppConfiguration>()));

var app = builder.Build();

SeedData(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static void SeedData(IServiceProvider services)
{
    var service = services.GetRequiredService<IFitnessCenterService>();
    if (service.GetMembers().Any()) return;

    service.AddMember("M001", "Nguyen Van An", "an.nguyen@eiu.edu.vn", "0901234567", PlanType.Basic, 3);
    service.AddMember("M002", "Tran Thi Binh", "binh.tran@eiu.edu.vn", "0907654321", PlanType.Vip, 12);

    var tomorrow = DateTime.Today.AddDays(1);
    service.AddClass("Morning Yoga", Guid.NewGuid(), "Coach Linh", tomorrow.AddHours(7), tomorrow.AddHours(8), 15);
    service.AddClass("HIIT Cardio", Guid.NewGuid(), "Coach Minh", tomorrow.AddHours(18), tomorrow.AddHours(19), 20);
}
