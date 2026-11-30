//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Popup List")]
[ExecuteInEditMode]
public class UIPopupList : UIWidgetContainer
{
	internal sealed class 丏世专丕丙丕丈上丁 : MulticastDelegate
	{

		public 丏世专丕丙丕丈上丁(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(string 世丑业丄东丁世丙丕, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(string 世丑业丄东丁世丙丕) { }

	}

	[CompilerGenerated]
	private sealed class 丏丞丝丞丂三万丂与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丞丝丞丂三万丂与(int <>1__state) { }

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

	internal enum 丗丒丌丆万七且丑丆 : int
	{
		ClickOrTap = 0,
		RightClick = 1,
		DoubleClick = 2,
		Manual = 3,
	}

	[CompilerGenerated]
	private sealed class 业丐丏丄丕专丑丅丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丐丏丄丕专丑丅丝(int <>1__state) { }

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

	internal enum 业丕丏丕丟丈丛丆丛 : int
	{
		Auto = 0,
		Above = 1,
		Below = 2,
	}

	public static UIPopupList current; //Field offset: 0x0
	private const float 七丁万丑七丟且丗且; //Field offset: 0x0
	private static GameObject 下丑丁丏丛丘丞丈丟; //Field offset: 0x8
	private static float 丙丙丈丕与丟万专丌; //Field offset: 0x10
	public UIAtlas atlas; //Field offset: 0x20
	public UIFont bitmapFont; //Field offset: 0x28
	public Font trueTypeFont; //Field offset: 0x30
	public int fontSize; //Field offset: 0x38
	public FontStyle fontStyle; //Field offset: 0x3C
	public string backgroundSprite; //Field offset: 0x40
	public string highlightSprite; //Field offset: 0x48
	public 业丕丏丕丟丈丛丆丛 position; //Field offset: 0x50
	public 丅丆丝专丕丅丁丅七 alignment; //Field offset: 0x54
	public List<String> items; //Field offset: 0x58
	public List<Object> itemData; //Field offset: 0x60
	public Vector2 padding; //Field offset: 0x68
	public Color textColor; //Field offset: 0x70
	public Color backgroundColor; //Field offset: 0x80
	public Color highlightColor; //Field offset: 0x90
	public bool isAnimated; //Field offset: 0xA0
	public bool isLocalized; //Field offset: 0xA1
	public bool separatePanel; //Field offset: 0xA2
	public 丗丒丌丆万七且丑丆 openOn; //Field offset: 0xA4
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
	protected GameObject 丟业丗丗与丆上东丆; //Field offset: 0xE8
	protected int 下丗丘业丈丏丝三万; //Field offset: 0xF0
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
	private 丏世专丕丙丕丈上丁 丏丆丞丆下丕专丞丘; //Field offset: 0x120
	protected bool 丟丈丘丅万丘业不不; //Field offset: 0x128
	protected bool 丈七丑丑专万丅丝丞; //Field offset: 0x129
	protected bool 丘丗丟丄上且丌丂丗; //Field offset: 0x12A
	public GameObject source; //Field offset: 0x130

	public bool 万一七专丄丒业丝丁
	{
		 get { } //Length: 243
	}

	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public 丏世专丕丙丕丈上丁 三丒丝丂不丆丑世业
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public object 下丁丗丑丂业丙丗丌
	{
		 get { } //Length: 173
		 set { } //Length: 361
	}

	private int 丑下丆丌上丝丛丄丝
	{
		private get { } //Length: 170
	}

	[Obsolete("Use 'value' instead")]
	public string 专三丟丈与丑丗丘丄
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public override object 丗不专下丒丗丞丝丄
	{
		 get { } //Length: 140
	}

	private float 丛丑丗下专下丕东丏
	{
		private get { } //Length: 208
	}

	public static bool 丝丒丑丒与三且丗丟
	{
		 get { } //Length: 219
	}

	private bool 丝丗业丘丄丛丈万且
	{
		private get { } //Length: 144
	}

	public override string 丞丟丟上七丗不下丐
	{
		 get { } //Length: 8
		 set { } //Length: 59
	}

	public UIPopupList() { }

	public override void AddItem(string 三上上丒东丘丝一丅, object 丗不专下丒丗丞丝丄) { }

	public override void AddItem(string 三上上丒东丘丝一丅) { }

	public override void Clear() { }

	public static void Close() { }

	[IteratorStateMachine(typeof(业丐丏丄丕专丑丅丝))]
	private IEnumerator CloseIfUnselected() { }

	public override void CloseSelf() { }

	public object get_ambigiousFont() { }

	public override object get_data() { }

	public bool get_isColliderEnabled() { }

	public static bool get_isOpen() { }

	public 丏世专丕丙丕丈上丁 get_onSelectionChange() { }

	public string get_selection() { }

	public override string get_value() { }

	protected override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnDoubleClick() { }

	protected override void OnEnable() { }

	protected override void OnKey(KeyCode 丞丝丒万丄上丒丅丑) { }

	protected override void OnSelect(bool 丄且丝丘丑丏丝丈丅) { }

	protected override void OnValidate() { }

	public override void RemoveItem(string 三上上丒东丘丝一丅) { }

	public override void RemoveItemByData(object 丗不专下丒丗丞丝丄) { }

	public void set_ambigiousFont(object 丞丟丟上七丗不下丐) { }

	public void set_onSelectionChange(丏世专丕丙丕丈上丁 丞丟丟上七丗不下丐) { }

	public void set_selection(string 丞丟丟上七丗不下丐) { }

	public override void set_value(string 丞丟丟上七丗不下丐) { }

	public override void Show() { }

	protected override void Start() { }

	[IteratorStateMachine(typeof(丏丞丝丞丂三万丂与))]
	protected override IEnumerator UpdateTweenPosition() { }

	private bool 一万丏下世七万丗业() { }

	protected override void 一丏丕上丗三丟丝世(UIWidget 东丟丏业丅且丞一一, bool 丄业业丂七业丞丟丑, float 下丛丞丞丆丐丌丈丞) { }

	protected override Vector3 丂一丐丐不丕一丅丆() { }

	private int 丅下专丞丟东东丝丑() { }

	private float 万万丗不丁业且世丒() { }

	protected override void 丈与下丁丙丅下丄丘(UIWidget 东丟丏业丅且丞一一, bool 丄业业丂七业丞丟丑, float 下丛丞丞丆丐丌丈丞) { }

	protected override void 三丈三丏丈上三丞丙(KeyCode 丞丝丒万丄上丒丅丑) { }

	protected override void 三丐丈丘丐七丁且丟(UIWidget 东丟丏业丅且丞一一) { }

	protected override void 下与丛丝万丄与万丌(GameObject 上且不丌万丒丛一丆, bool 三丛与业业三丛丒三) { }

	protected override void 下东丆丄丝丁万丆专(UILabel 东丘且七业丆丏丌丗, bool 丒丝上丌丌东丞万万) { }

	private void 不专东丒丕丈一与丅(UILabel 东丘且七业丆丏丌丗, bool 丒丝上丌丌东丞万万) { }

	private void 专上东丝丟丐业三专(UIWidget 东丟丏业丅且丞一一, bool 丄业业丂七业丞丟丑, float 下丛丞丞丆丐丌丈丞) { }

	protected void 丗万下丁丌且业丞专() { }

	protected override void 丛世不不丝专七丅一() { }

	protected override void 东丄上业丑东丞丝丈(GameObject 上且不丌万丒丛一丆, bool 丅丅丏丟七丐下丘丘) { }

}
