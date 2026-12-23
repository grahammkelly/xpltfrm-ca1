using ca1.Models;

namespace ca1.Services;

public interface IItemService {
  public List<Item> ItemsForSale { get; }
}

public class ItemService : IItemService {
  private List<Item> _itemsForSale = new List<Item>();
  
  List<Item> IItemService.ItemsForSale {
    get => _itemsForSale;
  }
  
  public ItemService() {
    // Load items for sale. Should be from something dynamic, but just hard coding for now
    LoadItemsForSaleFromFile();
    System.Diagnostics.Debug.WriteLine("ItemService loaded");
  }

  //Loading from a JSON file, but we could replace this with an implementation reading from DB
  // This is based upon sugegstion on hgiow to access/read the Resources bundled with the application from
  //    https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/storage/file-system-helpers?view=net-maui-10.0&tabs=android
  private void LoadItemsForSaleFromFile() {
    Stream jsonStream = FileSystem.OpenAppPackageFileAsync("ItemsForSale.json").GetAwaiter().GetResult();
    string json = new StreamReader(jsonStream).ReadToEnd();
    
    _itemsForSale = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Item>>(json) ?? new List<Item>();
  }
}
