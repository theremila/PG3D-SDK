namespace Xsolla.Core;

public class StoreItemPromotion
{
	internal class Bonus
	{
		public string sku; //Field offset: 0x10
		public int quantity; //Field offset: 0x18

		public Bonus() { }

	}

	internal class Discount
	{
		public string percent; //Field offset: 0x10
		public string value; //Field offset: 0x18

		public Discount() { }

	}

	internal class PromotionLimits
	{
		internal class PerUser
		{
			public int available; //Field offset: 0x10
			public int total; //Field offset: 0x14

			public PerUser() { }

		}

		public PerUser per_user; //Field offset: 0x10

		public PromotionLimits() { }

	}

	public string name; //Field offset: 0x10
	public string date_start; //Field offset: 0x18
	public string date_end; //Field offset: 0x20
	public Discount discount; //Field offset: 0x28
	public Bonus[] bonus; //Field offset: 0x30
	public PromotionLimits limits; //Field offset: 0x38

	public StoreItemPromotion() { }

}
