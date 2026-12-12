namespace Rilisoft;

internal sealed class GameEventSetsViewMain : GameEventSetsViewBase, 丛七上专丄七丁与丈
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<业东业且丅丆三世丛, Int32> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丙丝丗丌世与丛下丟(业东业且丅丆三世丛 c) { }

	}

	[CompilerGenerated]
	private sealed class 一上一丏丒丗丏丈丘
	{
		public string toShopButtonText; //Field offset: 0x10

		public 一上一丏丒丗丏丈丘() { }

		internal void 丗丗丘丒三丈丒丕不(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丁丝与丅丙一丈丗丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丝与丅丙一丈丗丌(int <>1__state) { }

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
	private sealed class 丄丑丆业东丗七万丑
	{
		public string eventName; //Field offset: 0x10

		public 丄丑丆业东丗七万丑() { }

		internal void 丂且世丟丗丐与丄丑(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丗丂丟丒丐世丁且一
	{
		public int minId; //Field offset: 0x10

		public 丗丂丟丒丐世丁且一() { }

		internal bool 丁专七上丛不上丌万(业东业且丅丆三世丛 c) { }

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
	private FogSettings 丝丆万丟下丏下丄专; //Field offset: 0x100
	private WindowAnimator 丄专丂不丂七万丝丒; //Field offset: 0x108
	private Color 丑丅丙丕丝丗丛世一; //Field offset: 0x110
	private Light 丈三下丌丗丈与丄世; //Field offset: 0x120
	private float 业丂丝下东丗丝丟且; //Field offset: 0x128
	private Coroutine 七丈且丝丛丐丟丙下; //Field offset: 0x130
	private Color 不丂万东下世丈业丄; //Field offset: 0x138

	internal virtual string 丒丆丟下丆丟丅丏不
	{
		internal get { } //Length: 44
	}

	public List<EventWinterButton> 专专上下丅专丒上丁
	{
		 get { } //Length: 5
	}

	public virtual 业东业且丅丆三世丛 丗丁丞丛丑丗丛丙丂
	{
		 get { } //Length: 5
		 set { } //Length: 53
	}

	private FogSettings 丕丒七丁丞丘丕业丄
	{
		private get { } //Length: 190
	}

	private Color 世下丟丂丙丂丝丈上
	{
		private get { } //Length: 199
	}

	internal PropertiesArmoryItemContainer 丟丑专丞丟专丑丛与
	{
		internal get { } //Length: 5
	}

	public GameEventSetsViewMain() { }

	public override void AnimationStarting(WindowAnimator 丂且丈丙且丑丏丗上) { }

	public override void AnimationStopped() { }

	public List<EventWinterButton> get_ChestButtons() { }

	public virtual 业东业且丅丆三世丛 get_Parameter() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void SelectChest(业东业且丅丆三世丛 丑且丁世丙下七丏丝, bool 下丛丌丕丂丛一丑且, bool 丗丗丆与业丑丙东七) { }

	public virtual void set_Parameter(业东业且丅丆三世丛 丞丟丙丅下万丒丙七) { }

	public virtual void Setup(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, 业东业且丅丆三世丛 丁丘丙丏丙丏万丝世) { }

	public virtual void ShowWindow() { }

	protected virtual void Update() { }

	private void 一丅与丕丝东丝业丑() { }

	private void 丁丙丝丆丙丏世丄万(RadioButton 丑丑东且上不丅丛丙, bool 丅丌丌丈万业丆且七) { }

	private Color 丂丞业丟丄丌丛丁丝() { }

	private void 丄一丅丅丝上丏丘上() { }

	internal void 三世业专丗下丒丌与() { }

	private void 丌丅与一丛丌丙丕东(int 丏下与丆七丄丛丂丏) { }

	internal PropertiesArmoryItemContainer 不丘与丁业丝丑且东() { }

	protected virtual string 丏七丙专丕与丆世东() { }

	private FogSettings 丐上专下丐丞丁下丁() { }

	protected virtual void 丒万下上丕丒三丙专() { }

	internal virtual string 专丌七丌丈丈万丝丐() { }

	protected virtual void 世业丗丅丙丒与专丕() { }

	[IteratorStateMachine(typeof(丁丝与丅丙一丈丗丌))]
	private IEnumerator 丛丒丞万丙丂一不丏() { }

	private string 东七不丌丟三世专丑() { }

}
