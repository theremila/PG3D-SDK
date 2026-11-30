namespace Xsolla.Core;

public class VirtualPrice
{
	internal class CalculatedPrice
	{
		public string amount; //Field offset: 0x10
		public string amount_without_discount; //Field offset: 0x18

		public CalculatedPrice() { }

	}

	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string type; //Field offset: 0x20
	public string description; //Field offset: 0x28
	public string image_url; //Field offset: 0x30
	public string amount; //Field offset: 0x38
	public string amount_without_discount; //Field offset: 0x40
	public CalculatedPrice calculated_price; //Field offset: 0x48
	public bool is_default; //Field offset: 0x50

	public VirtualPrice() { }

	public int GetAmount() { }

	public string GetAmountRaw() { }

	public int GetAmountWithoutDiscount() { }

	public string GetAmountWithoutDiscountRaw() { }

}
