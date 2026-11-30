namespace HuaweiMobileServices.Ads.InstallReferrer;

public class InstallReferrerClient : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public InstallReferrerClient Build() { }

		public Builder SetTest(bool isTest) { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static InstallReferrerClient() { }

	public InstallReferrerClient(AndroidJavaObject javaObject) { }

	public InstallReferrerClient() { }

	public void EndConnection() { }

	public ReferrerDetails GetInstallReferrer() { }

	public bool IsReady() { }

	public static Builder NewBuilder() { }

	public void StartConnection(InstallReferrerStateListener listener) { }

}
