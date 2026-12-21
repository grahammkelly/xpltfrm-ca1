namespace ca1.Models;

public class ItemOrder {
  public Item Item { get; set; }
  public uint NumOrdered { get; set; } = 0;

  public double ItemCost {
    get => Item.Price * NumOrdered;
  }

  public ItemOrder(Item item) {
    this.Item = item;
  }
}

public class Order {
  private static ulong nextId = 1L;

  public ulong Id { get; set; } = nextId++;
  public string UserName { get; set; } = string.Empty;  //In anticipation of the app having an actual back-end, many users can place otders, not just those on the current device
  public DateTime OrderDateTime { get; set; }
  public List<ItemOrder> ItemOrders { get; } = new List<ItemOrder>();
  public string SpecialInstructions { get; set; } = string.Empty;
  public bool Fulfilled { get; set; } = true; //Only 1 order per user can be unfulfilled, so 'false' is the exceptional value, not true. 

  public double OrderCost {
    get => ItemOrders.Sum(io => io.ItemCost);
  }

  public static Order NewOrder(string userName) {
    return new Order(userName, DateTime.Now) {
        Fulfilled = false;
    };
  }

  public Order(string userName, DateTime orderDateTime) {
    UserName = userName;
    OrderDateTime = orderDateTime;
  }

  public Order(ulong id, string userName, DateTime orderDateTime) : this(userName, orderDateTime) {
    Id = id;

    //Make sure my 'nextId' is always more than the already used ones
    if (id >= nextId) {
      nextId = id + 1;
    }
  }

  public void IncrementOrderForItem(Item item) {
    int ItemIdx = ItemOrders.FindIndex(0, io => io.Equals(item));
    if (ItemIdx == -1) {
      ItemOrders.Add(new ItemOrder(item));
      ItemIdx = ItemOrders.Count - 1;
    }

    ItemOrders[ItemIdx].NumOrdered++; //Increment the number ordered by 1
  }
  
}

