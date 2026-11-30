namespace Xsolla.Inventory;

public class TimeLimitedItem
{
	public string sku; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public string type; //Field offset: 0x20
	public string description; //Field offset: 0x28
	public string image_url; //Field offset: 0x30
	public string status; //Field offset: 0x38
	public Nullable<Int64> expired_at; //Field offset: 0x40
	public string virtual_item_type; //Field offset: 0x50
	[JsonProperty("class")]
	public string subscription_class; //Field offset: 0x58

	public SubscriptionStatusType Status
	{
		 get { } //Length: 176
	}

	public TimeLimitedItem() { }

	public SubscriptionStatusType get_Status() { }

}
