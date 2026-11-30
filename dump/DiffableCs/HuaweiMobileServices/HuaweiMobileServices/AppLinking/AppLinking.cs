namespace HuaweiMobileServices.AppLinking;

public class AppLinking : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public AppLinking BuildAppLinking() { }

		public ITask<ShortAppLinking> BuildShortAppLinking() { }

		public ITask<ShortAppLinking> BuildShortAppLinking(LENGTH length) { }

		public Builder SetAndroidLinkInfo(AndroidLinkInfo androidLinkInfo) { }

		public Builder SetCampaignInfo(CampaignInfo campaignInfo) { }

		public Builder SetDeepLink(string deepLink) { }

		public Builder SetExpireMinute(long expireMinute) { }

		public Builder SetIsShowPreview(bool isShowPreview) { }

		public Builder SetLongLink(string longLink) { }

		public Builder SetPreviewType(LinkingPreviewType previewType) { }

		public Builder SetSocialCardInfo(SocialCardInfo socialCardInfo) { }

		public Builder SetUriPrefix(string uriPrefix) { }

	}

	internal enum LinkingPreviewType : int
	{
		AppInfo = 0,
		SocialInfo = 1,
	}

	internal class LinkingPreviewTypeWrapper : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass javaClass; //Field offset: 0x0
		public static readonly LinkingPreviewTypeWrapper AppInfo; //Field offset: 0x8
		public static readonly LinkingPreviewTypeWrapper SocialInfo; //Field offset: 0x10

		private static LinkingPreviewTypeWrapper() { }

		public LinkingPreviewTypeWrapper(AndroidJavaObject javaObject) { }

		public static LinkingPreviewTypeWrapper GetLinkingPreviewType(LinkingPreviewType linkingPreviewType) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static AppLinking() { }

	public AppLinking(AndroidJavaObject javaObject) { }

	public string GetUri() { }

	public static Builder NewBuilder() { }

}
