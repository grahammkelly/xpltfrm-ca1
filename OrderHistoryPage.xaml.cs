namespace ca1;

public partial class OrderHistoryPage : ContentPage {
  public OrderHistoryPage() {
    InitializeComponent();
  }

  private void OnTapComment(object? sender, TappedEventArgs e) {
    Navigation.PushAsync(new CommentPage());
  }
}
