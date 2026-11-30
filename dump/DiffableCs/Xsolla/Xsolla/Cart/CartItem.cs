namespace Xsolla.Cart;

public class CartItem
{
	internal class Group
	{
		public string external_id; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public Group() { }

	}

	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string type; //Field offset: 0x20
	public string virtual_item_type; //Field offset: 0x28
	public string description; //Field offset: 0x30
	public string image_url; //Field offset: 0x38
	public StoreItemAttribute[] attributes; //Field offset: 0x40
	public bool is_free; //Field offset: 0x48
	public bool is_bonus; //Field offset: 0x49
	public Group[] groups; //Field offset: 0x50
	public Price price; //Field offset: 0x58
	public VirtualPrice[] virtual_prices; //Field offset: 0x60
	public InventoryOptions inventory_options; //Field offset: 0x68
	public int quantity; //Field offset: 0x70

	public CartItem() { }

}
