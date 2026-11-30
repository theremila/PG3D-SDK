namespace HuaweiMobileServices.Ads;

public class RequestOptions : JavaObjectWrapper
{
	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public RequestOptions Build() { }

		public Builder SetAdContentClassification(string Param1String) { }

		public Builder SetAppCountry(string Param1String) { }

		public Builder SetAppLang(string Param1String) { }

		public Builder SetConsent(string Param1String) { }

		public Builder SetNonPersonalizedAd(int Param1Integer) { }

		public Builder SetRequestLocation(bool requestLocation) { }

		public Builder SetTagForChildProtection(int Param1Integer) { }

		public Builder SetTagForUnderAgeOfPromise(int Param1Integer) { }

	}


	public string AdContentClassification
	{
		 get { } //Length: 87
	}

	public string AppCountry
	{
		 get { } //Length: 87
	}

	public string AppLang
	{
		 get { } //Length: 87
	}

	public string Consent
	{
		 get { } //Length: 87
	}

	public int NonPersonalizedAd
	{
		 get { } //Length: 149
	}

	public int TagForChildProtection
	{
		 get { } //Length: 103
	}

	public int TagForUnderAgeOfPromise
	{
		 get { } //Length: 103
	}

	public RequestOptions(AndroidJavaObject javaObject) { }

	public string get_AdContentClassification() { }

	public string get_AppCountry() { }

	public string get_AppLang() { }

	public string get_Consent() { }

	public int get_NonPersonalizedAd() { }

	public int get_TagForChildProtection() { }

	public int get_TagForUnderAgeOfPromise() { }

	public Builder ToBuilder() { }

}
