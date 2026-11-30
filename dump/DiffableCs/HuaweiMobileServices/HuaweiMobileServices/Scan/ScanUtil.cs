namespace HuaweiMobileServices.Scan;

public class ScanUtil : JavaObjectWrapper
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Action<HMSException> onFailure; //Field offset: 0x10
		public Action<String, HmsScan> onSuccess; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal void <StartScan>b__0(HMSException exception) { }

		internal void <StartScan>b__1(string text, HmsScan hmsScan) { }

	}

	private static readonly AndroidJavaClass scanKitBridge; //Field offset: 0x0
	private static readonly AndroidJavaClass scanUtil; //Field offset: 0x8

	public static int CAMERA_ININT_ERROR
	{
		 get { } //Length: 131
	}

	public static int ERROR_NO_CAMERA_PERMISSION
	{
		 get { } //Length: 131
	}

	public static int ERROR_NO_READ_PERMISSION
	{
		 get { } //Length: 131
	}

	public static string RESULT
	{
		 get { } //Length: 131
	}

	public static int SUCCESS
	{
		 get { } //Length: 131
	}

	private static ScanUtil() { }

	public ScanUtil(AndroidJavaObject javaObject) { }

	public ScanUtil() { }

	public static AndroidBitmap BuildBitmap(string content, int type, int width, int height, HmsBuildBitmapOption options) { }

	public static AndroidBitmap CompressBitmap(string path) { }

	public static HmsScan[] DecodeWithBitmap(AndroidBitmap bitmap, HmsScanAnalyzerOptions format) { }

	public static int get_CAMERA_ININT_ERROR() { }

	public static int get_ERROR_NO_CAMERA_PERMISSION() { }

	public static int get_ERROR_NO_READ_PERMISSION() { }

	public static string get_RESULT() { }

	public static int get_SUCCESS() { }

	public static void StartScan(Action<String, HmsScan> onSuccess, Action<HMSException> onFailure, HmsScanAnalyzerOptions options) { }

}
