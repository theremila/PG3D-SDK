namespace UnityEngine.Purchasing.PaymentProviderService.PaymentProvider;

[Preserve]
internal class UpdateOrderRequest : PaymentProviderApiBaseRequest
{
	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <EnvironmentId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <OrderId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly UpdateOrderRequest <UpdateOrderRequestParameter>k__BackingField; //Field offset: 0x28
	private string PathAndQueryParams; //Field offset: 0x30

	[Preserve]
	public string EnvironmentId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public string OrderId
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
	public UpdateOrderRequest UpdateOrderRequestParameter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public UpdateOrderRequest(string projectId, string environmentId, string orderId, UpdateOrderRequest updateOrderRequestParameter) { }

	public Byte[] ConstructBody() { }

	public Dictionary<String, String> ConstructHeaders(IAccessToken accessToken, Configuration operationConfiguration = null) { }

	public string ConstructUrl(string requestBasePath) { }

	[CompilerGenerated]
	public string get_EnvironmentId() { }

	[CompilerGenerated]
	public string get_OrderId() { }

	[CompilerGenerated]
	public string get_ProjectId() { }

	[CompilerGenerated]
	public UpdateOrderRequest get_UpdateOrderRequestParameter() { }

}
