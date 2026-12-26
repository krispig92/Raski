using Krona.Groups;
using LifeHub.Identity;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Raski;
using Raski.Services;
using Raski.Services.Firebase;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var firebaseOptions = builder.Configuration.GetSection(FirebaseOptions.SectionName).Get<FirebaseOptions>()
    ?? new FirebaseOptions();
builder.Services.AddSingleton(firebaseOptions);

var environmentOptions = builder.Configuration.GetSection(AppEnvironmentOptions.SectionName).Get<AppEnvironmentOptions>()
    ?? new AppEnvironmentOptions();
builder.Services.AddSingleton(environmentOptions);

// Trip costs (B-057) live in Krona's database in the same Firebase project, read and written as the signed-in user.
var kronaOptions = builder.Configuration.GetSection(KronaOptions.SectionName).Get<KronaOptions>()
    ?? new KronaOptions();
builder.Services.AddSingleton(kronaOptions);
// Qualified: Krona.Groups.Services also has an IActivityService, like Raski.Services.
builder.Services.AddSingleton<Krona.Groups.Services.ICurrentUser, KronaCurrentUser>();
builder.Services.AddKronaGroups(options => options.DatabaseId = kronaOptions.DatabaseId);
builder.Services.AddSingleton<Krona.Groups.Services.ISwishNumberProvider, ProfileSwishNumberProvider>();

// The profile shared with the other LifeHub apps (B-138), in the same Firebase project.
builder.Services.AddLifeHubIdentity();
builder.Services.AddSingleton<ISwishNumberService, SwishNumberService>();

builder.Services.AddSingleton<FirebaseInterop>();
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSingleton<IThemeService, ThemeService>();
builder.Services.AddSingleton<ICollapseStateService, CollapseStateService>();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<IAllergyService, AllergyService>();
builder.Services.AddSingleton<IHouseholdService, HouseholdService>();
builder.Services.AddSingleton<IActivityService, ActivityService>();
builder.Services.AddSingleton<ITripService, TripService>();
builder.Services.AddSingleton<IIngredientService, IngredientService>();
builder.Services.AddSingleton<IMealService, MealService>();
builder.Services.AddSingleton<IMealSuggestionService, MealSuggestionService>();
builder.Services.AddSingleton<IBreakfastService, BreakfastService>();
builder.Services.AddSingleton<ITripDrinkService, TripDrinkService>();
builder.Services.AddSingleton<IBringItemService, BringItemService>();
builder.Services.AddSingleton<IBringSectionService, BringSectionService>();
builder.Services.AddSingleton<IPollService, PollService>();
builder.Services.AddSingleton<ITripPolicyService, TripPolicyService>();
builder.Services.AddSingleton<IShoppingListService, ShoppingListService>();
builder.Services.AddSingleton<ICarService, CarService>();
builder.Services.AddSingleton<ITripCostService, TripCostService>();
builder.Services.AddSingleton<IFeatureRequestService, FeatureRequestService>();
builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<IReleaseNotesService, ReleaseNotesService>();
builder.Services.AddSingleton<IErrorReportingService, ErrorReportingService>();
builder.Services.AddSingleton<ILoggerProvider, ErrorReportingLoggerProvider>();

await builder.Build().RunAsync();
