//Type is in global namespace

public class ImposterVoteResultUi : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丗丏丙业丅万丁丛
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
		public ValueTuple<Boolean, String, String> playerData; //Field offset: 0x10

		public 丅丗丏丙业丅万丁丛() { }

		internal bool 且丒丝丙丈丅上专丌(ValueTuple<String, Color32> x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丏丛丞专东下丄丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丘丏丛丞专东下丄丆(int <>1__state) { }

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
	private sealed class 丟丕丆专业丆丗丛丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟丕丆专业丆丗丛丐(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	private static readonly int 丟三专东丗专三不丛; //Field offset: 0x0
	private static readonly int 七丘专丗与丘一一与; //Field offset: 0x4
	private static readonly int 丈与丏丘丗丝丟丞丞; //Field offset: 0x8
	private static readonly int 丟丞丂丄丞丞下丛且; //Field offset: 0xC
	private static readonly int 丘丝且丒丈且丗不不; //Field offset: 0x10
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
	private ImposterVoteController 丑世丄七专丘丒丙东; //Field offset: 0xA0
	private bool 丂丝与上业丂丑丌丌; //Field offset: 0xA8
	private bool 万七专丝丅丆丗丂丗; //Field offset: 0xA9
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
	private Dictionary<Int32, ValueTuple`3<Boolean, String, String>> 三且三上上丆丗七上; //Field offset: 0xB0

	private static ImposterVoteResultUi() { }

	public ImposterVoteResultUi() { }

	public void OnCanExitAnimationEvent() { }

	private void OnDisable() { }

	public void OnPrintTextAnimationEvent() { }

	internal void 三丗丘下一丐丟上世() { }

	private void 丏丂丐一上丟丟丙丙() { }

	[CompilerGenerated]
	private bool 丑丁丈丘世丆丟丂丅() { }

	internal void 丒丁丈丙且丂丂丕世(ImposterVoteController 丐丐丟丝丕下世丄万) { }

	[IteratorStateMachine(typeof(丟丕丆专业丆丗丛丐))]
	private IEnumerator 丗世且世七丘七丆上(int 丕不丝丐与七丂丁专, Action 丙下丝丒丌下丛七丌) { }

	private void 丗丘三丂丑且万一与() { }

	[CompilerGenerated]
	private bool 且丘七丂与三丁丞且() { }

	[IteratorStateMachine(typeof(丘丏丛丞专东下丄丆))]
	private IEnumerator 丙专丆且丙丛丆丏丑(float 丑丛丘丌上丑丕丘丄, string 三上上丒东丘丝一丅, UILabel 下丈丒世丐上且丄丙) { }

}
