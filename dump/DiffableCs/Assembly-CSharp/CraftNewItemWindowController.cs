//Type is in global namespace

public class CraftNewItemWindowController : BaseWindowController
{
	[CompilerGenerated]
	private sealed class 七丛专业丗丝一三且
	{
		public 丆东丛万七一丗与七 itemBase; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public 七丛专业丗丝一三且() { }

		internal void 一丂丐丝业丛业丄丁(UILabel l) { }

		internal void 世丐丘一七一丌丛丟(ParticleSystem p) { }

	}

	[CompilerGenerated]
	private sealed class 万上丑丄且一且三丘
	{
		public string itemId; //Field offset: 0x10
		public CategoryNames category; //Field offset: 0x18
		public Texture texture; //Field offset: 0x20

		public 万上丑丄且一且三丘() { }

		internal void 一丂丐丝业丛业丄丁(UILabel l) { }

		internal void 世丐丘一七一丌丛丟(ParticleSystem p) { }

	}

	[CompilerGenerated]
	private sealed class 丗三专丐三一丟下专 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗三专丐三一丟下专(int <>1__state) { }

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

	public static CraftNewItemWindowController Instance; //Field offset: 0x0
	[SerializeField]
	private ParticleSystem[] particles; //Field offset: 0x28
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x30
	public UILabel[] itemName; //Field offset: 0x38

	public CraftNewItemWindowController() { }

	protected virtual void Awake() { }

	public void Setup(string 丟东不万上不丌丆且, CategoryNames 丛丄丏丛丟丐不丞丐) { }

	[IteratorStateMachine(typeof(丗三专丐三一丟下专))]
	private IEnumerator 丂专丑三万丏丆七七(float 丄专丄世与与丆丏丙) { }

	internal static CraftNewItemWindowController 上业万丘丆业丑丝丝(丆东丛万七一丗与七 上丒丝丌丐与丌三丂, Transform 三业丆丁丞下丒丌万, string 丂丐丆上丐丙丒丞丂, int 东与丈丏与丞不下一 = 100500) { }

	internal void 丙一丈丞上万丑业丝(丆东丛万七一丗与七 上丒丝丌丐与丌三丂) { }

}
