using Microsoft.Extensions.DependencyInjection;

namespace ca1;

public partial class App : Application {
  public App() {
    InitializeComponent();
  }

  protected override Window CreateWindow(IActivationState? activationState) {
    return new Window(new AppShell());
  }
}