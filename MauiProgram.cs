using ca1.Services;

using Microsoft.Extensions.Logging;

using ca1.ViewModels;
using ca1.Views;

namespace ca1;

public static class MauiProgram {
  public static MauiApp CreateMauiApp() {
    var builder = MauiApp.CreateBuilder();
    builder
        .UseMauiApp<App>()
        .ConfigureFonts(fonts => {
          fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
          fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });

    //Instantiate the View Models
    builder.Services.AddSingleton<SplashPageViewModel>();
    builder.Services.AddSingleton<PlaceOrderViewModel>();
    
    // ...Now the Views
    builder.Services.AddSingleton<SplashPage>();
    builder.Services.AddSingleton<PlaceOrderPage>();

    // ... and last, the Services
    builder.Services.AddSingleton<IItemService, ItemService>(); //register the concrete ItemService for supply when the interface is requested
    
#if DEBUG
    builder.Logging.AddDebug();
#endif

    return builder.Build();
  }
}