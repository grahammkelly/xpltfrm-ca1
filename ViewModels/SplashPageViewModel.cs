using ca1.Views;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ca1.ViewModels;

public partial class SplashPageViewModel : ObservableObject {
  //Example of enabling/disabling button based on values from observable fields from -
  // https://stackoverflow.com/questions/78085048/in-net-maui-using-mvvm-how-to-enable-disable-a-button-based-on-value-in-entry

  [ObservableProperty]
  [NotifyCanExecuteChangedFor(nameof(PlaceOrderCommand))]
  public partial string? UserName { get; set; }

  [ObservableProperty] 
  [NotifyCanExecuteChangedFor(nameof(PlaceOrderCommand))]
  public partial string? PhoneNum { get; set; }

  public SplashPageViewModel() {
    //Load any previously saved preferences
    UserName = Preferences.Get("userName", string.Empty);
    PhoneNum = Preferences.Get("phoneNum", string.Empty);
  }
  
  public bool CanPlaceOrder => 
      (!string.IsNullOrWhiteSpace(UserName)) && (!string.IsNullOrWhiteSpace(PhoneNum));

  [RelayCommand(CanExecute = nameof(CanPlaceOrder))]
  public async void PlaceOrder() {
    //Store the preferences.
    // No need to check if this is a valid action. The 'IsOK...' only allows this action to be selected is it IS valid
    Preferences.Set("userName", UserName);
    Preferences.Set("phoneNum", PhoneNum);
    
    //Navigate to the next page (PlaceOrder)
    await Shell.Current.GoToAsync($"//{PlaceOrderPage.NAME}");
  }
  
}
