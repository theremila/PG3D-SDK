namespace Xsolla.Subscriptions;

public class PlanCharge
{
	public float amount; //Field offset: 0x10
	public Nullable<Single> setup_fee; //Field offset: 0x14
	public string currency; //Field offset: 0x20

	public PlanCharge() { }

}
