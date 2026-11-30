namespace PuppeteerSharp;

internal class Response : IResponse
{
	private static readonly Regex _extraInfoLines; //Field offset: 0x0
	private readonly CDPSession _client; //Field offset: 0x10
	private readonly bool _fromDiskCache; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<String, String> <Headers>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HttpStatusCode <Status>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Request <Request>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly SecurityDetails <SecurityDetails>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <FromServiceWorker>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <StatusText>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly RemoteAddress <RemoteAddress>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly TaskCompletionSource<Boolean> <BodyLoadedTaskWrapper>k__BackingField; //Field offset: 0x60

	internal TaskCompletionSource<Boolean> BodyLoadedTaskWrapper
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override Dictionary<String, String> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static Response() { }

	internal Response(CDPSession client, Request request, ResponsePayload responseMessage, ResponseReceivedExtraInfoResponse extraInfo) { }

	[CompilerGenerated]
	internal TaskCompletionSource<Boolean> get_BodyLoadedTaskWrapper() { }

	[CompilerGenerated]
	public override Dictionary<String, String> get_Headers() { }

	private string ParseStatusTextFromExtrInfo(ResponseReceivedExtraInfoResponse extraInfo) { }

}
