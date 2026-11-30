namespace UnityEngine.Purchasing.PaymentProviderService.PaymentProvider;

[Preserve]
internal class RegisterLinkOutSessionRequest : PaymentProviderApiBaseRequest
{
	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <EnvironmentId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LinkOutSessionRegisterRequest <LinkOutSessionRegisterRequest>k__BackingField; //Field offset: 0x20
	private string PathAndQueryParams; //Field offset: 0x28

	[Preserve]
	public string EnvironmentId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public LinkOutSessionRegisterRequest LinkOutSessionRegisterRequest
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
	public RegisterLinkOutSessionRequest(string projectId, string environmentId, LinkOutSessionRegisterRequest linkOutSessionRegisterRequest) { }

	public Byte[] ConstructBody() { }

	public Dictionary<String, String> ConstructHeaders(IAccessToken accessToken, Configuration operationConfiguration = null) { }

	public string ConstructUrl(string requestBasePath) { }

	[CompilerGenerated]
	public string get_EnvironmentId() { }

	[CompilerGenerated]
	public LinkOutSessionRegisterRequest get_LinkOutSessionRegisterRequest() { }

	[CompilerGenerated]
	public string get_ProjectId() { }

}
