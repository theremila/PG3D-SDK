namespace UnityEngine.Purchasing.Exceptions;

internal class GoogleFinishTransactionException : IapException
{
	[CompilerGenerated]
	private readonly PurchaseFailureReason <FailureReason>k__BackingField; //Field offset: 0x90

	internal PurchaseFailureReason FailureReason
	{
		[CompilerGenerated]
		internal get { } //Length: 7
	}

	[NullableContext(1)]
	internal GoogleFinishTransactionException(PurchaseFailureReason failureReason, string message) { }

	[CompilerGenerated]
	internal PurchaseFailureReason get_FailureReason() { }

}
