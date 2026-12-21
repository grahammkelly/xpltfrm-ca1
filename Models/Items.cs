namespace ca1.Models;

public enum Category {
  HotDrink,
  ColdDrink,
  Other,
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
