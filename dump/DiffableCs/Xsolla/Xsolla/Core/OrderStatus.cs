namespace Xsolla.Core;

public class OrderStatus
{
	public int order_id; //Field offset: 0x10
	public string status; //Field offset: 0x18
	public OrderContent content; //Field offset: 0x20

	public OrderStatus() { }

}
