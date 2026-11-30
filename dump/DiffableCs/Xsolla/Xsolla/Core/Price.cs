namespace Xsolla.Core;

public class Price
{
	public string amount; //Field offset: 0x10
	public string amount_without_discount; //Field offset: 0x18
	public string currency; //Field offset: 0x20

	public Price() { }

	public float GetAmount() { }

	public float GetAmountWithoutDiscount() { }

}
