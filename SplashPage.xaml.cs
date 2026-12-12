using System.ComponentModel;

namespace ca1;

public partial class SplashPage : ContentPage {
  private bool ReadyToLogin {
    get => (!String.IsNullOrWhiteSpace(username)) && (!String.IsNullOrWhiteSpace(phoneNum));
  }
  
  string username = string.Empty;
  string phoneNum = string.Empty;

  public SplashPage() {
    InitializeComponent();
    
    UsernameEntry.Text = Preferences.Get("username", "");
    username = UsernameEntry.Text;
    PhoneNumEntry.Text = Preferences.Get("phoneNum", "");
    phoneNum = PhoneNumEntry.Text;
    
    ContinueBtn.IsEnabled = ReadyToLogin;
  }

  private void OnChangedUsername(object? sender, PropertyChangedEventArgs e) {
    username = UsernameEntry.Text;
    ContinueBtn.IsEnabled = ReadyToLogin;
  }

  private void OnChangedPhoneNum(object? sender, PropertyChangedEventArgs e) {
    //Should validate that phone number is valid
    phoneNum = PhoneNumEntry.Text;
    ContinueBtn.IsEnabled = ReadyToLogin;
  }

  private async void OnClickedContinue(object? sender, EventArgs e) {
    //We know the login criteria is met because the button is only enabled if they _are_ met
    Preferences.Set("username", username);
    Preferences.Set("phoneNum", phoneNum);
    
    await Shell.Current.GoToAsync(nameof(OrderPage));
  }
}