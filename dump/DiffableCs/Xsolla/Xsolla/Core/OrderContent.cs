namespace Xsolla.Core;

public class OrderContent
{
	public Price price; //Field offset: 0x10
	public VirtualPrice virtual_price; //Field offset: 0x18
	public string is_free; //Field offset: 0x20
	public OrderItem[] items; //Field offset: 0x28

	public OrderContent() { }

}
