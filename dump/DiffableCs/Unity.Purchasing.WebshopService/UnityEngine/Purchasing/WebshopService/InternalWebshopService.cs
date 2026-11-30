namespace UnityEngine.Purchasing.WebshopService;

[Nullable(0)]
[NullableContext(1)]
internal class InternalWebshopService : IWebshopService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		private struct <<GetWebshopLink>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			[Nullable(0)]
			public AsyncTaskMethodBuilder<WebshopLinkData> <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass7_0 <>4__this; //Field offset: 0x20
			[Nullable(0)]
			private TaskAwaiter<Response`1<WebshopLink>> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(0)]
		public InternalWebshopService <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CreateWebshopLinkRequest request; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		[AsyncStateMachine(typeof(<<GetWebshopLink>b__0>d))]
		[NullableContext(0)]
		internal Task<WebshopLinkData> <GetWebshopLink>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetWebshopLink>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<WebshopLinkData> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public InternalWebshopService <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string catalogListingId; //Field offset: 0x28
		[Nullable(0)]
		public string impressionId; //Field offset: 0x30
		[Nullable(0)]
		public string locale; //Field offset: 0x38
		[Nullable(0)]
		public string currencyCode; //Field offset: 0x40
		[Nullable(0)]
		public string country; //Field offset: 0x48
		[Nullable(0)]
		public IReadOnlyList<WebshopExternalToken> externalTokens; //Field offset: 0x50
		[Nullable(0)]
		public string customReferenceId; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IReadOnlyDictionary<String, String> customMetadata; //Field offset: 0x60
		[Nullable(0)]
		public string linkOutSessionId; //Field offset: 0x68
		[Nullable(0)]
		private <>c__DisplayClass7_0 <>8__1; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<WebshopLinkParam> <linkParams>5__2; //Field offset: 0x78
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x80
		[Nullable(0)]
		private TaskAwaiter<WebshopLinkData> <>u__2; //Field offset: 0x88

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryGenerateSessionToken>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IWebshopServiceExceptionMapper m_ServiceExceptionMapper; //Field offset: 0x10
	private readonly IEnvironmentId m_EnvironmentId; //Field offset: 0x18
	private readonly ICloudProjectId m_CloudProjectId; //Field offset: 0x20
	private readonly IWebshopLinkApiClient m_WebshopLinkApiClient; //Field offset: 0x28
	private readonly Configuration m_Configuration; //Field offset: 0x30

	internal InternalWebshopService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	private static void AddIfPresent(List<WebshopLinkParam> list, TypeOptions type, string value) { }

	private void CheckForCloudProjectInfo() { }

	[AsyncStateMachine(typeof(<GetWebshopLink>d__7))]
	[NullableContext(2)]
	public override Task<WebshopLinkData> GetWebshopLink(string catalogListingId, string impressionId, string locale, string currencyCode, string country, IReadOnlyList<WebshopExternalToken> externalTokens, string customReferenceId, IReadOnlyDictionary<String, String> customMetadata, string linkOutSessionId) { }

	private static TypeOptions MapTokenType(WebshopExternalTokenType type) { }

	public override bool RestrictedTokensAvailable() { }

	internal static string SerializeMetadataToJson(IReadOnlyDictionary<String, String> metadata) { }

	[AsyncStateMachine(typeof(<TryGenerateSessionToken>d__8))]
	private Task<String> TryGenerateSessionToken() { }

}
