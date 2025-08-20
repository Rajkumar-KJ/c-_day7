using System;

class Order
{
    public int OrderId;
    public double Amount;
   

    public Order(int orderId, double amount)
    {
        OrderId = orderId;
        Amount = amount;
    }

    public void ShowOrder()
    {
        Console.WriteLine($"Order ID: {OrderId}, Amount: {Amount}");
    }
}

class OnlineOrder : Order
{
    public string PaymentMode;

    public OnlineOrder(int orderId, double amount, string paymentMode)
        : base(orderId, amount)
    {
        PaymentMode = paymentMode;
    }

    public void ShowPayment()
    {
        Console.WriteLine($"Payment Mode: {PaymentMode}");
    }
}

class ExpressOrder : OnlineOrder
{
    public string DeliverySpeed;

    public ExpressOrder(int orderId, double amount, string paymentMode, string speed)
        : base(orderId, amount, paymentMode)
    {
        DeliverySpeed = speed;
    }

    public void ShowDelivery()
    {
        Console.WriteLine($"Delivery Speed: {DeliverySpeed}");
    }
}


