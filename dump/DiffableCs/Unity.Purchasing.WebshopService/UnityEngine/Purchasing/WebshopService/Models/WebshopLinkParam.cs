namespace UnityEngine.Purchasing.WebshopService.Models;

[DataContract(Name = "WebshopLinkParam")]
[Preserve]
internal class WebshopLinkParam
{
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	internal enum TypeOptions : int
	{
		SessionToken = 1,
		Locale = 2,
		Currency = 3,
		Country = 4,
		CatalogListingId = 5,
		ImpressionId = 6,
		AppleAcquisition = 7,
		AppleServices = 8,
		AppleLinkOut = 9,
		Google = 10,
		CustomReferenceId = 11,
		Metadata = 12,
		LinkOutSessionId = 13,
	}

	[CompilerGenerated]
	private readonly TypeOptions <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Value>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "type", IsRequired = True, EmitDefaultValue = True)]
	[JsonConverter(typeof(StringEnumConverter))]
	[Preserve]
	public TypeOptions Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[DataMember(Name = "value", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public WebshopLinkParam(TypeOptions type, string value) { }

	[CompilerGenerated]
	public TypeOptions get_Type() { }

	[CompilerGenerated]
	public string get_Value() { }

}
