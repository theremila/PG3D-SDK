namespace Rilisoft;

public class OneChestGameEventView : AbstractGameEventView
{
	[CompilerGenerated]
	private sealed class 丁丆七不业七丌丕丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public bool toSuperChest; //Field offset: 0x28
		private 下丅不业丆不丕丑丌 <>8__1; //Field offset: 0x30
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
		public 丁丆七不业七丌丕丏(int <>1__state) { }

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
	private sealed class 上一下丏不丝丑且丒
	{
		public OneChestGameEventView <>4__this; //Field offset: 0x10
		public bool waitHideChests; //Field offset: 0x18
		public Action onChestsClose; //Field offset: 0x20
		public Action hideChest; //Field offset: 0x28
		public Action <>9__2; //Field offset: 0x30

		public 上一下丏不丝丑且丒() { }

		internal void 万东丝不丟一与丂丅() { }

		internal void 与丙且专三上丂丙丞() { }

		internal void 丑丅丞丙丏丛丌下专() { }

	}

	[CompilerGenerated]
	private sealed class 下丅不业丆不丕丑丌
	{
		public bool fillUpdated; //Field offset: 0x10

		public 下丅不业丆不丕丑丌() { }

		internal void 与丞丑丌丂丏七丛丂() { }

	}

	[CompilerGenerated]
	private sealed class 下世丝丛丑万丌一丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丘丌丑专七专七世丈 gameEvent; //Field offset: 0x20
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
		public 下世丝丛丑万丌一丑(int <>1__state) { }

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
	private sealed class 丑丂上丅与丅丕丞业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丂上丅与丅丕丞业(int <>1__state) { }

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

	private const string 丆丏丒万丂丘丙丁丅; //Field offset: 0x0
	private const string 丒丆丆丆丄上丘万丑; //Field offset: 0x0
	private const string 万不丒一丁丅上丝一; //Field offset: 0x0
	private const string 丄万三丑丛且丘丙丞; //Field offset: 0x0
	private const string 丈丌不七与东一丏专; //Field offset: 0x0
	private 丘丌丑专七专七世丈 丅业东丅丑丘专一丙; //Field offset: 0xE0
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
	private bool <丄不一丟丛丞丈万不>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private bool <七业丈丌丘上下丂世>k__BackingField; //Field offset: 0x125

	public virtual bool 丂丝业丆丘丛丂丘丈
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public virtual bool 三丞专丘世丐且丄丈
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public OneChestGameEventView() { }

	public virtual void CloseChests(Action 丕丞丈丈丗丑丆丙丙, bool 丕与七丆上丂丄一丏 = false) { }

	[CompilerGenerated]
	public virtual bool get_AnyAnimationsPlaying() { }

	[CompilerGenerated]
	public virtual bool get_SpinActive() { }

	public void Hide() { }

	protected virtual void OnEnable() { }

	public virtual void Show(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, bool 丑七丘一丁世万一丈 = false) { }

	public virtual void Shutdown() { }

	public virtual void SpinTo(int 丂丌七且丑丛丒丘一, List<GameEventItemData> 丈世丏丅丗业丅专三) { }

	public void UpdateSpinButtonsAndChests() { }

	[CompilerGenerated]
	protected virtual void 丅丁丛丏丈七丙丗东(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 上丈丛丂专专丐丌丑() { }

	[IteratorStateMachine(typeof(丑丂上丅与丅丕丞业))]
	private IEnumerator 上丑丑丗万丒丑丕丝(int 丂丌七且丑丛丒丘一) { }

	private void 上业万丘丆业丑丝丝() { }

	[IteratorStateMachine(typeof(下世丝丛丑万丌一丑))]
	private IEnumerator 与三七丐东丈丗一丒(丘丌丑专七专七世丈 丘下丘丘一上丌且丕, bool 丑七丘一丁世万一丈 = false) { }

	[IteratorStateMachine(typeof(丁丆七不业七丌丕丏))]
	private IEnumerator 丒与万丑丟丒七七丆(bool 丅丑万一丙丘东专丑) { }

	[CompilerGenerated]
	protected virtual void 丗丙且世丟业世丁丆(bool 丞丟丟上七丗不下丐) { }

}
