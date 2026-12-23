using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ca1.ViewModels;

namespace ca1.Views {
  public partial class PlaceOrderPage : ContentPage {
    public const string NAME = "PlaceOrder";

    public PlaceOrderPage(PlaceOrderViewModel viewModel) {
      InitializeComponent();
      BindingContext = viewModel;
    }
  }
}

