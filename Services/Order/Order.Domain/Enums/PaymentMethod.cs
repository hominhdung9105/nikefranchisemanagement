namespace Order.Domain.Enums
{
    public enum PaymentMethod : byte
    {
        CashOnDelivery = 1,
        CreditCard = 2,
        VNPay = 3,
        MoMo = 4,
        BankTransfer = 5
    }
}
