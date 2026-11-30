namespace UnityEngine.Purchasing.WebshopService.WebshopLink;

[Preserve]
internal class CreateWebshopLinkRequest : WebshopLinkApiBaseRequest
{
	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <EnvironmentId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly WebshopLinkRequest <WebshopLinkRequest>k__BackingField; //Field offset: 0x20
	private string PathAndQueryParams; //Field offset: 0x28

	[Preserve]
	public string EnvironmentId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public string ProjectId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public WebshopLinkRequest WebshopLinkRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public CreateWebshopLinkRequest(string projectId, string environmentId, WebshopLinkRequest webshopLinkRequest) { }

	public Byte[] ConstructBody() { }

	public Dictionary<String, String> ConstructHeaders(IAccessToken accessToken, Configuration operationConfiguration = null) { }

	public string ConstructUrl(string requestBasePath) { }

	[CompilerGenerated]
	public string get_EnvironmentId() { }

	[CompilerGenerated]
	public string get_ProjectId() { }

	[CompilerGenerated]
	public WebshopLinkRequest get_WebshopLinkRequest() { }

}
