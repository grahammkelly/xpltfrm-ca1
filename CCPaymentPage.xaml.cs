namespace ca1;

public partial class CCPaymentPage : ContentPage {
  public CCPaymentPage() {
    InitializeComponent();
  }

  private void OnClickedChargeCC(object? sender, EventArgs e) {
    //Charge the CC (Pretend!)
    
    //Navigate back to the order page
    
    //We've gone Splash -> Order -> Checkout -> _here_. I want to return to the Order page, skipping the Checkout.
    // Below is modified from the accepted answer for Q #73950551 from StackOverflow - (https://stackoverflow.com/questions/73950551)
    // NavigationStack[0] would be _this_ page, so [1] would be the Checkout page. 
    Navigation.RemovePage(Navigation.NavigationStack[1]);
    Navigation.PopAsync();
    // TODO - Investigate - This does not seem to do what I need. Check with Gerard how to skip the previous page!
  }

  private void OnTapComment(object? sender, TappedEventArgs e) {
    Navigation.PushAsync(new CommentPage());
  }
}
