using System.Text.RegularExpressions;

using ca1.Models;
using ca1.Services;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ca1.ViewModels;

public partial class PlaceOrderViewModel : ObservableObject {
  [ObservableProperty]
  public partial List<string>? Categories {get; set;} 

  [ObservableProperty]
  public partial List<CategorizedItems>? CategorizedItemsForSale { get; set; } 

  private Dictionary<Category, string> _imagesForCategories = new Dictionary<Category, string> {
      {Category.HotDrinks, "img_hot_drink.png"},
      {Category.ColdDrinks, "img_cold_drink.png"},
      {Category.Other, "img_food.png"}
  };

  public PlaceOrderViewModel(IItemService itemService) {
    //First initialise the properties
    Categories = new List<string>(Enum.GetNames<Category>().Length);
    CategorizedItemsForSale = new List<CategorizedItems>();
    
    //Now load values to those properties (this service defines these as reference data) 
    LoadItemsIntoDictionary(itemService.ItemsForSale);
    
    //Add logs to alloow me to set a breakpoint _after_ logic to load the ref data completes
    System.Diagnostics.Debug.WriteLine("Created the PlaceOrder View Model");
  }

  private void LoadItemsIntoDictionary(List<Item> itemsForSale) {
    var r = new Regex(@"
                (?<=[A-Z])(?=[A-Z][a-z]) |
                 (?<=[^A-Z])(?=[A-Z]) |
                 (?<=[A-Za-z])(?=[^A-Za-z])", RegexOptions.IgnorePatternWhitespace);
    
    //Test the regex
    System.Diagnostics.Debug.WriteLine($"{Category.HotDrinks} => '{r.Replace(Category.HotDrinks.ToString(), " ")}'");
    
    //Loop through each item and create the categorizedItem
    foreach (Item i in itemsForSale) {
      CategorizedItems? ci = CategorizedItemsForSale.Find(ci => ci.Category == i.Category);

      if (ci == null) {
        ci = new CategorizedItems(i.Category, 
            r.Replace(i.Category.ToString(), " "),
            $"img_{r.Replace(i.Category.ToString(), "_").ToLower()}.png");
        CategorizedItemsForSale.Add(ci);
      }
      ci.AddItem(i);
    }
  }
  
  [RelayCommand]
  public async void CheckoutOrder() {
    
    //Navigate to the next page (Checkout)
    // await Shell.Current.GoToAsync(CheckoutPage.NAME);
    await Shell.Current.CurrentPage.DisplayAlertAsync("Checkout", "Placing order with your server", "OK");
  }

}
