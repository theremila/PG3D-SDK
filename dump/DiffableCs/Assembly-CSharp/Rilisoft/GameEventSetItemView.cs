namespace Rilisoft;

internal class GameEventSetItemView : MonoBehaviour, 丄丁丟丛丈丞丒丕且<GameEventItem, Int32, 丂世丈丆丏万七下丈>, 丙丁丟东丛丝丗丗丒<GameEventSetItemView>
{
	internal enum 丂世丈丆丏万七下丈 : int
	{
		Normal = 0,
		Excluded = 1,
		ExcludedWithRollback = 2,
		Dropped = 3,
		Selected = 4,
	}

	[CompilerGenerated]
	private sealed class 与丅丈万丏且上七丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetItemView <>4__this; //Field offset: 0x20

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
		public 与丅丈万丏且上七丗(int <>1__state) { }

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

	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private int _containerId; //Field offset: 0x20
	private Nullable<Boolean> 丅丅丗丏丏七与丈一; //Field offset: 0x24
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private 丂世丈丆丏万七下丈 _state; //Field offset: 0x28
	private Coroutine 万丐丛丕丏万三丑丞; //Field offset: 0x30
	[CompilerGenerated]
	private GameEventItem <三丛上万丗丆专与七>k__BackingField; //Field offset: 0x38
	private Vector3 丂丙丗丅丏丏丄丘且; //Field offset: 0x40
	[CompilerGenerated]
	private Action<GameEventSetItemView> 丑丌七丅丝上万下东; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x58
	[SerializeField]
	protected UILabel _nameLabel; //Field offset: 0x60
	[SerializeField]
	protected UILabel _countLabel; //Field offset: 0x68
	[SerializeField]
	protected UISprite _bgSprite; //Field offset: 0x70
	private Color 丏一丘丅丈丁万上丘; //Field offset: 0x78
	[SerializeField]
	protected UISprite _raritySprite; //Field offset: 0x88
	[SerializeField]
	protected GameObject _excludedIndicator; //Field offset: 0x90
	[SerializeField]
	protected GameObject _excludedCancel; //Field offset: 0x98
	[SerializeField]
	protected GameObject _wonIndicator; //Field offset: 0xA0
	[SerializeField]
	public UIWidget _selectorIndicator; //Field offset: 0xA8
	[SerializeField]
	protected GameObject _lastDroppedIndicator; //Field offset: 0xB0
	[SerializeField]
	protected GameObject _gearsIndicator; //Field offset: 0xB8
	[SerializeField]
	protected GameObject _gemsIndicator; //Field offset: 0xC0
	[SerializeField]
	protected GameObject _coinsIndicator; //Field offset: 0xC8
	[SerializeField]
	protected GameObject _changeItemIndicator; //Field offset: 0xD0
	[SerializeField]
	protected float _changeAnimationPlayingTime; //Field offset: 0xD8

	public override event Action<GameEventSetItemView> 丑丌七丅丝上万下东
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected UIBasicSprite 丌丕丅丄且丙下且一
	{
		 get { } //Length: 107
	}

	public override 丂世丈丆丏万七下丈 丏丈世丟丑丑丟丅上
	{
		 get { } //Length: 4
		 set { } //Length: 583
	}

	public override bool 丏丕丞丕与丛丙丈丘
	{
		 get { } //Length: 84
		 set { } //Length: 277
	}

	public private override int 丗丁丞丛丑丗丛丙丂
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	public private override GameEventItem 东三丕东丟万世专丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventSetItemView() { }

	[CompilerGenerated]
	public override void add_Clicked(Action<GameEventSetItemView> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override GameEventItem get_Context() { }

	public override 丂世丈丆丏万七下丈 get_CurrentState() { }

	public override bool get_LastDropped() { }

	public override int get_Parameter() { }

	public void OnClick() { }

	private void OnDisable() { }

	public void PlayItemChangeAnimation() { }

	[CompilerGenerated]
	public override void remove_Clicked(Action<GameEventSetItemView> 丞丟丙丅下万丒丙七) { }

	public override void set_CurrentState(丂世丈丆丏万七下丈 丞丟丙丅下万丒丙七) { }

	public override void set_LastDropped(bool 丞丟丙丅下万丒丙七) { }

	public override void Setup(GameEventItem 丁丝七丟丅丑丁丛丌, int 丁丘丙丏丙丏万丝世, 丂世丈丆丏万七下丈 世世丅丒东丕丅丟世) { }

	private void Update() { }

	[CompilerGenerated]
	private void 丁丘丈丝丐丗下七丕(GameEventItem 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(与丅丈万丏且上七丗))]
	private IEnumerator 丆一丒东丌丗丞丘东() { }

	protected UIBasicSprite 丑丁丒专且丐丐三专() { }

	private void 丒万世专丈上丛丄丄(int 丞丟丙丅下万丒丙七) { }

}
