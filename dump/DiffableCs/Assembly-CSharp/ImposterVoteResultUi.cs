//Type is in global namespace

public class ImposterVoteResultUi : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅上丝丘一丝下丐与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ImposterVoteResultUi <>4__this; //Field offset: 0x20
		public int voteResult; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30
		private bool <delayTwoPrints>5__2; //Field offset: 0x38
		private bool <imposterFound>5__3; //Field offset: 0x39
		private bool <voteForPlayer>5__4; //Field offset: 0x3A
		private string <topText>5__5; //Field offset: 0x40
		private string <centerText>5__6; //Field offset: 0x48
		private string <bottomText>5__7; //Field offset: 0x50
		private Enumerator<UILabel> <>7__wrap7; //Field offset: 0x58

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
		public 丅上丝丘一丝下丐与(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	[CompilerGenerated]
	private sealed class 上丁丏丏三与丘丈丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UILabel label; //Field offset: 0x20
		public string text; //Field offset: 0x28
		public float speed; //Field offset: 0x30
		public ImposterVoteResultUi <>4__this; //Field offset: 0x38
		private WaitForSecondsRealtime <waitCoroutine>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x48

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
		public 上丁丏丏三与丘丈丑(int <>1__state) { }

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
	private sealed class 丌丙丌丌丄业丛丞丕
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
		public ValueTuple<Boolean, String, String> playerData; //Field offset: 0x10

		public 丌丙丌丌丄业丛丞丕() { }

		internal bool 丐与丄丁丛丕丝世丂(ValueTuple<String, Color32> x) { }

	}

	private static readonly int 下丑丒专世丑业丆世; //Field offset: 0x0
	private static readonly int 且三丟三丗丆丏东丐; //Field offset: 0x4
	private static readonly int 丒丏丙万丙丐丏专上; //Field offset: 0x8
	private static readonly int 丕丒丕丙丁丄丟丌丑; //Field offset: 0xC
	private static readonly int 东七万丑业丐七丗上; //Field offset: 0x10
	[SerializeField]
	private UILabel _topTextLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel _bottomTextLabel; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> _centerTextLabel; //Field offset: 0x60
	[SerializeField]
	private Animator _animator; //Field offset: 0x68
	[SerializeField]
	private UITextureMasked _playerTexture; //Field offset: 0x70
	[SerializeField]
	private GameObject _crossGameObject; //Field offset: 0x78
	[SerializeField]
	private GameObject _imposterStampGameObject; //Field offset: 0x80
	[SerializeField]
	private UISprite _playerColoredBackground; //Field offset: 0x88
	[Header("Задержка между символами")]
	[Range(0, 1)]
	[SerializeField]
	private float _textPrintDelay; //Field offset: 0x90
	[Header("Sound fx")]
	[SerializeField]
	private AudioClip resultSound; //Field offset: 0x98
	private ImposterVoteController 业丞丙丘与丙丅丘丁; //Field offset: 0xA0
	private bool 丌万丂丂专丞世丌丐; //Field offset: 0xA8
	private bool 丅一丏丈丂丟丁丏丑; //Field offset: 0xA9
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
	private Dictionary<Int32, ValueTuple`3<Boolean, String, String>> 东丁丁丂丐丂丅三丕; //Field offset: 0xB0

	private static ImposterVoteResultUi() { }

	public ImposterVoteResultUi() { }

	public void OnCanExitAnimationEvent() { }

	private void OnDisable() { }

	public void OnPrintTextAnimationEvent() { }

	[IteratorStateMachine(typeof(丅上丝丘一丝下丐与))]
	private IEnumerator 丁世丛一丕丌万丛丞(int 一丄专丄丌丈丗丘丕, Action 一丝丙一丅三不丒丞) { }

	[CompilerGenerated]
	private bool 丅万丞丏丒丐三不不() { }

	internal void 丈三丟丁丄万丘丄东(ImposterVoteController 上丈万丄丛丂一一且) { }

	internal void 下丘丞下东丝丆丒下() { }

	[IteratorStateMachine(typeof(上丁丏丏三与丘丈丑))]
	private IEnumerator 与与丁丕万丈丞七丑(float 万一丏三丕业三下丙, string 丘业丑丕丕丅丙与不, UILabel 丏丂与下一丏上丑丒) { }

	private void 业一丙丅丟丝东丑世() { }

	private void 丛三丄丄万万三万丘() { }

	[CompilerGenerated]
	private bool 丞丁丐世丑丒一丏丆() { }

}
