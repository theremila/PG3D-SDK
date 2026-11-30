namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
public sealed class CheckoutResult
{
	[CompilerGenerated]
	private readonly CheckoutCloseReason <CloseReason>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FinalUrl>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Error>k__BackingField; //Field offset: 0x20

	public CheckoutCloseReason CloseReason
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CheckoutResult(CheckoutCloseReason closeReason, string finalUrl = null, string error = null) { }

	[CompilerGenerated]
	public CheckoutCloseReason get_CloseReason() { }

	[CompilerGenerated]
	public string get_Error() { }

}
