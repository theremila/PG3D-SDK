namespace Xsolla.Inventory;

public class InventoryItem
{
	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string description; //Field offset: 0x20
	public string type; //Field offset: 0x28
	public string virtual_item_type; //Field offset: 0x30
	public StoreItemAttribute[] attributes; //Field offset: 0x38
	public StoreItemGroup[] groups; //Field offset: 0x40
	public string image_url; //Field offset: 0x48
	public Nullable<Int32> quantity; //Field offset: 0x50
	public Nullable<Int32> remaining_uses; //Field offset: 0x58
	public string instance_id; //Field offset: 0x60

	public VirtualItemType VirtualItemType
	{
		 get { } //Length: 260
	}

	public InventoryItem() { }

	public VirtualItemType get_VirtualItemType() { }

}
