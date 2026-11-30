namespace Rilisoft;

internal sealed class GameEventSetsViewMain : GameEventSetsViewBase, 丕丘一丅丄且丕下丟
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丕丗东丑丒专丒丆丛, Int32> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 东万丁东丅七丛丁丘(丕丗东丑丒专丒丆丛 c) { }

	}

	[CompilerGenerated]
	private sealed class 丏丐丅业上丛上丅丝
	{
		public string toShopButtonText; //Field offset: 0x10

		public 丏丐丅业上丛上丅丝() { }

		internal void 业与丁东不丞不上丁(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丗世丟不上丝丑丝丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewMain <>4__this; //Field offset: 0x20
		private float <animTime>5__2; //Field offset: 0x28
		private float <elapsedTime>5__3; //Field offset: 0x2C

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
		public 丗世丟不上丝丑丝丗(int <>1__state) { }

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
	private sealed class 丘丈不不丝丞且三丌
	{
		public string eventName; //Field offset: 0x10

		public 丘丈不不丝丞且三丌() { }

		internal void 不上丞万七与丐业丝(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丞三丂丆上且丈与丘
	{
		public int minId; //Field offset: 0x10

		public 丞三丂丆上且丈与丘() { }

		internal bool 世丐丘一七一丌丛丟(丕丗东丑丒专丒丆丛 c) { }

	}

	[SerializeField]
	private List<EventWinterButton> _chestButtons; //Field offset: 0x68
	[SerializeField]
	private UITable _chestButtonsTable; //Field offset: 0x70
	[SerializeField]
	private PropertiesArmoryItemContainer _propertiesArmoryItemContainer; //Field offset: 0x78
	[SerializeField]
	private GameObject _avatarDescription; //Field offset: 0x80
	[SerializeField]
	private List<UILabel> _itemNamesLabels; //Field offset: 0x88
	[SerializeField]
	private UILabel _itemDescription; //Field offset: 0x90
	[SerializeField]
	private List<UILabel> _itemRarityLabels; //Field offset: 0x98
	[SerializeField]
	private UILabel[] _eventNameLabels; //Field offset: 0xA0
	[SerializeField]
	private UIButton _getPrizesButton; //Field offset: 0xA8
	[SerializeField]
	private UIButton _toShopButton; //Field offset: 0xB0
	[SerializeField]
	private UILabel[] _toShopLabels; //Field offset: 0xB8
	[SerializeField]
	private CharactersCorousel _charactersCorousel; //Field offset: 0xC0
	[SerializeField]
	private FogSettings _fogSettings; //Field offset: 0xC8
	[SerializeField]
	private GameEventSetsCollectedView _collectedView; //Field offset: 0xD0
	[SerializeField]
	private UIViewport _3dCameraViewport; //Field offset: 0xD8
	[SerializeField]
	private UILabel[] _setBonusLabels; //Field offset: 0xE0
	[SerializeField]
	private GameObject _combatLevelContainer; //Field offset: 0xE8
	[SerializeField]
	private UILabel _combatLevelLabel; //Field offset: 0xF0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xF8
	private FogSettings 丑一业丌丝丌丝丞丛; //Field offset: 0x100
	private WindowAnimator 专七丟世不丄丂丌万; //Field offset: 0x108
	private Color 丈丅丕丗丙丆丂丏丏; //Field offset: 0x110
	private Light 丄下丘丑丑丛上丘三; //Field offset: 0x120
	private float 七业万丄丁丕七丅丟; //Field offset: 0x128
	private Coroutine 七丝东三丐丝丝丘东; //Field offset: 0x130
	private Color 万不丞丅丄丛丒丈丂; //Field offset: 0x138

	private FogSettings 一七丘丌世丕丞七东
	{
		private get { } //Length: 190
	}

	internal virtual string 丁七丙丆丙三丟丘丞
	{
		internal get { } //Length: 44
	}

	public virtual 丕丗东丑丒专丒丆丛 丁业三丅丕丆丁丑世
	{
		 get { } //Length: 5
		 set { } //Length: 53
	}

	internal PropertiesArmoryItemContainer 丑七与丆丛下丑与丏
	{
		internal get { } //Length: 5
	}

	private Color 丒业丝丟丝丙万上丑
	{
		private get { } //Length: 199
	}

	public List<EventWinterButton> 专丝不三丆丗丄世丈
	{
		 get { } //Length: 5
	}

	public GameEventSetsViewMain() { }

	public override void AnimationStarting(WindowAnimator 业丂丄且丞丁七丒下) { }

	public override void AnimationStopped() { }

	public List<EventWinterButton> get_ChestButtons() { }

	public virtual 丕丗东丑丒专丒丆丛 get_Parameter() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void SelectChest(丕丗东丑丒专丒丆丛 丏丆一丌专丁丙东丞, bool 丑丕万不丝丟不丑丄, bool 丗丈丑三业三丂丐丝) { }

	public virtual void set_Parameter(丕丗东丑丒专丒丆丛 丞丟丟上七丗不下丐) { }

	public virtual void Setup(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, 丕丗东丑丒专丒丆丛 业丕丆且丞与万上丈) { }

	public virtual void ShowWindow() { }

	protected virtual void Update() { }

	protected virtual void 丁业专丗丐且丌丆丙() { }

	internal virtual string 丂丒下丘丛丐丝丄丅() { }

	[IteratorStateMachine(typeof(丗世丟不上丝丑丝丗))]
	private IEnumerator 丄丝一三专丆万且与() { }

	private string 丆丈三丂丟丟丈丆专() { }

	private void 丈东丗下丏丆丙丟与(RadioButton 不丌丕三丛丘万丙丐, bool 丄且丝丘丑丏丝丈丅) { }

	private void 上万且万一丐专丝丞(int 与下七丁丅丞万丈丗) { }

	protected virtual void 丌丈七丁七不丟上上() { }

	private void 不丂万丆丐三丆丏不() { }

	private void 与丆不丄丂不丆专与() { }

	private FogSettings 丐不丏丘丞丟七万丟() { }

	internal PropertiesArmoryItemContainer 丘丘丟丘丘万丈上丌() { }

	internal void 业丈丗下东上丝丟与() { }

	protected virtual string 丛丕专丝丙且丑万不() { }

	private Color 丞丐丝丄丞丁东丛三() { }

}
