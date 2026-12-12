//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Progress Bar")]
[ExecuteInEditMode]
public class UIProgressBar : UIWidgetContainer
{
	internal sealed class 且丒不不丞丈世丞丄 : MulticastDelegate
	{

		public 且丒不不丞丈世丞丄(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal enum 业丈下丂丂丈丟丈丛 : int
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	public static UIProgressBar current; //Field offset: 0x0
	public 且丒不不丞丈世丞丄 onDragFinished; //Field offset: 0x20
	public Transform thumb; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	protected UIWidget mBG; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	protected UIWidget mFG; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	protected float mValue; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	protected 业丈下丂丂丈丟丈丛 mFill; //Field offset: 0x44
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0x48
	protected bool 下丛世且丈丌丘丑丕; //Field offset: 0x50
	protected Camera 丄丄丌东丝丏丙丄丛; //Field offset: 0x58
	protected float 东东东三下丙丁丄丌; //Field offset: 0x60
	public int numberOfSteps; //Field offset: 0x64
	public List<EventDelegate> onChange; //Field offset: 0x68

	protected bool 丁丄丆且上丛丗世丘
	{
		 get { } //Length: 17
	}

	public UIWidget 丁丆不丕不丟丐丞丅
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public UIWidget 七丗丗丒丙一丞丅东
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 124
	}

	protected bool 不丑万丟丒下三丟丗
	{
		 get { } //Length: 17
	}

	public Camera 专丏世丁丛东丄丒丕
	{
		 get { } //Length: 188
	}

	public float 丗丑丝丛不丄业丁万
	{
		 get { } //Length: 194
		 set { } //Length: 1283
	}

	public 业丈下丂丂丈丟丈丛 世与丛丛丙丞上万丌
	{
		 get { } //Length: 4
		 set { } //Length: 29
	}

	public float 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 70
		 set { } //Length: 472
	}

	public UIProgressBar() { }

	public override void ForceUpdate() { }

	public float get_alpha() { }

	public UIWidget get_backgroundWidget() { }

	public Camera get_cachedCamera() { }

	public Transform get_cachedTransform() { }

	public 业丈下丂丂丈丟丈丛 get_fillDirection() { }

	public UIWidget get_foregroundWidget() { }

	public float get_value() { }

	public override void OnPan(Vector2 一丏上丌丈丈丘万丁) { }

	protected void OnValidate() { }

	public void set_alpha(float 丞丟丙丅下万丒丙七) { }

	public void set_backgroundWidget(UIWidget 丞丟丙丅下万丒丙七) { }

	public void set_fillDirection(业丈下丂丂丈丟丈丛 丞丟丙丅下万丒丙七) { }

	public void set_foregroundWidget(UIWidget 丞丟丙丅下万丒丙七) { }

	public void set_value(float 丞丟丙丅下万丒丙七) { }

	protected void Start() { }

	protected void Update() { }

	protected void 七七丁丙丘与不丝丛(Vector3 东丁不丄丆业丟丌丂) { }

	protected bool 丅万业丛丘丗东万与() { }

	protected bool 丅与丟丂万七丘与丏() { }

	protected float 丆下丙丂丁且且东丘(Vector2 丏且三丙丘丘一丈丞) { }

	protected override void 丌丑丒丑丗丗万丘丏() { }

	protected override void 丙东丗丂上上且丅丆() { }

	protected override float 丙丞丟丑三丅且丅丙(Vector2 丑丏东丏丐丂与丁丆) { }

}
