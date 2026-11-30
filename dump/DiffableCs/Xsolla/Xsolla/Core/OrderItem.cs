namespace Xsolla.Core;

public class OrderItem
{
	public string sku; //Field offset: 0x10
	public int quantity; //Field offset: 0x18
	public string is_free; //Field offset: 0x20
	public Price price; //Field offset: 0x28

	public OrderItem() { }

}
