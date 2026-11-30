namespace HuaweiMobileServices.AppLinking;

public class ResolvedLinkData : JavaObjectWrapper
{
	internal enum LinkType : int
	{
		AppLinking = 0,
		UnifiedLinking = 1,
	}


	public ResolvedLinkData(AndroidJavaObject javaObject) { }

	public ResolvedLinkData() { }

	public string GetCampaignMedium() { }

	public string GetCampaignName() { }

	public string GetCampaignSource() { }

	public long GetClickTimestamp() { }

	public string GetDeepLink() { }

	public string GetInstallSource() { }

	public LinkType GetLinkType() { }

	public string GetSocialDescription() { }

	public string GetSocialImageUrl() { }

	public string GetSocialTitle() { }

}
