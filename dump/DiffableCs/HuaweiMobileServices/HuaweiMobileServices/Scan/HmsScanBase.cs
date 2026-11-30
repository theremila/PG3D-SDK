namespace HuaweiMobileServices.Scan;

public class HmsScanBase : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public static int ALL_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int AZTEC_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODABAR_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODE128_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODE39_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int CODE93_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int DATAMATRIX_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int EAN13_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int EAN8_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int ITF14_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int OTHER_FORM
	{
		 get { } //Length: 130
	}

	public static int PDF417_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int QRCODE_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int UPCCODE_A_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	public static int UPCCODE_E_SCAN_TYPE
	{
		 get { } //Length: 130
	}

	private static HmsScanBase() { }

	public HmsScanBase(AndroidJavaObject javaObject) { }

	public HmsScanBase(string originalValue, int scanType, string showResult, int scanTypeForm, Byte[] originValueByte, Point[] cornerPoints, HmsScanAnalyzerOptions options) { }

	public static int get_ALL_SCAN_TYPE() { }

	public static int get_AZTEC_SCAN_TYPE() { }

	public static int get_CODABAR_SCAN_TYPE() { }

	public static int get_CODE128_SCAN_TYPE() { }

	public static int get_CODE39_SCAN_TYPE() { }

	public static int get_CODE93_SCAN_TYPE() { }

	public static int get_DATAMATRIX_SCAN_TYPE() { }

	public static int get_EAN13_SCAN_TYPE() { }

	public static int get_EAN8_SCAN_TYPE() { }

	public static int get_ITF14_SCAN_TYPE() { }

	public static int get_OTHER_FORM() { }

	public static int get_PDF417_SCAN_TYPE() { }

	public static int get_QRCODE_SCAN_TYPE() { }

	public static int get_UPCCODE_A_SCAN_TYPE() { }

	public static int get_UPCCODE_E_SCAN_TYPE() { }

	public Rect GetBorderRect() { }

	public Point[] GetCornerPoints() { }

	public AndroidBitmap GetOriginalBitmap() { }

	public string GetOriginalValue() { }

	public Byte[] GetOriginValueByte() { }

	public int GetScanType() { }

	public int GetScanTypeForm() { }

	public string GetShowResult() { }

	public double GetZoomValue() { }

}
