namespace Xsolla.Core;

public class StoreItem
{
	internal class InventoryOptions
	{
		internal class ConsumableOption
		{
			public Nullable<Int32> usages_count; //Field offset: 0x10

			public ConsumableOption() { }

		}

		internal class ExpirationPeriod
		{
			public string type; //Field offset: 0x10
			public int value; //Field offset: 0x18

			public ExpirationPeriod() { }

			public virtual string ToString() { }

			public TimeSpan ToTimeSpan() { }

		}

		public ConsumableOption consumable; //Field offset: 0x10
		public ExpirationPeriod expiration_period; //Field offset: 0x18

		public InventoryOptions() { }

	}

	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public StoreItemGroup[] groups; //Field offset: 0x20
	public StoreItemAttribute[] attributes; //Field offset: 0x28
	public string type; //Field offset: 0x30
	public string virtual_item_type; //Field offset: 0x38
	public string description; //Field offset: 0x40
	public string long_description; //Field offset: 0x48
	public string image_url; //Field offset: 0x50
	public bool is_free; //Field offset: 0x58
	public Price price; //Field offset: 0x60
	public VirtualPrice[] virtual_prices; //Field offset: 0x68
	public InventoryOptions inventory_options; //Field offset: 0x70
	public int order; //Field offset: 0x78
	public MediaListItem[] media_list; //Field offset: 0x80
	public StoreItemPromotion[] promotions; //Field offset: 0x88
	public StoreItemLimits limits; //Field offset: 0x90

	public VirtualItemType VirtualItemType
	{
		 get { } //Length: 187
	}

	public StoreItem() { }

	public VirtualItemType get_VirtualItemType() { }

}
