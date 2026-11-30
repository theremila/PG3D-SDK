namespace Xsolla.GameKeys;

public class GameOwnership
{
	internal class Item
	{
		public string name; //Field offset: 0x10
		public string description; //Field offset: 0x18
		public int project_id; //Field offset: 0x20
		public string game_sku; //Field offset: 0x28
		public string drm; //Field offset: 0x30
		public string image_url; //Field offset: 0x38
		public bool is_pre_order; //Field offset: 0x40
		public StoreItemAttribute[] attributes; //Field offset: 0x48

		public Item() { }

	}

	public bool has_more; //Field offset: 0x10
	public int total_items_count; //Field offset: 0x14
	public Item[] items; //Field offset: 0x18

	public GameOwnership() { }

}
