namespace ca1;

public partial class CommentPage : ContentPage {
  public CommentPage() {
    InitializeComponent();
  }

  private async void OnClickedSubmit(object? sender, EventArgs e) {
    //Submit the comment (In _real_ app, would submit to a remote WebAPI
    await DisplayAlertAsync("Thank you",
        "Thank you for this review. Your comments are important to Coffee cafe and we will treat this review with the attention it deserves",
        "OK");
    Navigation.PopAsync();
  }
}
