namespace HuaweiMobileServices.Nearby.Discovery;

public class ConnectInfo : JavaObjectWrapper
{

	public string AuthCode
	{
		 get { } //Length: 103
	}

	public string EndpointName
	{
		 get { } //Length: 103
	}

	public bool IsRemoteConnect
	{
		 get { } //Length: 103
	}

	public ConnectInfo(AndroidJavaObject javaObject) { }

	public string get_AuthCode() { }

	public string get_EndpointName() { }

	public bool get_IsRemoteConnect() { }

}
