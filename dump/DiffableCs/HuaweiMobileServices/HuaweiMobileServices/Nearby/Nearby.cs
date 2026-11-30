namespace HuaweiMobileServices.Nearby;

public static class Nearby
{
	private static readonly AndroidJavaClass androidJavaClass; //Field offset: 0x0

	public static DiscoveryEngine DiscoveryEngine
	{
		 get { } //Length: 302
	}

	public static MessageEngine MessageEngine
	{
		 get { } //Length: 302
	}

	public static TransferEngine TransferEngine
	{
		 get { } //Length: 302
	}

	public static string Version
	{
		 get { } //Length: 163
	}

	public static WifiShareEngine WifiShareEngine
	{
		 get { } //Length: 302
	}

	private static Nearby() { }

	public static DiscoveryEngine get_DiscoveryEngine() { }

	public static MessageEngine get_MessageEngine() { }

	public static TransferEngine get_TransferEngine() { }

	public static string get_Version() { }

	public static WifiShareEngine get_WifiShareEngine() { }

	public static MessageEngine MessageEngineWithOption(MessageOption messageOption) { }

}
