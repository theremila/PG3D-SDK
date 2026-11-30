namespace Rilisoft;

internal class GameEventSetItemView : MonoBehaviour, 业七三丘上七上丞丈<GameEventItem, Int32, 与丝世丏丂丝丈丌丗>, 东业与丒丕丌万专一<GameEventSetItemView>
{
	internal enum 与丝世丏丂丝丈丌丗 : int
	{
		Normal = 0,
		Excluded = 1,
		ExcludedWithRollback = 2,
		Dropped = 3,
		Selected = 4,
	}

	[CompilerGenerated]
	private sealed class 丟三业七世且不丟丁 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟三业七世且不丟丁(int <>1__state) { }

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
	[七世与丄专丌丁七东]
	private int _containerId; //Field offset: 0x20
	private Nullable<Boolean> 上东七丗世与丟上丘; //Field offset: 0x24
	[SerializeField]
	[七世与丄专丌丁七东]
	private 与丝世丏丂丝丈丌丗 _state; //Field offset: 0x28
	private Coroutine 东且丟不专与丁丁且; //Field offset: 0x30
	[CompilerGenerated]
	private GameEventItem <与丌丄专东业上丐丑>k__BackingField; //Field offset: 0x38
	private Vector3 上丝丈丁丘丝与万丙; //Field offset: 0x40
	[CompilerGenerated]
	private Action<GameEventSetItemView> 丁丝丟下丐丅丐上丕; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x58
	[SerializeField]
	protected UILabel _nameLabel; //Field offset: 0x60
	[SerializeField]
	protected UILabel _countLabel; //Field offset: 0x68
	[SerializeField]
	protected UISprite _bgSprite; //Field offset: 0x70
	private Color 丏七丈丙一丟下丕丐; //Field offset: 0x78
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

	public override event Action<GameEventSetItemView> 丁丝丟下丐丅丐上丕
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private override int 丁业三丅丕丆丁丑世
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	public private override GameEventItem 与丐七与下丞丘丘丐
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected UIBasicSprite 世丟东丗三丐丄三丛
	{
		 get { } //Length: 107
	}

	public override bool 丘丘且世一三专且一
	{
		 get { } //Length: 84
		 set { } //Length: 277
	}

	public override 与丝世丏丂丝丈丌丗 丛丅丏万丁丌世丒世
	{
		 get { } //Length: 4
		 set { } //Length: 583
	}

	public GameEventSetItemView() { }

	[CompilerGenerated]
	public override void add_Clicked(Action<GameEventSetItemView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override GameEventItem get_Context() { }

	public override 与丝世丏丂丝丈丌丗 get_CurrentState() { }

	public override bool get_LastDropped() { }

	public override int get_Parameter() { }

	public void OnClick() { }

	private void OnDisable() { }

	public void PlayItemChangeAnimation() { }

	[CompilerGenerated]
	public override void remove_Clicked(Action<GameEventSetItemView> 丞丟丟上七丗不下丐) { }

	public override void set_CurrentState(与丝世丏丂丝丈丌丗 丞丟丟上七丗不下丐) { }

	public override void set_LastDropped(bool 丞丟丟上七丗不下丐) { }

	public override void Setup(GameEventItem 丁与丆丞且丄七下与, int 业丕丆且丞与万上丈, 与丝世丏丂丝丈丌丗 丄丒丁丅丞专一且丛) { }

	private void Update() { }

	[CompilerGenerated]
	private void 丁丐七丂丄丌与不丒(GameEventItem 丞丟丟上七丗不下丐) { }

	protected UIBasicSprite 上丁丝三丗且三下上() { }

	[IteratorStateMachine(typeof(丟三业七世且不丟丁))]
	private IEnumerator 专三丌专丌下丁丝丒() { }

	private void 丙业业东世七万上专(int 丞丟丟上七丗不下丐) { }

}
