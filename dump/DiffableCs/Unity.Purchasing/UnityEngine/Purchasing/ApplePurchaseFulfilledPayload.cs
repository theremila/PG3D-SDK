namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal sealed class ApplePurchaseFulfilledPayload : IPurchaseFulfilledPayload
{
	[CompilerGenerated]
	private string <JwsRepresentation>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <OriginalTransactionId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private OwnershipType <Ownership>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <AppReceipt>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <AppAccountToken>k__BackingField; //Field offset: 0x30

	public string AppAccountToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string AppReceipt
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string JwsRepresentation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string OriginalTransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OwnershipType Ownership
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ApplePurchaseFulfilledPayload() { }

	[CompilerGenerated]
	public string get_AppAccountToken() { }

	[CompilerGenerated]
	public string get_AppReceipt() { }

	[CompilerGenerated]
	public string get_JwsRepresentation() { }

	[CompilerGenerated]
	public string get_OriginalTransactionId() { }

	[CompilerGenerated]
	public OwnershipType get_Ownership() { }

	[CompilerGenerated]
	public void set_AppAccountToken(string value) { }

	[CompilerGenerated]
	public void set_AppReceipt(string value) { }

	[CompilerGenerated]
	public void set_JwsRepresentation(string value) { }

	[CompilerGenerated]
	public void set_OriginalTransactionId(string value) { }

	[CompilerGenerated]
	public void set_Ownership(OwnershipType value) { }

}
