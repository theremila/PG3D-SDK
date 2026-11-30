namespace UnityEngine.Purchasing.WebshopService.Models;

[DataContract(Name = "WebshopLinkRequest")]
[Preserve]
internal class WebshopLinkRequest
{
	[CompilerGenerated]
	private readonly List<WebshopLinkParam> <Params>k__BackingField; //Field offset: 0x10

	[DataMember(Name = "params", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public List<WebshopLinkParam> Params
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public WebshopLinkRequest(List<WebshopLinkParam> params) { }

	[CompilerGenerated]
	public List<WebshopLinkParam> get_Params() { }

}
