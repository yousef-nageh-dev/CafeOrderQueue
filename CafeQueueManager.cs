public class CafeQueueManager
{
    private readonly Queue<Order> _orders = new();

    public bool AddOrder(string customerName, string item)
    {
        if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(item))
        {
            Console.WriteLine("Rejected: Customer name and item cannot be blank.");
            return false;
        }

        var order = new Order(customerName.Trim(), item.Trim());
        _orders.Enqueue(order);
        Console.WriteLine($"Added: {order}");
        return true;
    }

    public void ServeNextOrder()
    {
        if (_orders.Count == 0)
        {
            Console.WriteLine("No orders waiting in the queue.");
            return;
        }

        Order served = _orders.Dequeue();
        Console.WriteLine($"Served: {served}");
    }

    public void ShowWaitingOrders()
    {
        Console.WriteLine($"Waiting orders ({_orders.Count}):");
        if (_orders.Count == 0)
        {
            Console.WriteLine("  None");
            return;
        }

        int index = 1;
        foreach (var order in _orders)
        {
            Console.WriteLine($"  {index++}. {order}");
        }
    }
}
