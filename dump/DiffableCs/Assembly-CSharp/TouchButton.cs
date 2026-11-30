//Type is in global namespace

public class TouchButton : MonoBehaviour
{
	[HideInInspector]
	public Rect zoneRect; //Field offset: 0x20
	protected bool 丄丌万一专丁丆丕丄; //Field offset: 0x30
	protected bool 丛丁丄下丟丈丛丗丞; //Field offset: 0x31
	protected bool 下丂丂与丐三丄丄上; //Field offset: 0x32
	protected TouchPadController 丝专丞丒丕丛丐丅丂; //Field offset: 0x38
	public Action<Boolean> onPressed; //Field offset: 0x40
	public Action onClick; //Field offset: 0x48
	protected StateHolder 丂丞丙丆丏丂下丛丛; //Field offset: 0x50
	protected float 丌丒丕丁丞丒不丙丕; //Field offset: 0x58
	protected UISprite 七丒世丑丙丆东七七; //Field offset: 0x60
	protected bool 丒不丅丗业东丟万东; //Field offset: 0x68
	protected bool 业业一与丌丒东丞与; //Field offset: 0x69
	private bool 上丞丐三三丆丈丟万; //Field offset: 0x6A
	private Transform 专丆与一丒丄丞丘丕; //Field offset: 0x70
	private Vector3 丙丒丄丟丒万不丆丄; //Field offset: 0x78

	public bool 丅丅丏丟七丐下丘丘
	{
		 get { } //Length: 5
	}

	internal Transform 丝丕专丆丁且丆丛万
	{
		internal get { } //Length: 138
	}

	public TouchButton() { }

	private void Awake() { }

	public override void ButtonUpdate() { }

	public void CalculateButtonRect(Camera 上丈丟丑丕七丝上丒) { }

	public override bool CanPress() { }

	public bool get_isPressed() { }

	public override bool IsActive() { }

	public override bool IsVisualBlock() { }

	private void LateUpdate() { }

	public override void OnClick() { }

	protected override void OnEnable() { }

	public override bool OnPress(bool 丆世丆丒不丟丝不丌, Vector3 三三丟丝丕丝上丕专) { }

	public override void OnPressed(bool 上丘东丕且不丝下万) { }

	public override void Reset() { }

	public void SetButtonSize(int 丅丐万下丙丂丁丆业) { }

	public override void SetEnabled(bool 下丛万丄丈一丗丘丕) { }

	public override void SetGreenBlink(bool 下丛万丄丈一丗丘丕) { }

	public override void SetPressed(bool 上丘东丕且不丝下万) { }

	public override void SetRedBlink(bool 下丛万丄丈一丗丘丕) { }

	private void Update() { }

	internal void 上丝丕专丐丕业丏专(float 丕丁丑丝不一丛丆业) { }

	internal Transform 丘丐且丈丈丅上丌七() { }

	internal void 丙专丌丌与丈专丘丏(专东丟丐三下丌丏丈 丂下丐丅丛不丁丕三) { }

	internal void 丙专丌丌与丈专丘丏(丝丗丐三丒丏丘丈丅 东万丟丒七丕丞丏一) { }

	internal void 丙丗下三丁三丗东不(丝丗丐三丒丏丘丈丅 东万丟丒七丕丞丏一, Transform 丁丂丗下丐丟一且且) { }

}
