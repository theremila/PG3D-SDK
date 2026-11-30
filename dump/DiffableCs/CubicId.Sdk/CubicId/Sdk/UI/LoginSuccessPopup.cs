namespace CubicId.Sdk.UI;

public sealed class LoginSuccessPopup : Popup
{
	public UserView userView; //Field offset: 0x28

	public LoginSuccessPopup() { }

	public virtual void ButtonOkClick() { }

	private void OnEnable() { }

}
