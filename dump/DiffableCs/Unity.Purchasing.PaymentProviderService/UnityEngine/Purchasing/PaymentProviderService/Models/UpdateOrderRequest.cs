namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "update-order-request")]
[Preserve]
internal class UpdateOrderRequest
{
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	internal enum StatusOptions : int
	{
		Fulfilled = 1,
		Cancelled = 2,
		Revoked = 3,
	}

	[CompilerGenerated]
	private readonly StatusOptions <Status>k__BackingField; //Field offset: 0x10

	[DataMember(Name = "status", IsRequired = True, EmitDefaultValue = True)]
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	public StatusOptions Status
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[Preserve]
	public UpdateOrderRequest(StatusOptions status) { }

	[CompilerGenerated]
	public StatusOptions get_Status() { }

}
