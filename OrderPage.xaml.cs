namespace ca1;

public partial class OrderPage : ContentPage {
  public OrderPage() {
    InitializeComponent();
  }

  private void OnClickedCheckout(object? sender, EventArgs e) {
    Navigation.PushAsync(new CheckoutPage());
  }

  private void OnTapOrderHistory(object? sender, TappedEventArgs e) {
    Navigation.PushAsync(new OrderHistoryPage());
  }

  private void OnTapComment(object? sender, TappedEventArgs e) {
    Navigation.PushAsync(new CommentPage());
  }
}
