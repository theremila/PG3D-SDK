namespace UnityEngine.Purchasing.Stores.Data.Insights.Models;

[Nullable(0)]
[NullableContext(2)]
internal sealed class PurchaseFailedEvent : IEventVariant
{
	[CompilerGenerated]
	private FailureReason <FailureReason>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <FailureMessage>k__BackingField; //Field offset: 0x18

	public string FailureMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public FailureReason FailureReason
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PurchaseFailedEvent() { }

	[CompilerGenerated]
	public string get_FailureMessage() { }

	[CompilerGenerated]
	public FailureReason get_FailureReason() { }

	[CompilerGenerated]
	public void set_FailureMessage(string value) { }

	[CompilerGenerated]
	public void set_FailureReason(FailureReason value) { }

}
