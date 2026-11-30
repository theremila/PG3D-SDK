namespace Xsolla.Cart;

public class RemovePromocodeFromCartResult
{
	internal class Item
	{
		public string sku; //Field offset: 0x10
		public StoreItemGroup[] groups; //Field offset: 0x18
		public string name; //Field offset: 0x20
		public string type; //Field offset: 0x28
		public string description; //Field offset: 0x30
		public string image_url; //Field offset: 0x38
		public int quantity; //Field offset: 0x40
		public bool is_free; //Field offset: 0x44

		public Item() { }

	}

	public string cart_id; //Field offset: 0x10
	public Price price; //Field offset: 0x18
	public bool is_free; //Field offset: 0x20
	public Item[] items; //Field offset: 0x28

	public RemovePromocodeFromCartResult() { }

}
