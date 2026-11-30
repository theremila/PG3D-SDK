namespace Xsolla.GameKeys;

public class GameItem
{
	internal class Unit
	{
		public string sku; //Field offset: 0x10
		public string type; //Field offset: 0x18
		public bool is_free; //Field offset: 0x20
		public Price price; //Field offset: 0x28
		public VirtualPrice[] virtual_prices; //Field offset: 0x30
		public string drm_name; //Field offset: 0x38
		public string drm_sku; //Field offset: 0x40
		public bool has_keys; //Field offset: 0x48
		public bool is_pre_order; //Field offset: 0x49
		public string release_date; //Field offset: 0x50

		public Unit() { }

	}

	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string type; //Field offset: 0x20
	public string unit_type; //Field offset: 0x28
	public string description; //Field offset: 0x30
	public string image_url; //Field offset: 0x38
	public StoreItemGroup[] groups; //Field offset: 0x40
	public StoreItemAttribute[] attributes; //Field offset: 0x48
	public Unit[] unit_items; //Field offset: 0x50

	public GameItem() { }

}
