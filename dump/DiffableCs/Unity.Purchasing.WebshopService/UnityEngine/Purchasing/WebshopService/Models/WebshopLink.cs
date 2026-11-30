namespace UnityEngine.Purchasing.WebshopService.Models;

[DataContract(Name = "WebshopLink")]
[Preserve]
internal class WebshopLink
{
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <Live>k__BackingField; //Field offset: 0x18

	[DataMember(Name = "live", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public bool Live
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "url", IsRequired = True, EmitDefaultValue = True)]
	[Preserve]
	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public WebshopLink(string url, bool live) { }

	[CompilerGenerated]
	public bool get_Live() { }

	[CompilerGenerated]
	public string get_Url() { }

}
