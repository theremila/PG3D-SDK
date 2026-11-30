namespace HuaweiMobileServices.Utils;

internal static class AndroidContext
{
	private static AndroidJavaClass mUnityPlayerClass; //Field offset: 0x0
	private static AndroidJavaObject mApplicationContextJava; //Field offset: 0x8

	public static AndroidJavaObject ActivityContext
	{
		 get { } //Length: 130
	}

	public static AndroidJavaObject ApplicationContext
	{
		 get { } //Length: 279
	}

	private static AndroidContext() { }

	public static AndroidJavaObject get_ActivityContext() { }

	public static AndroidJavaObject get_ApplicationContext() { }

}
