namespace Xsolla.Cart;

public class PromocodeReward
{
	internal class BonusItem
	{
		public RewardItem item; //Field offset: 0x10
		public int quantity; //Field offset: 0x18

		public BonusItem() { }

	}

	internal class Discount
	{
		public string percent; //Field offset: 0x10

		public Discount() { }

	}

	internal class DiscountedItems
	{
		public string sku; //Field offset: 0x10
		public Discount discount; //Field offset: 0x18

		public DiscountedItems() { }

	}

	internal class RewardItem
	{
		public string sku; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string type; //Field offset: 0x20
		public string description; //Field offset: 0x28
		public string image_url; //Field offset: 0x30
		public UnitItem[] unit_items; //Field offset: 0x38

		public RewardItem() { }

	}

	internal class UnitItem
	{
		public string sku; //Field offset: 0x10
		public string type; //Field offset: 0x18
		public string name; //Field offset: 0x20
		public string drm_name; //Field offset: 0x28
		public string drm_sku; //Field offset: 0x30

		public UnitItem() { }

	}

	public BonusItem[] bonus; //Field offset: 0x10
	public Discount discount; //Field offset: 0x18
	public DiscountedItems discounted_items; //Field offset: 0x20
	public bool is_selectable; //Field offset: 0x28

	public PromocodeReward() { }

}
