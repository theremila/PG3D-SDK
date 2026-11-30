namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "player")]
[Preserve]
internal class Player
{
	[CompilerGenerated]
	private readonly string <PlayerId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <DisplayName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Locale>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlayerIdentity <Identity>k__BackingField; //Field offset: 0x28

	[DataMember(Name = "displayName", EmitDefaultValue = False)]
	[Preserve]
	public string DisplayName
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

	[DataMember(Name = "locale", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Locale
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "playerId", EmitDefaultValue = False)]
	[Preserve]
	public string PlayerId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public Player(string locale, PlayerIdentity identity, string playerId = null, string displayName = null) { }

	[CompilerGenerated]
	public string get_DisplayName() { }

	[CompilerGenerated]
	public PlayerIdentity get_Identity() { }

	[CompilerGenerated]
	public string get_Locale() { }

	[CompilerGenerated]
	public string get_PlayerId() { }

}
