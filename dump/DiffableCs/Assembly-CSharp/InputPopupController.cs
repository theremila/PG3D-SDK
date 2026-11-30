//Type is in global namespace

public class InputPopupController : MonoBehaviour
{
	internal struct LocalizedField
	{
		public UILabel target; //Field offset: 0x0
		public string localizationKey; //Field offset: 0x8

	}

	internal enum 丈丅丟丏丆世不丒丈 : int
	{
		Default = 0,
		Filled = 1,
	}

	private static readonly Color 丂七不上业丑专业不; //Field offset: 0x0
	private static readonly Color 专丟丑上与丁一丕丘; //Field offset: 0x10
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
	private 丈丅丟丏丆世不丒丈 currentState; //Field offset: 0x80

	public 丈丅丟丏丆世不丒丈 丛丅丏万丁丌世丒世
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	private static InputPopupController() { }

	public InputPopupController() { }

	public void ApplyLocalization() { }

	public void CheckFilledState() { }

	public 丈丅丟丏丆世不丒丈 get_CurrentState() { }

	public void OnCloseClick() { }

	private void OnEnable() { }

	public void set_CurrentState(丈丅丟丏丆世不丒丈 丞丟丟上七丗不下丐) { }

	public void SetState(丈丅丟丏丆世不丒丈 丗丁丈丒丕三丗东丅) { }

	private static Color 不丗丁下丗丌丑世且(string 东丒丐与七一上业世) { }

	private void 且且与丝东丏丆丞丏(LocalizedField 上专丕不丅丈丈东丑) { }

}
