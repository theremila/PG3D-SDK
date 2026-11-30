namespace CubicId.Sdk.Core;

public struct OpenParams
{
	public string apiUrl; //Field offset: 0x0
	public string locale; //Field offset: 0x8
	public UserData localUser; //Field offset: 0x10
	public string sessionKey; //Field offset: 0x18
	public float soundVolume; //Field offset: 0x20
	public SupportEmailDelegate supportEmailDelegate; //Field offset: 0x28
	public ParentalConsentParams parentalConsentParams; //Field offset: 0x30
	public bool hideMarketingConsents; //Field offset: 0x32

	public bool IsNeedShowParentalConsent
	{
		 get { } //Length: 14
	}

	public bool get_IsNeedShowParentalConsent() { }

}
