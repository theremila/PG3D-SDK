namespace Xsolla.Inventory;

public class ConsumeItem
{
	public string sku; //Field offset: 0x10
	public Nullable<Int32> quantity; //Field offset: 0x18
	public string instance_id; //Field offset: 0x20

	public ConsumeItem() { }

}
