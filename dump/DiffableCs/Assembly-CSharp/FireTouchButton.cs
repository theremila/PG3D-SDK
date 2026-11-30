//Type is in global namespace

public class FireTouchButton : TouchButtonDelayed
{
	private static FireTouchButton 丈丌丅丟不丐丟不不; //Field offset: 0x0
	public GameObject bulletIcon; //Field offset: 0xB0
	public GameObject swordIcon; //Field offset: 0xB8
	public GameObject repairIcon; //Field offset: 0xC0
	public UITexture shootTime; //Field offset: 0xC8
	[SerializeField]
	private GameObject animation; //Field offset: 0xD0
	[SerializeField]
	private GameObject gamepadTip; //Field offset: 0xD8
	private UITexture 丅世上丁丌丌且且丝; //Field offset: 0xE0
	private StateHolder 丛万一丅丆下丞七丁; //Field offset: 0xE8
	private bool 丞丆上与丟一七丑丑; //Field offset: 0xF0

	public FireTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public virtual bool IsActive() { }

	public virtual bool IsVisualBlock() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMeeleIcon(bool 下一与丙丝丙丝丏上) { }

	public virtual void SetPressed(bool 上丘东丕且不丝下万) { }

	private void Start() { }

	private void 一丌一丘丙丈且丈丗() { }

	private void 不世三丛丟下丂专丏(ControlGUIState 丗丁丈丒丕三丗东丅) { }

	internal bool 丑专不不东丒丙一丂() { }

	private bool 丒下专丞专丁世丆丆() { }

	internal bool 世且丟丞丆万丞上丛() { }

	private void 丟丕丆丑与专七丌丝(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

}
