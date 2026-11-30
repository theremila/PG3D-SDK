namespace Xsolla.Catalog;

public class CouponReward
{
	internal class BonusItem
	{
		public RewardItem item; //Field offset: 0x10
		public int quantity; //Field offset: 0x18

		public BonusItem() { }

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
	public bool is_selectable; //Field offset: 0x18

	public CouponReward() { }

}
