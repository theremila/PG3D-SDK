namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "link-out-session-register-response")]
[Preserve]
internal class LinkOutSessionRegisterResponse
{
	[CompilerGenerated]
	private readonly Guid <LinkOutSessionId>k__BackingField; //Field offset: 0x10

	[DataMember(Name = "linkOutSessionId", EmitDefaultValue = False)]
	[Preserve]
	public Guid LinkOutSessionId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[Preserve]
	public LinkOutSessionRegisterResponse(Guid linkOutSessionId = null) { }

	[CompilerGenerated]
	public Guid get_LinkOutSessionId() { }

}
