namespace ca1;

public partial class CheckoutPage : ContentPage {
  public CheckoutPage() {
    InitializeComponent();
  }

  private void OnClickedPayAtTil(object? sender, EventArgs e) {
    //Display a random number between 100 and 999 to act as the order number that can be told to the cashier
    int orderNum = new Random().Next(100, 999);
    
    //Display this number as the order number that can be paid for at the til in a dialog box
    // Mark the order as fulfilled in the order history
    // Remove from the 'ongoing orders' (in-memory) 

    Navigation.PopAsync();  //Navigate back to the Order Page
  }

  private void OnClickedCancel(object? sender, EventArgs e) {
    //Cancel the in-memory order and remove from the order history
    
    Navigation.PopAsync();  //Navigate back to the Order Page
  }

  private void OnClickedPayByCC(object? sender, EventArgs e) {
    Navigation.PushAsync(new CCPaymentPage());
  }

  private void OnTapComment(object? sender, TappedEventArgs e) {
    Navigation.PushAsync(new CommentPage());
  }
}
