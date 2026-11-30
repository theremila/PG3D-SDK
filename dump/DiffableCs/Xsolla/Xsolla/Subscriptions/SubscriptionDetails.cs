namespace Xsolla.Subscriptions;

public class SubscriptionDetails
{
	public int id; //Field offset: 0x10
	public int plan_id; //Field offset: 0x14
	public string plan_external_id; //Field offset: 0x18
	public string plan_name; //Field offset: 0x20
	public string plan_description; //Field offset: 0x28
	public Nullable<DateTime> plan_start_date; //Field offset: 0x30
	public Nullable<DateTime> plan_end_date; //Field offset: 0x40
	public Nullable<Int32> product_id; //Field offset: 0x50
	public string product_external_id; //Field offset: 0x58
	public string product_name; //Field offset: 0x60
	public string product_description; //Field offset: 0x68
	public string status; //Field offset: 0x70
	public bool is_in_trial; //Field offset: 0x78
	public Nullable<Int32> trial_period; //Field offset: 0x7C
	public Nullable<DateTime> date_create; //Field offset: 0x88
	public Nullable<DateTime> date_next_charge; //Field offset: 0x98
	public Nullable<DateTime> date_last_charge; //Field offset: 0xA8
	public SubscriptionCharge charge; //Field offset: 0xB8
	public Period period; //Field offset: 0xC0
	public Nullable<DateTime> date_end; //Field offset: 0xC8
	public bool is_renew_possible; //Field offset: 0xD8
	public bool is_change_to_non_renew_possible; //Field offset: 0xD9
	public bool is_change_plan_allowed; //Field offset: 0xDA

	public SubscriptionDetails() { }

}
