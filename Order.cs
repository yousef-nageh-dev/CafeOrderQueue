public class Order
{
    public string CustomerName { get; }
    public string Item { get; }

    public Order(string customerName, string item)
    {
        CustomerName = customerName;
        Item = item;
    }

    public override string ToString() => $"{CustomerName} - {Item}";
}
