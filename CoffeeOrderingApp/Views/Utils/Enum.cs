namespace CoffeeOrderingApp.Utils;

public class Enum
{
    public enum UserRole { Customer, Staff, Manager }
    public enum UserStatus { Active, Inactive, Banned }

    public enum TableStatus { Available, Occupied, NeedsCleaning, Inactive }

    public enum OrderType { TakeAway, DineIn }
    public enum PaymentMethod { Cash, BankTransfer, Card }
    public enum OrderStatus { Unpaid, Paid, Cancelled }

    public enum PointTransactionType { Earn, Redeem, Adjust }
}