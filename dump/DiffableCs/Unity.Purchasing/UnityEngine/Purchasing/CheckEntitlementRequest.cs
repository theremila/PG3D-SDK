namespace UnityEngine.Purchasing;

internal class CheckEntitlementRequest
{
	[CompilerGenerated]
	private readonly Product <ProductToCheck>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action<Entitlement> <OnChecked>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <RemainingListings>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private EntitlementStatus <BestStatus>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private string <LastMessage>k__BackingField; //Field offset: 0x28

	internal EntitlementStatus BestStatus
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal string LastMessage
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal Action<Entitlement> OnChecked
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal Product ProductToCheck
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal int RemainingListings
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	[CompilerGenerated]
	internal EntitlementStatus get_BestStatus() { }

	[CompilerGenerated]
	internal string get_LastMessage() { }

	[CompilerGenerated]
	internal Action<Entitlement> get_OnChecked() { }

	[CompilerGenerated]
	internal Product get_ProductToCheck() { }

	[CompilerGenerated]
	internal int get_RemainingListings() { }

	[CompilerGenerated]
	internal void set_BestStatus(EntitlementStatus value) { }

	[CompilerGenerated]
	internal void set_LastMessage(string value) { }

	[CompilerGenerated]
	internal void set_RemainingListings(int value) { }

}
