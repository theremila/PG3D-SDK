//Type is in global namespace

public class CraftNewItemWindowController : BaseWindowController
{
	[CompilerGenerated]
	private sealed class 丄上世丙一丝丟丗东
	{
		public string itemId; //Field offset: 0x10
		public CategoryNames category; //Field offset: 0x18
		public Texture texture; //Field offset: 0x20

		public 丄上世丙一丝丟丗东() { }

		internal void 丁专七上丛不上丌万(ParticleSystem p) { }

		internal void 与丗且丆东丈丏下三(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丅丟专业业丄七丆丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20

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
		public 丅丟专业业丄七丆丝(int <>1__state) { }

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
	private sealed class 丆世丂丒东丙丙上丄
	{
		public 丟七世丄一世一丘上 itemBase; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public 丆世丂丒东丙丙上丄() { }

		internal void 丁专七上丛不上丌万(ParticleSystem p) { }

		internal void 与丗且丆东丈丏下三(UILabel l) { }

	}

	public static CraftNewItemWindowController Instance; //Field offset: 0x0
	[SerializeField]
	private ParticleSystem[] particles; //Field offset: 0x28
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x30
	public UILabel[] itemName; //Field offset: 0x38

	public CraftNewItemWindowController() { }

	protected virtual void Awake() { }

	public void Setup(string 丂不七丄世万丁丆世, CategoryNames 丗一专丁不丘下丞东) { }

	internal static CraftNewItemWindowController 丂三丁丗丘丛与下丁(丟七世丄一世一丘上 一丒不万丕丟丞丆丆, Transform 不丘丗世丛丗丈不丏, string 丒丑万一专丁丑丐丐, int 东丈丂下丞世世丕三 = 100500) { }

	internal void 世丅专与且万丌丗七(丟七世丄一世一丘上 一丒不万丕丟丞丆丆) { }

	[IteratorStateMachine(typeof(丅丟专业业丄七丆丝))]
	private IEnumerator 丟东且丏上专丐世丗(float 丘丗丙上且三丒丏丛) { }

}
