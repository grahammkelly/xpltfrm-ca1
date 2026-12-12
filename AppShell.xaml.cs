namespace ca1;

public partial class AppShell : Shell {
  public AppShell() {
    InitializeComponent();
    Routing.RegisterRoute(nameof(OrderPage), typeof(OrderPage));
  }
}