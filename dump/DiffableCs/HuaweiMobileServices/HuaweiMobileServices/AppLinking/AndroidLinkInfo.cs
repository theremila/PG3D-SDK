namespace HuaweiMobileServices.AppLinking;

public class AndroidLinkInfo : JavaObjectWrapper
{
	internal enum AndroidOpenType : int
	{
		AppGallery = 0,
		LocalMarket = 1,
		CustomUrl = 2,
	}

	internal class AndroidOpenTypeWrapper : JavaObjectWrapper
	{
		private static readonly AndroidJavaClass javaClass; //Field offset: 0x0
		public static readonly AndroidOpenTypeWrapper AppGallery; //Field offset: 0x8
		public static readonly AndroidOpenTypeWrapper LocalMarket; //Field offset: 0x10
		public static readonly AndroidOpenTypeWrapper CustomUrl; //Field offset: 0x18

		private static AndroidOpenTypeWrapper() { }

		public AndroidOpenTypeWrapper(AndroidJavaObject javaObject) { }

		public static AndroidOpenTypeWrapper GetLinkingPreviewType(AndroidOpenType androidOpenType) { }

	}

	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public Builder(string packageName) { }

		public AndroidLinkInfo Build() { }

		public Builder SetAndroidDeepLink(string androidDeepLink) { }

		public Builder SetFallbackUrl(string fallbackUrl) { }

		public Builder SetMinimumVersion(int minimumVersion) { }

		public Builder SetOpenType(AndroidOpenType androidDeepLink) { }

	}

	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static AndroidLinkInfo() { }

	public AndroidLinkInfo(AndroidJavaObject javaObject) { }

	public AndroidLinkInfo() { }

	public static Builder NewBuilder() { }

}
