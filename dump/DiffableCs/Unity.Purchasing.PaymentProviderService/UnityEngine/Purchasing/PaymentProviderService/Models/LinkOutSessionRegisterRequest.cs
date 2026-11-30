namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "link-out-session-register-request")]
[Preserve]
internal class LinkOutSessionRegisterRequest
{
	[CompilerGenerated]
	private readonly PlayerIdentity <Identity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DeviceInfo <DeviceInfo>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "deviceInfo", EmitDefaultValue = False)]
	[Preserve]
	public DeviceInfo DeviceInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "identity", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public PlayerIdentity Identity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public LinkOutSessionRegisterRequest(PlayerIdentity identity, DeviceInfo deviceInfo = null) { }

	[CompilerGenerated]
	public DeviceInfo get_DeviceInfo() { }

	[CompilerGenerated]
	public PlayerIdentity get_Identity() { }

}
