namespace ca1.Models;

//
// @Gerald, when I asked about properties in an Enum in class, you mentioned you could not think of any reason to do it
// and I could not think of a scenario.
//
// First real usage in C# in anger and it occurred to me here.
//
// In Java I'd have:
// ```
// public enum Category {
//   ColdDrink ("Cold Drink", <...Img Source...>),
//   HotDrink ("Hot Drink", ...),
//   Other ...etc.
//
//   public readonly string name;
//   public readonly string imgSrc;
//
//   private Category(string name, string imgSrc) {...}
// }
// ```
// And I'd be able to access as `Category.HotDrink.imgSrc`, etc. (TBH, if I defined a `ToString`, could also refer to
// `Category.HotDrink` and have the readable name output!)
//
// In C#, I will need additional logic and structures to tie readable names and images (or any other property of the
// enum) to the category or just hard code the values in code abstracted from here (where it makes sense logically).
//
public enum Category {
  HotDrinks,
  ColdDrinks,
  Other,  //I always have a comma at the end of hard coded arrays or enums in case I add more later!
}

public class Item {
  private static ulong nextId = 1L;

  public ulong Id { get; } =  nextId++;
  public Category Category { get; set; } = Category.Other;
  public string Name { get; set; } = string.Empty;
  public string ImgSrc { get; set; } = string.Empty;
  public double Price { get; set; } = 0.0D;
  public bool Available { get; set; } = false;  //Not used, but in anticipation of 'PastOrders' having links to unavailable items
}

public class CategorizedItems {
  
  public Category Category { get; set; }
  public string CategoryText { get; set; }
  public List<Item> Items { get; private set; }
  public string ImageSrc { get; }

  public CategorizedItems(Category category, string categoryText, string imageSrc) {
    Category = category;
    CategoryText = categoryText;
    ImageSrc = imageSrc;
    Items = new List<Item>();
  }

  public void AddItem(Item item) {
    if (item.Category == this.Category) {
      Items.Add(item);
    } else {
      throw new InvalidDataException($"Unable to add a '{item.Category}' item to CategorizedItems for '{this.Category}'");
    }
  }
}
