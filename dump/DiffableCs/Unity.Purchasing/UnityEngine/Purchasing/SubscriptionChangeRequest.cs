namespace UnityEngine.Purchasing;

internal class SubscriptionChangeRequest
{
	[CompilerGenerated]
	private readonly Order <CurrentOrder>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CartItem <NewSubscriptionItem>k__BackingField; //Field offset: 0x18

	internal Order CurrentOrder
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal Product NewSubscription
	{
		internal get { } //Length: 27
	}

	internal CartItem NewSubscriptionItem
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	[CompilerGenerated]
	internal Order get_CurrentOrder() { }

	internal Product get_NewSubscription() { }

	[CompilerGenerated]
	internal CartItem get_NewSubscriptionItem() { }

}
