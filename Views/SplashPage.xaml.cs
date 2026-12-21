using System.ComponentModel;
using ca1.ViewModels;

namespace ca1.Views;

public partial class SplashPage : ContentPage {
  public const string NAME = "Splash";

  public SplashPage(SplashPageViewModel viewModel) {
    InitializeComponent();
    BindingContext = viewModel;
  }
}