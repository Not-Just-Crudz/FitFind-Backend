namespace FitFind.Domain.Enums;

public enum PaymentProviderType
{
    Unknown = 0,
    Stripe = 1,
    PayPal = 2,
    Square = 3,
    Braintree = 4,
    ApplePay = 5,
    GooglePay = 6,
    BankTransfer = 7,
    Cash = 8,
    Wallet = 9,
    Other = 10
}
