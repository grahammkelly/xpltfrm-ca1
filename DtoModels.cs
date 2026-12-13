using System.Collections.Immutable;

using ca1.dao;

namespace ca1.dto;

//Data Transfer Objects: Classes defined for passing the data around, generally displayable but can consist of the DAO's

public class ItemOrderDto {
  private static long _lastId = 0L;
  public static void SetNextId(long nextId) {
    if (nextId <= _lastId)
      throw new InvalidOperationException("The Item Order ID you are setting has already been allocated");
    _lastId = nextId-1;
  }


  public long Id { get; set; } = 0L;
  public Item Item { get; set; }
  public int Amount { get; set; }
  public double Cost {
    get => Amount * Item.UnitPrice;
  }

  public ItemOrder ToDao() {
    if (Id == 0L) {
      Id = _lastId++;
    }

    return new ItemOrder {
        Id = this.Id,
        ItemId = this.Item.Id,
        Amount = this.Amount
    };
  }
}
public class OrderDto {
  private static long _lastId = 0L;
  public static void SetNextId(long nextId) {
    if (nextId <= _lastId)
      throw new InvalidOperationException("The Order ID you are setting has already been allocated");
    _lastId = nextId-1;
  }
  
  public long Id { get; set; } = 0L;
  public DateTime OrderDateTime { get; set; } =  DateTime.Now;
  public bool Fulfilled { get; set; } = false;

  private List<ItemOrderDto> _itemOrders = new List<ItemOrderDto>();

  //Just sayin' - it's a pain in the arse that an ImmutableList is not a List!
  public IReadOnlyList<ItemOrderDto> ItemOrders {
    get => ImmutableList.ToImmutableList(_itemOrders);
  }
  
  public string SpecialInstructions { get; set; }

  public double TotalCost {
    get => _itemOrders.Sum(io => io.Cost);
  }

  public OrderDto AddItemOrder(ItemOrderDto itemOrder) {
    _itemOrders.Add(itemOrder);

    return this;  //Allow chaining
  }

  public Order ToDao() {
    if (Id == 0L) { //New order, give it the next ID in sequence
      Id = _lastId++;
    }

    Order dao = new Order {
        Id = this.Id,
        OrderDateTime = this.OrderDateTime,
        Fulfilled = this.Fulfilled,
        SpecialInstructions = this.SpecialInstructions
    };

    foreach (ItemOrderDto io in ItemOrders) {
      dao.AddItemOrder(io.ToDao());
    }

    return dao;
  }
}
