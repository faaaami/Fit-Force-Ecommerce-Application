namespace SupplementStore.Domain.Entities;

public static class OrderStatuses
{
    public const string Pending = "Pending";       // placed; COD, or online awaiting payment
    public const string Paid = "Paid";             // online payment received
    public const string Processing = "Processing"; // confirmed by the store, being packed
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";
}

public static class PaymentMethods
{
    public const string Cod = "COD";
    public const string Online = "Online";
}
