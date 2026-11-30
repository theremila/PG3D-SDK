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
	private sealed class 专万东专丌丑七世丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专万东专丌丑七世丄(int <>1__state) { }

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
	private sealed class 丟业东丕丛丗丕丑丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟业东丕丛丗丕丑丙(int <>1__state) { }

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
	private static Action<RewardParticlesSource> 与业丞丗丕丗丞世丒; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丕上丌丒一丆丆三丏; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 上三丏丏丝丂丆丁上; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丝丝一下上三世丗丟; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丝丁丘万丗丛丁万东; //Field offset: 0x20
	[SerializeField]
	internal SimpleTweenePlayer playOnEmmit; //Field offset: 0x50
	[SerializeField]
	internal PGPlaySound soundOnPlay; //Field offset: 0x58
	private RewardParticlesReceiver 专且丟丁东丝上丛丐; //Field offset: 0x60
	private 丂七丙丟丛东丄丑丑 丆丁丞丟丏上不丟下; //Field offset: 0x68
	[SerializeField]
	private MiniPoolMonoBehaviour particlesPool; //Field offset: 0xA8
	[SerializeField]
	private GameObject countHolder; //Field offset: 0xB0
	[SerializeField]
	private UILabel countLabel; //Field offset: 0xB8
	[SerializeField]
	private float showCountTime; //Field offset: 0xC0
	private bool 万丁丒且丗丄丅不丐; //Field offset: 0xC4
	private Settings 上丁专丞丆丛七丝专; //Field offset: 0xC8
	private List<RewardParticle> 丗丁与丗下一丟丙丐; //Field offset: 0xD0
	private float 上七丄一丁丟一丟丞; //Field offset: 0xD8
	private Coroutine 丌专丑丛丙与丏丟丗; //Field offset: 0xE0
	private Transform 丁丆丐下丒丟丏丆东; //Field offset: 0xE8
	private int 且丄万丟三丝丟东丛; //Field offset: 0xF0
	private Coroutine 丕丐丛丒丆一丝与丌; //Field offset: 0xF8
	private int 世丘不丆丑丘丝一丗; //Field offset: 0x100

	internal static event Action<RewardParticlesSource> 上三丏丏丝丂丆丁上
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 与业丞丗丕丗丞世丒
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<RewardParticlesSource> 丕上丌丒一丆丆三丏
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丝丁丘万丗丛丁万东
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丝丝一下上三世丗丟
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal 丂七丙丟丛东丄丑丑 丂七丙丟丛东丄丑丑
	{
		internal get { } //Length: 41
	}

	internal RewardParticlesReceiver 丙七丐丂丙丐与一丗
	{
		internal get { } //Length: 5
	}

	internal bool 业三七业丐且且丄且
	{
		internal get { } //Length: 8
	}

	public RewardParticlesSource() { }

	private void OnDisable() { }

	[CompilerGenerated]
	internal static void 一丞丟丂一丌东丄丛(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 七丑万丆丁业专丞丑(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	internal void 七业东丝业与丐丛专(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛, RewardParticlesReceiver 丑丆东东丗丗东丁丏, Settings 丂三上丅丛丁丂且丏, Transform 丏不三丘与丗且丞丂 = null) { }

	[IteratorStateMachine(typeof(专万东专丌丑七世丄))]
	private IEnumerator 丅丕万丂丅专丂丐丈() { }

	[CompilerGenerated]
	internal static void 万丟东丅一丏丑丞丅(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	private void 丈三上与且丏丂丅丑() { }

	[CompilerGenerated]
	internal static void 上丏丁下专丕下丏七(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	private void 不丈万万不丄与不丄() { }

	private void 丐万不丑不丞丄专丄() { }

	[CompilerGenerated]
	internal static void 丒丆丑丅三丁丐丑且(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	private void 专丏丕丁下不丅丌业() { }

	[IteratorStateMachine(typeof(丟业东丕丛丗丕丑丙))]
	private IEnumerator 专丙丘世丛丂丒丏且() { }

	[CompilerGenerated]
	internal static void 丗丆三万世万下丅丌(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	private void 丗丌丌三丏丛丐丈丅() { }

	internal bool 丗丟一且丝丗丈丆丏() { }

	[CompilerGenerated]
	internal static void 且与专丆且丟丒三丕(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	private void 且东丞丄丐丏丟与丁() { }

	[CompilerGenerated]
	internal static void 丘专东丂三下丕丘丆(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	internal 丂七丙丟丛东丄丑丑 业丌丕丑七七专丕丌() { }

	[CompilerGenerated]
	internal static void 丛三丕丏上丐丞丁丐(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	private void 东丏丛东与丒丕丘上() { }

	[CompilerGenerated]
	internal static void 丝七七丝丂丆丄丆业(Action<RewardParticlesSource> 丞丟丟上七丗不下丐) { }

	internal RewardParticlesReceiver 丝上与丗一丁丞且丁() { }

}
