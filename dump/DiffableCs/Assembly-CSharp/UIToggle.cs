//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class UIToggle : UIWidgetContainer
{
	internal sealed class 下丆丙一东丑丒丘一 : MulticastDelegate
	{

		public 下丆丙一东丑丒丘一(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(bool 丛丅丗丙世丈丄万丛, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override bool EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override bool Invoke(bool 丛丅丗丙世丈丄万丛) { }

	}

	public static 专丒三丂丘丞三三丂<UIToggle> list; //Field offset: 0x0
	public static UIToggle current; //Field offset: 0x8
	public int group; //Field offset: 0x20
	public UIWidget activeSprite; //Field offset: 0x28
	public Animation activeAnimation; //Field offset: 0x30
	public Animator animator; //Field offset: 0x38
	public UITweener tween; //Field offset: 0x40
	public bool startsActive; //Field offset: 0x48
	public bool instantTween; //Field offset: 0x49
	public bool optionCanBeNone; //Field offset: 0x4A
	public List<EventDelegate> onChange; //Field offset: 0x50
	public 下丆丙一东丑丒丘一 validator; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private UISprite checkSprite; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private Animation checkAnimation; //Field offset: 0x68
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x70
	[HideInInspector]
	[SerializeField]
	private string functionName; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	private bool startsChecked; //Field offset: 0x80
	private bool 丐丝下丑丐丄丆丅丕; //Field offset: 0x81
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x82

	public bool 丝丙专三丛业丐东世
	{
		 get { } //Length: 243
	}

	[Obsolete("Use 'value' instead")]
	public bool 丞丄丌世丛世世丒一
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	public bool 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	private static UIToggle() { }

	public UIToggle() { }

	public bool get_isChecked() { }

	public bool get_isColliderEnabled() { }

	public bool get_value() { }

	public static UIToggle GetActiveToggle(int 丄七丟丐丏丄丄且业) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Set(bool 丒丕三丗七且丑丄且) { }

	public void set_isChecked(bool 丞丟丙丅下万丒丙七) { }

	public void set_value(bool 丞丟丙丅下万丒丙七) { }

	private void Start() { }

}
