namespace HuaweiMobileServices.Ads;

public class AdParam : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{
		internal static class ErrorCode
		{
			public static int INNER; //Field offset: 0x0
			public static int INVALID_REQUEST; //Field offset: 0x4
			public static int NETWORK_ERROR; //Field offset: 0x8
			public static int NO_AD; //Field offset: 0xC
			public static int AD_LOADING; //Field offset: 0x10
			public static int LOW_API; //Field offset: 0x14
			public static int BANNER_AD_EXPIRE; //Field offset: 0x18
			public static int BANNER_AD_CANCEL; //Field offset: 0x1C
			public static int HMS_NOT_SUPPORT_SET_APP; //Field offset: 0x20

			private static ErrorCode() { }

		}


		public Builder(AndroidJavaObject javaObject) { }

		public Builder() { }

		public Builder AddKeyword(string param1String) { }

		public AdParam Build() { }

		public Builder SetAdContentClassification(string param1String) { }

		public Builder SetAppCountry(string param1String) { }

		public Builder SetAppLang(string param1String) { }

		public Builder SetBelongCountryCode(string param1String) { }

		public Builder SetConsent(string param1String) { }

		public Builder SetContentBundle(string contentBundle) { }

		public Builder SetGender(int param1Int) { }

		public Builder SetLocation(Location location) { }

		public Builder SetNonPersonalizedAd(int param1Integer) { }

		public Builder SetRequestLocation(bool requestLocation) { }

		public Builder SetRequestOrigin(string param1String) { }

		public Builder SetTagForChildProtection(int param1Integer) { }

		public Builder SetTagForUnderAgeOfPromise(int param1Integer) { }

		public Builder SetTargetingContentUrl(string param1String) { }

	}


	public int Gender
	{
		 get { } //Length: 103
	}

	public ISet<String> Keywords
	{
		 get { } //Length: 149
	}

	public string TargetingContentUrl
	{
		 get { } //Length: 87
	}

	public AdParam(AndroidJavaObject javaObject) { }

	public int get_Gender() { }

	public ISet<String> get_Keywords() { }

	public string get_TargetingContentUrl() { }

}
