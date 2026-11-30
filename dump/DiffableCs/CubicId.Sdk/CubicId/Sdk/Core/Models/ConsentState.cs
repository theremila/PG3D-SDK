namespace CubicId.Sdk.Core.Models;

public struct ConsentState
{
	public Nullable<Boolean> news; //Field offset: 0x0
	public Nullable<Boolean> partnerAds; //Field offset: 0x2

	public bool NothingSpecified
	{
		 get { } //Length: 63
	}

	public static ConsentState Unspecified
	{
		 get { } //Length: 7
	}

	public ConsentState(Nullable<Boolean> news, Nullable<Boolean> partnerAds) { }

	public bool get_NothingSpecified() { }

	public static ConsentState get_Unspecified() { }

	public bool IsEnabled(CubicIdConsentKind kind) { }

	public static ConsentState Of(CubicIdConsentKind kind, bool enabled) { }

	public Nullable<Boolean> Specified(CubicIdConsentKind kind) { }

	public ConsentState With(CubicIdConsentKind kind, bool enabled) { }

}
