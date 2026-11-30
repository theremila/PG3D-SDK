namespace CubicId.Sdk.UI;

public sealed class AccountNotFoundPopup : Popup
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public AccountNotFoundPopup <>4__this; //Field offset: 0x10
		public string code; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <CreateAccount>b__0() { }

	}

	public Toggle newsToggle; //Field offset: 0x28
	public Toggle partnerAdsToggle; //Field offset: 0x30

	public AccountNotFoundPopup() { }

	public void ButtonCreateAccountClick() { }

	public void ButtonPartnerAdsInfoClick() { }

	public void ButtonSubscriptionInfoClick() { }

	internal void CreateAccount(string code) { }

	private void OnEnable() { }

	private void StartOtpSubmission(string code) { }

}
