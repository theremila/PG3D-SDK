namespace Xsolla.GameKeys;

public class GameKeyItems
{
	internal class GameKeyItem
	{
		public string sku; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string type; //Field offset: 0x20
		public string description; //Field offset: 0x28
		public string image_url; //Field offset: 0x30
		public bool is_free; //Field offset: 0x38
		public Price price; //Field offset: 0x40
		public VirtualPrice[] virtual_prices; //Field offset: 0x48
		public string drm_name; //Field offset: 0x50
		public string drm_sku; //Field offset: 0x58
		public bool has_keys; //Field offset: 0x60
		public bool is_pre_order; //Field offset: 0x61
		public string release_date; //Field offset: 0x68
		public StoreItemGroup[] groups; //Field offset: 0x70
		public StoreItemAttribute[] attributes; //Field offset: 0x78

		public GameKeyItem() { }

	}

	public GameKeyItem[] items; //Field offset: 0x10

	public GameKeyItems() { }

}
