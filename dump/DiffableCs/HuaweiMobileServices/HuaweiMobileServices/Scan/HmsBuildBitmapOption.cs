namespace HuaweiMobileServices.Scan;

public class HmsBuildBitmapOption : JavaObjectWrapper
{
	internal class Creator : JavaObjectWrapper
	{
		public static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		private static Creator() { }

		public Creator(AndroidJavaObject javaObject) { }

		public Creator() { }

		public HmsBuildBitmapOption Create() { }

		public Creator SetBitmapBackgroundColor(int color) { }

		public Creator SetBitmapColor(int color) { }

		public Creator SetBitmapMargin(int margin) { }

		public Creator SetQRErrorCorrection(ErrorCorrectionLevel level) { }

		public Creator SetQRLogoBitmap(AndroidBitmap bitmap) { }

	}

	internal class ErrorCorrectionLevel : JavaObjectWrapper
	{
		public static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

		public string Value
		{
			 get { } //Length: 137
		}

		private static ErrorCorrectionLevel() { }

		public ErrorCorrectionLevel(AndroidJavaObject javaObject) { }

		public ErrorCorrectionLevel() { }

		public string get_Value() { }

	}

	public static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	private static HmsBuildBitmapOption() { }

	public HmsBuildBitmapOption(AndroidJavaObject javaObject) { }

	public HmsBuildBitmapOption() { }

	public virtual string ToString() { }

}
