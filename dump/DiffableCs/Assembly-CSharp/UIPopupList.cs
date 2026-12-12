//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Popup List")]
[ExecuteInEditMode]
public class UIPopupList : UIWidgetContainer
{
	internal sealed class 丂丈丁丌丕丑丁业丕 : MulticastDelegate
	{

		public 丂丈丁丌丕丑丁业丕(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(string 丟不丏丐三丈丏不业, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(string 丟不丏丐三丈丏不业) { }

	}

	internal enum 七丆丐东丂丌丅丈丅 : int
	{
		Auto = 0,
		Above = 1,
		Below = 2,
	}

	[CompilerGenerated]
	private sealed class 丆丟丕丞专万丞丕世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIPopupList <>4__this; //Field offset: 0x20
		private TweenPosition <tp>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丆丟丕丞专万丞丕世(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 三不丞不丁丗丗丒不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIPopupList <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 三不丞不丁丗丗丒不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum 丌丑丏丂丏丐下丌下 : int
	{
		ClickOrTap = 0,
		RightClick = 1,
		DoubleClick = 2,
		Manual = 3,
	}

	public static UIPopupList current; //Field offset: 0x0
	private const float 上丄丑丏丅丕丕不丈; //Field offset: 0x0
	private static GameObject 万丄丈丕下丅东丆丌; //Field offset: 0x8
	private static float 三丆丝万丌万丁丌七; //Field offset: 0x10
	public UIAtlas atlas; //Field offset: 0x20
	public UIFont bitmapFont; //Field offset: 0x28
	public Font trueTypeFont; //Field offset: 0x30
	public int fontSize; //Field offset: 0x38
	public FontStyle fontStyle; //Field offset: 0x3C
	public string backgroundSprite; //Field offset: 0x40
	public string highlightSprite; //Field offset: 0x48
	public 七丆丐东丂丌丅丈丅 position; //Field offset: 0x50
	public 丒七丝世丁丑丑丅专 alignment; //Field offset: 0x54
	public List<String> items; //Field offset: 0x58
	public List<Object> itemData; //Field offset: 0x60
	public Vector2 padding; //Field offset: 0x68
	public Color textColor; //Field offset: 0x70
	public Color backgroundColor; //Field offset: 0x80
	public Color highlightColor; //Field offset: 0x90
	public bool isAnimated; //Field offset: 0xA0
	public bool isLocalized; //Field offset: 0xA1
	public bool separatePanel; //Field offset: 0xA2
	public 丌丑丏丂丏丐下丌下 openOn; //Field offset: 0xA4
	public List<EventDelegate> onChange; //Field offset: 0xA8
	[HideInInspector]
	[SerializeField]
	protected string mSelectedItem; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	protected UIPanel mPanel; //Field offset: 0xB8
	[HideInInspector]
	[SerializeField]
	protected UISprite mBackground; //Field offset: 0xC0
	[HideInInspector]
	[SerializeField]
	protected UISprite mHighlight; //Field offset: 0xC8
	[HideInInspector]
	[SerializeField]
	protected UILabel mHighlightedLabel; //Field offset: 0xD0
	[HideInInspector]
	[SerializeField]
	protected List<UILabel> mLabelList; //Field offset: 0xD8
	[HideInInspector]
	[SerializeField]
	protected float mBgBorder; //Field offset: 0xE0
	protected GameObject 丛丅丑世且丂丏丛世; //Field offset: 0xE8
	protected int 丞丗丙丆丕丏丂丞丟; //Field offset: 0xF0
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0xF8
	[HideInInspector]
	[SerializeField]
	private string functionName; //Field offset: 0x100
	[HideInInspector]
	[SerializeField]
	private float textScale; //Field offset: 0x108
	[HideInInspector]
	[SerializeField]
	private UIFont font; //Field offset: 0x110
	[HideInInspector]
	[SerializeField]
	private UILabel textLabel; //Field offset: 0x118
	private 丂丈丁丌丕丑丁业丕 业丁丙下丈丙丟下丏; //Field offset: 0x120
	protected bool 一丆丂丄一丄丁业东; //Field offset: 0x128
	protected bool 丘丂丑下丟一与业且; //Field offset: 0x129
	protected bool 丛丒丈三丒丕丞上万; //Field offset: 0x12A
	public GameObject source; //Field offset: 0x130

	private float 丂丁丈丟丝丐丒七下
	{
		private get { } //Length: 208
	}

	public object 万丛丕七丝业丝丁专
	{
		 get { } //Length: 173
		 set { } //Length: 361
	}

	public override object 上丗丝万七丅丏万且
	{
		 get { } //Length: 140
	}

	private int 丐东丘业专丐丙丘上
	{
		private get { } //Length: 170
	}

	private bool 丕与丈一丘且丁丗丛
	{
		private get { } //Length: 144
	}

	public static bool 丛丄丁与丙丅丄上丝
	{
		 get { } //Length: 219
	}

	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public 丂丈丁丌丕丑丁业丕 东丄丐丈丑丈丄丙丑
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	[Obsolete("Use 'value' instead")]
	public string 东万上丆业丁万丘丏
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public bool 丝丙专三丛业丐东世
	{
		 get { } //Length: 243
	}

	public override string 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 8
		 set { } //Length: 59
	}

	public UIPopupList() { }

	public override void AddItem(string 丘业丑丕丕丅丙与不, object 上丗丝万七丅丏万且) { }

	public override void AddItem(string 丘业丑丕丕丅丙与不) { }

	public override void Clear() { }

	public static void Close() { }

	[IteratorStateMachine(typeof(三不丞不丁丗丗丒不))]
	private IEnumerator CloseIfUnselected() { }

	public override void CloseSelf() { }

	public object get_ambigiousFont() { }

	public override object get_data() { }

	public bool get_isColliderEnabled() { }

	public static bool get_isOpen() { }

	public 丂丈丁丌丕丑丁业丕 get_onSelectionChange() { }

	public string get_selection() { }

	public override string get_value() { }

	protected override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnDoubleClick() { }

	protected override void OnEnable() { }

	protected override void OnKey(KeyCode 丁丑上丌下专丈一丆) { }

	protected override void OnSelect(bool 丅丌丌丈万业丆且七) { }

	protected override void OnValidate() { }

	public override void RemoveItem(string 丘业丑丕丕丅丙与不) { }

	public override void RemoveItemByData(object 上丗丝万七丅丏万且) { }

	public void set_ambigiousFont(object 丞丟丙丅下万丒丙七) { }

	public void set_onSelectionChange(丂丈丁丌丕丑丁业丕 丞丟丙丅下万丒丙七) { }

	public void set_selection(string 丞丟丙丅下万丒丙七) { }

	public override void set_value(string 丞丟丙丅下万丒丙七) { }

	public override void Show() { }

	protected override void Start() { }

	[IteratorStateMachine(typeof(丆丟丕丞专万丞丕世))]
	protected override IEnumerator UpdateTweenPosition() { }

	protected override void 一丁丕丙丝丐下丌丅(UILabel 丟丑世丑丈丅下丐世, bool 丐丆丗下丙世东业丅) { }

	protected void 一不丌万业丆业丅丆() { }

	protected override Vector3 丁丞丛丘与丏一丈丘() { }

	protected override void 丄丁丛与丙丈万丁丌(KeyCode 丁丑上丌下专丈一丆) { }

	private bool 丅丁丈丌丞丂世丛丘() { }

	protected override void 丅丗丟七丟丈万世下(UIWidget 一丟业丝七丕与三东, bool 专东东且丅下与丞丌, float 丂丒不下丂丞丗丂一) { }

	protected override void 丆上丄丛丙专万丂丆() { }

	private float 万世丑丆下丙丟世一() { }

	private int 丈下丌丂丞丄丞丄丗() { }

	private void 三丝丕七万丒丅丞且(UIWidget 一丟业丝七丕与三东, bool 专东东且丅下与丞丌, float 丂丒不下丂丞丗丂一) { }

	protected override void 三丟七丁不丑丌世丕(GameObject 丂丄丝丂业一丝丆丟, bool 业世丐东丐丗丞万丌) { }

	protected override void 世丄三上不丟万东业(GameObject 丂丄丝丂业一丝丆丟, bool 丁丟丗丏丑丙七丑不) { }

	private void 世丞丈丁丛七丘上丅(UILabel 丟丑世丑丈丅下丐世, bool 丐丆丗下丙世东业丅) { }

	protected override void 丞专丌丐丗丝东世业(UIWidget 一丟业丝七丕与三东, bool 专东东且丅下与丞丌, float 丂丒不下丂丞丗丂一) { }

	protected override void 丞专丘丙丘丈丝丐丛(UIWidget 一丟业丝七丕与三东) { }

}
