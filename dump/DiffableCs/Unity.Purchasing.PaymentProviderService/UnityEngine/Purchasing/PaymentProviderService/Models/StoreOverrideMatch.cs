namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "store-override-match")]
[Preserve]
internal class StoreOverrideMatch
{
	[CompilerGenerated]
	private readonly string <USku>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Type>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "type", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "uSku", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string USku
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public StoreOverrideMatch(string uSku, string type) { }

	[CompilerGenerated]
	public string get_Type() { }

	[CompilerGenerated]
	public string get_USku() { }

}
