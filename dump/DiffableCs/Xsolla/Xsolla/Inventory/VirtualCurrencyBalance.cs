namespace Xsolla.Inventory;

public class VirtualCurrencyBalance
{
	public string sku; //Field offset: 0x10
	public string type; //Field offset: 0x18
	public string name; //Field offset: 0x20
	public int amount; //Field offset: 0x28
	public string description; //Field offset: 0x30
	public string image_url; //Field offset: 0x38

	public VirtualCurrencyBalance() { }

}
