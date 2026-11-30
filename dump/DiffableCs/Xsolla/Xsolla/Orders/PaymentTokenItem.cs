namespace Xsolla.Orders;

public class PaymentTokenItem
{
	public string Name; //Field offset: 0x10
	public string Amount; //Field offset: 0x18
	public string AmountBeforeDiscount; //Field offset: 0x20
	public string ImageUrl; //Field offset: 0x28
	public string Description; //Field offset: 0x30
	public Nullable<Int32> Quantity; //Field offset: 0x38
	public Nullable<Boolean> IsBonus; //Field offset: 0x40

	public PaymentTokenItem() { }

}
