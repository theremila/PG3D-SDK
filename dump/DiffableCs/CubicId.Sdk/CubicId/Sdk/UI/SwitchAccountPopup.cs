namespace CubicId.Sdk.UI;

public sealed class SwitchAccountPopup : Popup
{
	public UserView localUserView; //Field offset: 0x28
	public UserView cloudUserView; //Field offset: 0x30
	public TMP_Text cloudUserEmail; //Field offset: 0x38

	public SwitchAccountPopup() { }

	public void ButtonStayAccountClick() { }

	public void ButtonSwitchAccountClick() { }

	private void OnEnable() { }

}
