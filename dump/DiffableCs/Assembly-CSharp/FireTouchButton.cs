//Type is in global namespace

public class FireTouchButton : TouchButtonDelayed
{
	private static FireTouchButton 丑与丞丄丄丐世丅丄; //Field offset: 0x0
	public GameObject bulletIcon; //Field offset: 0xB0
	public GameObject swordIcon; //Field offset: 0xB8
	public GameObject repairIcon; //Field offset: 0xC0
	public UITexture shootTime; //Field offset: 0xC8
	[SerializeField]
	private GameObject animation; //Field offset: 0xD0
	[SerializeField]
	private GameObject gamepadTip; //Field offset: 0xD8
	private UITexture 万丞丗与世业丑上丁; //Field offset: 0xE0
	private StateHolder 丏丞丘丅东丞业专丞; //Field offset: 0xE8
	private bool 丁世丅不不丅专丆东; //Field offset: 0xF0

	public FireTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

	public virtual bool IsVisualBlock() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMeeleIcon(bool 且丄丂丛丏丄丑三丝) { }

	public virtual void SetPressed(bool 且不丘丞七丞丐七丛) { }

	private void Start() { }

	private bool 一万专丘丙丑专与丘() { }

	private void 丁万丟七丅丟世丅万() { }

	internal bool 丄丝世丆一丌不业丑() { }

	internal bool 丐丐丛丕且丟丕丅丝() { }

	private void 丒丘丌七丗丏专丑专(ControlGUIState 丒丕三丗七且丑丄且) { }

	private void 丝丑上丝业下七丗且(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

}
