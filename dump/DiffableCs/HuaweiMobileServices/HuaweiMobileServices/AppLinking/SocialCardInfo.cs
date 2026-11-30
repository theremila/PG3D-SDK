namespace HuaweiMobileServices.AppLinking;

public class SocialCardInfo : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public SocialCardInfo Build() { }

		public Builder SetDescription(string description) { }

		public Builder SetImageUrl(string imageUrl) { }

		public Builder SetTitle(string title) { }

	}

	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static SocialCardInfo() { }

	public SocialCardInfo(AndroidJavaObject javaObject) { }

	public SocialCardInfo() { }

	public static Builder NewBuilder() { }

}
