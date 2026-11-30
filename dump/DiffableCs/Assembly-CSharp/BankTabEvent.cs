//Type is in global namespace

internal class BankTabEvent : MonoBehaviour
{
	[SerializeField]
	private UISprite _icon; //Field offset: 0x20
	[SerializeField]
	private UILabel _text; //Field offset: 0x28

	public BankTabEvent() { }

	private void OnEnable() { }

}
