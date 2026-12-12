//Type is in global namespace

public class InputPopupController : MonoBehaviour
{
	internal struct LocalizedField
	{
		public UILabel target; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8

	}

	internal enum 丑三丏丗丄丆一万丄 : int
	{
		Default = 0,
		Filled = 1,
	}

	private static readonly Color 丕专丐丑丂丏世东丑; //Field offset: 0x0
	private static readonly Color 丕专不丑丛丞丕业丌; //Field offset: 0x10
	[Header("Localized Fields")]
	[SerializeField]
	private LocalizedField headerTitle; //Field offset: 0x20
	[SerializeField]
	private LocalizedField sendButton; //Field offset: 0x30
	[SerializeField]
	private LocalizedField inputPlaceholder; //Field offset: 0x40
	[SerializeField]
	private LocalizedField areaPlaceholder; //Field offset: 0x50
	[Header("References")]
	[SerializeField]
	private UISprite sendButtonBg; //Field offset: 0x60
	[SerializeField]
	private UIInput textInput; //Field offset: 0x68
	[SerializeField]
	private UIInput textAreaInput; //Field offset: 0x70
	[SerializeField]
	private GameObject closeIcon; //Field offset: 0x78
	[Header("State")]
	[SerializeField]
	private 丑三丏丗丄丆一万丄 currentState; //Field offset: 0x80

	public 丑三丏丗丄丆一万丄 丏丈世丟丑丑丟丅上
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	private static InputPopupController() { }

	public InputPopupController() { }

	public void ApplyLocalization() { }

	public void CheckFilledState() { }

	public 丑三丏丗丄丆一万丄 get_CurrentState() { }

	public void OnCloseClick() { }

	private void OnEnable() { }

	public void set_CurrentState(丑三丏丗丄丆一万丄 丞丟丙丅下万丒丙七) { }

	public void SetState(丑三丏丗丄丆一万丄 丒丕三丗七且丑丄且) { }

	private void 丁丌丛丌上丄丘且丁(LocalizedField 丞丁丑丁万丆业丏丆) { }

	private static Color 不不万丄丟下东丛丁(string 七丑丏丟丒东丙东不) { }

}
