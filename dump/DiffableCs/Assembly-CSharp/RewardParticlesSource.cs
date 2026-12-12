//Type is in global namespace

internal class RewardParticlesSource : PGBehaviour
{
	public class Settings
	{
		public float emmitDelay; //Field offset: 0x10
		public float moveDelay; //Field offset: 0x14
		public float radius; //Field offset: 0x18
		public int maxPacticlesCount; //Field offset: 0x1C
		public float particlesSpeed; //Field offset: 0x20
		public float particlePositionDelta; //Field offset: 0x24

		public Settings() { }

	}

	[CompilerGenerated]
	private sealed class 一丈丕丙专丐丄丛世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardParticlesSource <>4__this; //Field offset: 0x20
		private float <currentEmmitDelay>5__2; //Field offset: 0x28
		private int <allEmmitedParticlesCount>5__3; //Field offset: 0x2C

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
		public 一丈丕丙专丐丄丛世(int <>1__state) { }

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
	private sealed class 且丕业丗丗丈丘丕下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardParticlesSource <>4__this; //Field offset: 0x20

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
		public 且丕业丗丗丈丘丕下(int <>1__state) { }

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
	private static Action<RewardParticlesSource> 丆丌丑丅丁七丄丐东; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 三世七与下丟世且丝; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丝丆世丗下丄万丕丞; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丆三丞与丆丙丌丈且; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丞不丟丒与丁东丛三; //Field offset: 0x20
	[SerializeField]
	internal SimpleTweenePlayer playOnEmmit; //Field offset: 0x50
	[SerializeField]
	internal PGPlaySound soundOnPlay; //Field offset: 0x58
	private RewardParticlesReceiver 与丗丁丞世丗丈丞丂; //Field offset: 0x60
	private 上丕丂业丈丐七丆上 下丑丏东丘丈丌万东; //Field offset: 0x68
	[SerializeField]
	private MiniPoolMonoBehaviour particlesPool; //Field offset: 0xA8
	[SerializeField]
	private GameObject countHolder; //Field offset: 0xB0
	[SerializeField]
	private UILabel countLabel; //Field offset: 0xB8
	[SerializeField]
	private float showCountTime; //Field offset: 0xC0
	private bool 丟丗七丆不丅丄丙丌; //Field offset: 0xC4
	private Settings 下不丒三与丑丙万丒; //Field offset: 0xC8
	private List<RewardParticle> 丆丟丆业丈丆丟丁丈; //Field offset: 0xD0
	private float 丞丛丌丁与七丆丏下; //Field offset: 0xD8
	private Coroutine 丑丈上丈东与与世丞; //Field offset: 0xE0
	private Transform 丌丒不业世丝丛万丟; //Field offset: 0xE8
	private int 专世丈世不东丄丌丟; //Field offset: 0xF0
	private Coroutine 丏丐丌丁丈且丟丐丅; //Field offset: 0xF8
	private int 丛上丌丆七与丄丕东; //Field offset: 0x100

	internal static event Action<RewardParticlesSource> 丆三丞与丆丙丌丈且
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丆丌丑丅丁七丄丐东
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<RewardParticlesSource> 三世七与下丟世且丝
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丝丆世丗下丄万丕丞
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丞不丟丒与丁东丛三
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal bool 丁三且丗丝丕丛丙世
	{
		internal get { } //Length: 8
	}

	internal 上丕丂业丈丐七丆上 上丕丂业丈丐七丆上
	{
		internal get { } //Length: 41
	}

	internal RewardParticlesReceiver 东下丑丂丞丟三丏丄
	{
		internal get { } //Length: 5
	}

	public RewardParticlesSource() { }

	private void OnDisable() { }

	private void 一下丟丏东丈丞且丒() { }

	private void 一丞丐丅东丙一专丛() { }

	private void 七丐丐丝东丆七上三() { }

	[CompilerGenerated]
	internal static void 丅东且万丞与丐丈且(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丅丞丙丌七丏丏丏丝(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丈丕一丞丒丂丏丆下(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丏与万丄丂丏丈上丗(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(且丕业丗丗丈丘丕下))]
	private IEnumerator 丐丆丟丙不丅丞且丈() { }

	internal bool 丑丂丐丞丌东丝丙东() { }

	[CompilerGenerated]
	internal static void 丑丙丟丏丘世不丆丝(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	private void 丒专下下丒且上丏丁() { }

	[CompilerGenerated]
	internal static void 专三丂万丝丐丙一丆(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	private void 丗下丙丐不专丂丏丕() { }

	internal 上丕丂业丈丐七丆上 丕下且丄三万丂丅丒() { }

	[CompilerGenerated]
	internal static void 丕丏且丟丞丐丗丝丑(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丕丑丂与丒世丝丟丂(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	private void 业丑丒丏世丕丐且丅() { }

	[CompilerGenerated]
	internal static void 丛丒丞且丟丐丅专丈(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	internal RewardParticlesReceiver 东七丐丁丑世丕万丗() { }

	internal void 东万三丄丐丘丈丂丗(上丕丂业丈丐七丆上 丗下一东丒丟丙七东, RewardParticlesReceiver 丒丅丘丂丕丝下上丁, Settings 丘上世丟万且丙丝万, Transform 业丂世丂不与丞东丝 = null) { }

	private void 东三丑丄丅丝丗丗丁() { }

	[CompilerGenerated]
	internal static void 丞万丙丛一丄丄且丙(Action<RewardParticlesSource> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(一丈丕丙专丐丄丛世))]
	private IEnumerator 丟七万丄丏丈丘丗丛() { }

}
