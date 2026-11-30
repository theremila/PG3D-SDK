namespace HuaweiMobileServices.Nearby;

public class NearbyApiContext : JavaObjectWrapper
{
	private static readonly AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public string ApiKey
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public static NearbyApiContext Instance
	{
		 get { } //Length: 153
	}

	private static NearbyApiContext() { }

	public NearbyApiContext(AndroidJavaObject javaObject) { }

	public string get_ApiKey() { }

	public static NearbyApiContext get_Instance() { }

	public void set_ApiKey(string value) { }

}
