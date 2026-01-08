namespace Shop.Api.Features.Orders.Models;

public class Order(int id, DateTime orderDate, decimal total, int customerId, int productId, int quantity)
{
    public int Id { get;  } = id;
    public DateTime OrderDate { get;  } = orderDate;
    public decimal Total { get;  } = total;
    public int CustomerId { get;  } = customerId;
    public int ProductId { get;  } = productId;
    public int Quantity { get;  } = quantity;
}