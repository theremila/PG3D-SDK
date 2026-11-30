namespace PuppeteerSharp.Messaging;

internal class ContinueWithAuthRequest
{
	[CompilerGenerated]
	private string <RequestId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ContinueWithAuthRequestChallengeResponse <AuthChallengeResponse>k__BackingField; //Field offset: 0x18

	public ContinueWithAuthRequestChallengeResponse AuthChallengeResponse
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string RequestId
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ContinueWithAuthRequest() { }

	[CompilerGenerated]
	public void set_AuthChallengeResponse(ContinueWithAuthRequestChallengeResponse value) { }

	[CompilerGenerated]
	public void set_RequestId(string value) { }

}
