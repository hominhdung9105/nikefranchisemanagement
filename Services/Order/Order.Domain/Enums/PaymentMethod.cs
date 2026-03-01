namespace Order.Domain.Enums
{
    public enum PaymentMethod : byte
    {
        COD = 1, // Cash On Delivery
        Online = 2, // Online Payment (VNPay, MoMo, etc.)
        CashOnDelivery = 1, // Alias for COD
        CreditCard = 3,
        VNPay = 4,
        MoMo = 5,
        BankTransfer = 6
    }
}
