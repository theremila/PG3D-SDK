namespace UnityEngine.Purchasing.PaymentProviderService.PaymentProvider;

[Preserve]
internal class LookupStoreOverridesRequest : PaymentProviderApiBaseRequest
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, String> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__10_0(string v) { }

	}

	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Store>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<String> <StoreOverrideId>k__BackingField; //Field offset: 0x20
	private string PathAndQueryParams; //Field offset: 0x28

	[Preserve]
	public string ProjectId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public string Store
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public List<String> StoreOverrideId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public LookupStoreOverridesRequest(string projectId, string store, List<String> storeOverrideId = null) { }

	public Byte[] ConstructBody() { }

	public Dictionary<String, String> ConstructHeaders(IAccessToken accessToken, Configuration operationConfiguration = null) { }

	public string ConstructUrl(string requestBasePath) { }

	[CompilerGenerated]
	public string get_ProjectId() { }

	[CompilerGenerated]
	public string get_Store() { }

	[CompilerGenerated]
	public List<String> get_StoreOverrideId() { }

}
