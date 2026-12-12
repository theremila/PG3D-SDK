//Type is in global namespace

public class ButtonBannerBase : MonoBehaviour
{
	[HideInInspector]
	public int indexBut; //Field offset: 0x20
	public int priorityShow; //Field offset: 0x24

	public ButtonBannerBase() { }

	public override bool BannerIsActive() { }

	public override void OnChangeLocalize() { }

	private void OnClick() { }

	public override void OnClickButton() { }

	public override void OnHide() { }

	private void OnPress(bool 一万丌东业丒七不丟) { }

	public override void OnShow() { }

	public override void OnUpdateParameter() { }

}
