namespace UnityEngine.Purchasing.PaymentProviderService.PaymentProvider;

[Preserve]
internal class InitiatePaymentProviderOrderRequest : PaymentProviderApiBaseRequest
{
	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <EnvironmentId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly OrderRequest <OrderRequest>k__BackingField; //Field offset: 0x20
	private string PathAndQueryParams; //Field offset: 0x28

	[Preserve]
	public string EnvironmentId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public OrderRequest OrderRequest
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
	public InitiatePaymentProviderOrderRequest(string projectId, string environmentId, OrderRequest orderRequest) { }

	public Byte[] ConstructBody() { }

	public Dictionary<String, String> ConstructHeaders(IAccessToken accessToken, Configuration operationConfiguration = null) { }

	public string ConstructUrl(string requestBasePath) { }

	[CompilerGenerated]
	public string get_EnvironmentId() { }

	[CompilerGenerated]
	public OrderRequest get_OrderRequest() { }

	[CompilerGenerated]
	public string get_ProjectId() { }

}
