//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class UIToggle : UIWidgetContainer
{
	internal sealed class 丕丏丅丈三丗丞丝专 : MulticastDelegate
	{

		public 丕丏丅丈三丗丞丝专(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(bool 丙丙东万丌丂丗丆丂, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override bool EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override bool Invoke(bool 丙丙东万丌丂丗丆丂) { }

	}

	public static 丞丛与丝丒丆上丘不<UIToggle> list; //Field offset: 0x0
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
	public 丕丏丅丈三丗丞丝专 validator; //Field offset: 0x58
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
	private bool 丙丒丏上专丘与丏与; //Field offset: 0x81
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x82

	public bool 万一七专丄丒业丝丁
	{
		 get { } //Length: 243
	}

	[Obsolete("Use 'value' instead")]
	public bool 且且丏丈丟专不丝下
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	public bool 丞丟丟上七丗不下丐
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	private static UIToggle() { }

	public UIToggle() { }

	public bool get_isChecked() { }

	public bool get_isColliderEnabled() { }

	public bool get_value() { }

	public static UIToggle GetActiveToggle(int 丒丝七丂丄与下丕丛) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Set(bool 丗丁丈丒丕三丗东丅) { }

	public void set_isChecked(bool 丞丟丟上七丗不下丐) { }

	public void set_value(bool 丞丟丟上七丗不下丐) { }

	private void Start() { }

}
