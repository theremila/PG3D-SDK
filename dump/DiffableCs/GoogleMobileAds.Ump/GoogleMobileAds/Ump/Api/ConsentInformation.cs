namespace GoogleMobileAds.Ump.Api;

public class ConsentInformation
{
	[CompilerGenerated]
	private sealed class <Update>c__AnonStorey0
	{
		private sealed class <Update>c__AnonStorey1
		{
			internal FormError error; //Field offset: 0x10
			internal <Update>c__AnonStorey0 <>f__ref$0; //Field offset: 0x18

			public <Update>c__AnonStorey1() { }

			internal void <>m__0() { }

		}

		internal Action<FormError> consentInfoUpdateCallback; //Field offset: 0x10

		public <Update>c__AnonStorey0() { }

		internal void <>m__0() { }

		internal void <>m__1(FormError error) { }

		internal void <>m__2() { }

	}

	private static IUmpClientFactory _clientFactory; //Field offset: 0x0

	internal static IUmpClientFactory ClientFactory
	{
		internal get { } //Length: 424
	}

	public static ConsentStatus ConsentStatus
	{
		 get { } //Length: 110
	}

	public static PrivacyOptionsRequirementStatus PrivacyOptionsRequirementStatus
	{
		 get { } //Length: 110
	}

	internal static IUmpClientFactory get_ClientFactory() { }

	public static ConsentStatus get_ConsentStatus() { }

	public static PrivacyOptionsRequirementStatus get_PrivacyOptionsRequirementStatus() { }

	public static bool IsConsentFormAvailable() { }

	public static void Update(ConsentRequestParameters request, Action<FormError> consentInfoUpdateCallback) { }

}
