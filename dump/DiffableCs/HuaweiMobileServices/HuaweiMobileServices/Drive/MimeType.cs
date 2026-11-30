namespace HuaweiMobileServices.Drive;

public class MimeType
{
	public static string DEFAULT; //Field offset: 0x0
	public static IMap<String, String> MIME_TYPE_MAP; //Field offset: 0x8

	private static MimeType() { }

	public MimeType() { }

	private static void InitMap() { }

	public static string MimeTypeFromSuffix(string suffix) { }

}
