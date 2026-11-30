namespace Xsolla.Orders;

internal class CreatePaymentTokenRequest
{
	internal class Purchase
	{
		internal class Checkout
		{
			public float amount; //Field offset: 0x10
			public string currency; //Field offset: 0x18

			public Checkout(float amount, string currency) { }

		}

		internal class Description
		{
			public string value; //Field offset: 0x10

			public Description(string value) { }

		}

		internal class Item
		{
			internal class Price
			{
				public string amount; //Field offset: 0x10
				public string amount_before_discount; //Field offset: 0x18

				public Price(string amount, string amount_before_discount = null) { }

			}

			public string name; //Field offset: 0x10
			public string image_url; //Field offset: 0x18
			public string description; //Field offset: 0x20
			public Price price; //Field offset: 0x28
			public Nullable<Int32> quantity; //Field offset: 0x30
			public Nullable<Boolean> is_bonus; //Field offset: 0x38

			public Item(string name, Price price, string image_url = null, string description = null, Nullable<Int32> quantity = null, Nullable<Boolean> is_bonus = null) { }

		}

		public Item[] items; //Field offset: 0x10
		public Description description; //Field offset: 0x18
		public Checkout checkout; //Field offset: 0x20

		public Purchase(Checkout checkout, Description description) { }

		public Purchase(Checkout checkout, Item[] items) { }

	}

	internal class Settings
	{
		public string return_url; //Field offset: 0x10
		public PayStationUI ui; //Field offset: 0x18
		public RedirectPolicy redirect_policy; //Field offset: 0x20
		public string currency; //Field offset: 0x28
		public string locale; //Field offset: 0x30
		public Nullable<Boolean> sandbox; //Field offset: 0x38
		public string external_id; //Field offset: 0x40
		public Nullable<Int32> payment_method; //Field offset: 0x48

		public Settings() { }

	}

	public Settings settings; //Field offset: 0x10
	public object custom_parameters; //Field offset: 0x18
	public Purchase purchase; //Field offset: 0x20

	public CreatePaymentTokenRequest(Purchase purchase, Settings settings, object custom_parameters) { }

}
