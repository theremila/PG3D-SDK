namespace Xsolla.Subscriptions;

public class PlanItem
{
	public int plan_id; //Field offset: 0x10
	public string plan_external_id; //Field offset: 0x18
	public string plan_group_id; //Field offset: 0x20
	public string plan_type; //Field offset: 0x28
	public string plan_name; //Field offset: 0x30
	public string plan_description; //Field offset: 0x38
	public Nullable<DateTime> plan_start_date; //Field offset: 0x40
	public Nullable<DateTime> plan_end_date; //Field offset: 0x50
	public Nullable<Int32> trial_period; //Field offset: 0x60
	public Period period; //Field offset: 0x68
	public PlanCharge charge; //Field offset: 0x70
	public PlanPromotion promotion; //Field offset: 0x78

	public PlanType PlanType
	{
		 get { } //Length: 71
	}

	public PlanItem() { }

	public PlanType get_PlanType() { }

}
