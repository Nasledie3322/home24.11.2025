namespace MiniLibraryAPI.Entities;

public class Order : BaseEntity
{
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }

    public ICollection<OrderBook>? OrderBooks { get; set; }
}