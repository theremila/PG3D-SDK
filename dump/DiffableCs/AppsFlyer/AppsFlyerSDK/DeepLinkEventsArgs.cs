namespace AppsFlyerSDK;

public class DeepLinkEventsArgs : EventArgs
{
	public Dictionary<String, Object> deepLink; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DeepLinkStatus <status>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DeepLinkError <error>k__BackingField; //Field offset: 0x1C

	public DeepLinkError error
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DeepLinkStatus status
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DeepLinkEventsArgs(string str) { }

	[CompilerGenerated]
	public DeepLinkError get_error() { }

	[CompilerGenerated]
	public DeepLinkStatus get_status() { }

	public string getAfSub1() { }

	public string getAfSub2() { }

	public string getAfSub3() { }

	public string getAfSub4() { }

	public string getAfSub5() { }

	public string getCampaign() { }

	public string getCampaignId() { }

	public string getClickHttpReferrer() { }

	public Dictionary<String, Object> getDeepLinkDictionary() { }

	private string getDeepLinkParameter(string name) { }

	public string getDeepLinkValue() { }

	public string getMatchType() { }

	public string getMediaSource() { }

	public bool isDeferred() { }

}
