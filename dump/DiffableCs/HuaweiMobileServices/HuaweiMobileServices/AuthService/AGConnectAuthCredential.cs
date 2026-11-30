namespace HuaweiMobileServices.AuthService;

public class AGConnectAuthCredential : JavaObjectWrapper
{
	private static AndroidJavaClass javaClass; //Field offset: 0x0
	public static int Anonymous; //Field offset: 0x8
	public static int HMS_Provider; //Field offset: 0xC
	public static int Facebook_Provider; //Field offset: 0x10
	public static int Twitter_Provider; //Field offset: 0x14
	public static int WeiXin_Provider; //Field offset: 0x18
	public static int HWGame_Provider; //Field offset: 0x1C
	public static int QQ_Provider; //Field offset: 0x20
	public static int WeiBo_Provider; //Field offset: 0x24
	public static int Google_Provider; //Field offset: 0x28
	public static int GoogleGame_Provider; //Field offset: 0x2C
	public static int SelfBuild_Provider; //Field offset: 0x30
	public static int Phone_Provider; //Field offset: 0x34
	public static int Email_Provider; //Field offset: 0x38

	private static AGConnectAuthCredential() { }

	public AGConnectAuthCredential(AndroidJavaObject javaObject) { }

	public int GetProvider() { }

}
