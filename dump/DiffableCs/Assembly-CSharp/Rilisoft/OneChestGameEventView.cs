namespace Rilisoft;

public class OneChestGameEventView : AbstractGameEventView
{
	[CompilerGenerated]
	private sealed class 丂下丏丑专与丕不下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public bool toSuperChest; //Field offset: 0x28
		private 不丞丆丗丞丒丂专丟 <>8__1; //Field offset: 0x30
		private Action <onChestHided>5__2; //Field offset: 0x38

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
		public 丂下丏丑专与丕不下(int <>1__state) { }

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
	private sealed class 不丞丆丗丞丒丂专丟
	{
		public bool fillUpdated; //Field offset: 0x10

		public 不丞丆丗丞丒丂专丟() { }

		internal void 上丘丟丛丟七世三东() { }

	}

	[CompilerGenerated]
	private sealed class 丏七世丝丕丅丈上丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public int containerId; //Field offset: 0x28
		private UICenterOnChild <centerOnChild>5__2; //Field offset: 0x30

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
		public 丏七世丝丕丅丈上丙(int <>1__state) { }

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
	private sealed class 丐丞万上丏丐丈不丌
	{
		public OneChestGameEventView <>4__this; //Field offset: 0x10
		public bool waitHideChests; //Field offset: 0x18
		public Action onChestsClose; //Field offset: 0x20
		public Action hideChest; //Field offset: 0x28
		public Action <>9__2; //Field offset: 0x30

		public 丐丞万上丏丐丈不丌() { }

		internal void 丄丂东且下丆七丏丗() { }

		internal void 丑丝丆丈丈一万三丛() { }

		internal void 丙万丆丌丗上不世丟() { }

	}

	[CompilerGenerated]
	private sealed class 丛丈三丐一三丞丈丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丝丒七不丟丄丕下丄 gameEvent; //Field offset: 0x20
		public OneChestGameEventView <>4__this; //Field offset: 0x28
		public bool playChangeAnimationIfPossible; //Field offset: 0x30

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
		public 丛丈三丐一三丞丈丌(int <>1__state) { }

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

	private const string 丐与下丅丕丙丙丝丕; //Field offset: 0x0
	private const string 丗丂丂丗业丆万世不; //Field offset: 0x0
	private const string 七丁上丐世与丘不丌; //Field offset: 0x0
	private const string 不丂不七丈丅丂且丟; //Field offset: 0x0
	private const string 丛丂与世丘丐东丙世; //Field offset: 0x0
	private 丝丒七不丟丄丕下丄 丆丂三专丝不丑丌与; //Field offset: 0xE0
	[SerializeField]
	private UILabel _spinPriceLabel; //Field offset: 0xE8
	[SerializeField]
	private GameObject _parentEventSpinButton; //Field offset: 0xF0
	[SerializeField]
	private GameObject _childEventSpinButton; //Field offset: 0xF8
	[Header("chest settings")]
	[SerializeField]
	private Animator _animator; //Field offset: 0x100
	[SerializeField]
	private Animator _baseChestAnimator; //Field offset: 0x108
	[SerializeField]
	private Animator _superChestAnimator; //Field offset: 0x110
	[SerializeField]
	private float _animationNewChestTime; //Field offset: 0x118
	[SerializeField]
	private float _animationHideChestTime; //Field offset: 0x11C
	[SerializeField]
	private float _animationShowChestTime; //Field offset: 0x120
	[CompilerGenerated]
	private bool <丟丁东丟丂七丞三丗>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private bool <与东东上上丑专丛丒>k__BackingField; //Field offset: 0x125

	public virtual bool 且丁丁业丐丘一七丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public virtual bool 世且丒不东万专下三
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public OneChestGameEventView() { }

	public virtual void CloseChests(Action 丙业丅丈丌东丗与丅, bool 且丁丏丂丌且专丟丘 = false) { }

	[CompilerGenerated]
	public virtual bool get_AnyAnimationsPlaying() { }

	[CompilerGenerated]
	public virtual bool get_SpinActive() { }

	public void Hide() { }

	protected virtual void OnEnable() { }

	public virtual void Show(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, bool 丟与丐丂专丕丅丛不 = false) { }

	public virtual void Shutdown() { }

	public virtual void SpinTo(int 业丄业丈丙丂下丑上, List<GameEventItemData> 丂业万万不七业业丘) { }

	public void UpdateSpinButtonsAndChests() { }

	[CompilerGenerated]
	protected virtual void 丁丏丟丛丑世丄世世(bool 丞丟丙丅下万丒丙七) { }

	private void 丂三丁丗丘丛与下丁() { }

	[IteratorStateMachine(typeof(丂下丏丑专与丕不下))]
	private IEnumerator 万下丟丝东业下丟丕(bool 万下下丌丒万丝丙丐) { }

	[IteratorStateMachine(typeof(丛丈三丐一三丞丈丌))]
	private IEnumerator 丈丅丐世丈东丝丛丞(丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, bool 丟与丐丂专丕丅丛不 = false) { }

	[CompilerGenerated]
	private void 业丝丆丌且一丂丁与() { }

	[CompilerGenerated]
	protected virtual void 丝上丛七丂丞不七丆(bool 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丏七世丝丕丅丈上丙))]
	private IEnumerator 丞丑丕丌丘丒丒丏丝(int 业丄业丈丙丂下丑上) { }

}
