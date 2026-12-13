using System.Collections.Immutable;

namespace ca1.dao;

// Data Access Objects. Classes defined purely for interacting with the raw (stored) data, generally not-displayable

//Reference data: The servers in our imaginary cafe
// Each made up of their name, and an image
public class Server {
  private static long _lastId = 0L;
      
  private long _id = _lastId++;
  public long id {
    get => _id;
  }

  public string Name { get; set; } = "";
  public string ImgUrl { get; set; } = "";
}

public enum Category {
  HotDrink,
  ColdDrink,
  Other
}

//Reference data: The items sold in our imaginary cafe (cappuccino, latte, croissant, etc.)
// Each made up of the item name, unit price and category
public class Item {
  public long Id { get; set; } = 0L;
  public Category Category { get; set; } = Category.Other;
  public string Name { get; set; } = "";
  public double UnitPrice { get; set; } = 0.0d;
}

//Each line of the order (for example 3 lattes or 1 cappuccino, etc.)
public class ItemOrder {
  public long Id { get; set; } = 0L;
  public long ItemId { get; set; } = 0L;
  public int Amount { get; set; } = 0;
}

//Past Orders (and a single unfulfilled one for the ongoing order)
// Special instructions would be 'Extra hot, low fat', etc.
public class Order {
  //In a 'real' system, I would also have an ID for the user and (possibly) for the deviceId
  
  public long Id { get; set; } = 0L;
  
  public DateTime OrderDateTime { get; set; } = DateTime.Now;
  public bool Fulfilled { get; set; } = false;
  
  private List<ItemOrder> _itemOrders = new List<ItemOrder>();
  public IReadOnlyList<ItemOrder> ItemOrders { get => ImmutableList.ToImmutableList(_itemOrders); }
  
  public string SpecialInstructions { get; set; } = "";
  
  //Returns an Order to allow for chaining 
  public Order AddItemOrder(ItemOrder itemOrder) {
    _itemOrders.Add(itemOrder);
    return this;
  } 
}
