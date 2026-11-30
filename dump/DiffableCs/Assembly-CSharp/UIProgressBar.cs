//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/NGUI Progress Bar")]
[ExecuteInEditMode]
public class UIProgressBar : UIWidgetContainer
{
	internal enum 丂三三丌下丆丏丘丞 : int
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	internal sealed class 丕丄丄世丑专下上业 : MulticastDelegate
	{

		public 丕丄丄世丑专下上业(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	public static UIProgressBar current; //Field offset: 0x0
	public 丕丄丄世丑专下上业 onDragFinished; //Field offset: 0x20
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
	protected 丂三三丌下丆丏丘丞 mFill; //Field offset: 0x44
	protected Transform 七丘七丘丁丁专丄七; //Field offset: 0x48
	protected bool 丈七丒丗丌丗上丗丗; //Field offset: 0x50
	protected Camera 丁丞丁七丂丈东丅业; //Field offset: 0x58
	protected float 上专丌丝丕东丏下上; //Field offset: 0x60
	public int numberOfSteps; //Field offset: 0x64
	public List<EventDelegate> onChange; //Field offset: 0x68

	public Camera 丆与万丆丌专丂专专
	{
		 get { } //Length: 188
	}

	public UIWidget 丈世丁业丗丏丏丐丛
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public 丂三三丌下丆丏丘丞 下丄丝丕万丐丑丌丞
	{
		 get { } //Length: 4
		 set { } //Length: 29
	}

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 124
	}

	protected bool 丕丁丒丙一且上丑丟
	{
		 get { } //Length: 17
	}

	protected bool 世丒丄上七丝且业丐
	{
		 get { } //Length: 17
	}

	public UIWidget 丘丟丌东三丝丌丂丛
	{
		 get { } //Length: 5
		 set { } //Length: 128
	}

	public float 丝上丏一与丘丅丞丈
	{
		 get { } //Length: 194
		 set { } //Length: 1283
	}

	public float 丞丟丟上七丗不下丐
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

	public 丂三三丌下丆丏丘丞 get_fillDirection() { }

	public UIWidget get_foregroundWidget() { }

	public float get_value() { }

	public override void OnPan(Vector2 丏丟七东上上且丑且) { }

	protected void OnValidate() { }

	public void set_alpha(float 丞丟丟上七丗不下丐) { }

	public void set_backgroundWidget(UIWidget 丞丟丟上七丗不下丐) { }

	public void set_fillDirection(丂三三丌下丆丏丘丞 丞丟丟上七丗不下丐) { }

	public void set_foregroundWidget(UIWidget 丞丟丟上七丗不下丐) { }

	public void set_value(float 丞丟丟上七丗不下丐) { }

	protected void Start() { }

	protected void Update() { }

	protected bool 一专三丙丘东丏丞丕() { }

	protected float 丌丆丕丄三不丌与丂(Vector2 丛业丐上丂丞丒东东) { }

	protected override void 与七丆不上上丄丗万() { }

	protected void 专丄七业丌丞丅丏与(Vector3 丘丒一东与世不丌与) { }

	protected bool 丛丆丅七三丝丑三丞() { }

	protected override void 丝丂一世丛三丘丏万() { }

	protected override float 丞一丕与七丒丑且丛(Vector2 不上万丏丆万丙下一) { }

}
