namespace HuaweiMobileServices.Utils;

public class AndroidBitmapFactory : JavaObjectWrapper
{
	private const string CLASS_NAME; //Field offset: 0x0
	private static AndroidJavaClass BitmapFactoryClass; //Field offset: 0x0

	private static AndroidBitmapFactory() { }

	public AndroidBitmapFactory(AndroidJavaObject javaObject) { }

	public static AndroidJavaObject DecodeFile(string fileName) { }

}
