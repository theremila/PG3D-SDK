namespace HuaweiMobileServices.Common;

public class AGConnectInstance : JavaObjectWrapper
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0

	private static AGConnectInstance() { }

	public AGConnectInstance(AndroidJavaObject javaObject) { }

	public static AGConnectInstance BuildInstance(AGConnectOptionsBuilder optionsBuilder) { }

	public static AGConnectInstance GetInstance() { }

	public AGConnectOptions GetOptions() { }

	public static void Initialize() { }

	public static void Initialize(AGConnectOptionsBuilder optionsBuilder) { }

}
