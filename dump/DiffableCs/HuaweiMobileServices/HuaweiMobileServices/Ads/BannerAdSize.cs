namespace HuaweiMobileServices.Ads;

public class BannerAdSize : JavaObjectWrapper
{
	private const string CLASS_NAME; //Field offset: 0x0
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public bool AutoHeightSize
	{
		 get { } //Length: 103
	}

	public static BannerAdSize BANNER_SIZE_160_600
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_300_250
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_320_100
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_320_50
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_360_144
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_360_57
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_468_60
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_728_90
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_DYNAMIC
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_INVALID
	{
		 get { } //Length: 117
	}

	public static BannerAdSize BANNER_SIZE_SMART
	{
		 get { } //Length: 117
	}

	public bool DynamicSize
	{
		 get { } //Length: 103
	}

	public bool FullWidthSize
	{
		 get { } //Length: 103
	}

	public int Height
	{
		 get { } //Length: 103
	}

	public int HeightPx
	{
		 get { } //Length: 252
	}

	public int Width
	{
		 get { } //Length: 103
	}

	public int WidthPx
	{
		 get { } //Length: 252
	}

	private static BannerAdSize() { }

	public BannerAdSize(AndroidJavaObject javaObject) { }

	public bool get_AutoHeightSize() { }

	public static BannerAdSize get_BANNER_SIZE_160_600() { }

	public static BannerAdSize get_BANNER_SIZE_300_250() { }

	public static BannerAdSize get_BANNER_SIZE_320_100() { }

	public static BannerAdSize get_BANNER_SIZE_320_50() { }

	public static BannerAdSize get_BANNER_SIZE_360_144() { }

	public static BannerAdSize get_BANNER_SIZE_360_57() { }

	public static BannerAdSize get_BANNER_SIZE_468_60() { }

	public static BannerAdSize get_BANNER_SIZE_728_90() { }

	public static BannerAdSize get_BANNER_SIZE_DYNAMIC() { }

	public static BannerAdSize get_BANNER_SIZE_INVALID() { }

	public static BannerAdSize get_BANNER_SIZE_SMART() { }

	public bool get_DynamicSize() { }

	public bool get_FullWidthSize() { }

	public int get_Height() { }

	public int get_HeightPx() { }

	public int get_Width() { }

	public int get_WidthPx() { }

	public static BannerAdSize GetCurrentDirectionBannerSize(int paramInt) { }

	public static BannerAdSize GetLandscapeBannerSize(int paramInt) { }

	public static BannerAdSize GetPortraitBannerSize(int paramInt) { }

}
