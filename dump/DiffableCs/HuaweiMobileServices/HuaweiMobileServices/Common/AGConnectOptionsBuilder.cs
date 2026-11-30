namespace HuaweiMobileServices.Common;

public class AGConnectOptionsBuilder : JavaObjectWrapper
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static AGConnectOptionsBuilder() { }

	public AGConnectOptionsBuilder(AndroidJavaObject javaObject) { }

	public AGConnectOptions Build() { }

	public AGConnectOptionsBuilder SetApiKey(string apiKey) { }

	public AGConnectOptionsBuilder SetAppId(string appId) { }

	public AGConnectOptionsBuilder SetClientId(string clientId) { }

	public AGConnectOptionsBuilder SetClientSecret(string clientSecret) { }

	public AGConnectOptionsBuilder SetCPId(string cpId) { }

	public AGConnectOptionsBuilder SetCustomValue(string key, string value) { }

	public AGConnectOptionsBuilder SetInputStream(AndroidJavaObject inputStream) { }

	public AGConnectOptionsBuilder SetPackageName(string packageName) { }

	public AGConnectOptionsBuilder SetProductId(string productId) { }

	public AGConnectOptionsBuilder SetRoutePolicy(AGCRoutePolicy routePolicy) { }

}
