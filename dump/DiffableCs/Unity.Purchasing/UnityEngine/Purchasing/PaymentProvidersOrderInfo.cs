namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal class PaymentProvidersOrderInfo : OrderInfo, IPaymentProvidersOrderInfo
{
	[CompilerGenerated]
	private readonly string <CustomReferenceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IReadOnlyDictionary<String, String> <Metadata>k__BackingField; //Field offset: 0x30

	[NullableContext(1)]
	public PaymentProvidersOrderInfo(string transactionID, string storeName, string customReferenceId, Dictionary<String, String> metadata) { }

}
