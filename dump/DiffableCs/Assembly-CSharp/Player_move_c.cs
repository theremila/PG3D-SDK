//Type is in global namespace

internal sealed class Player_move_c : VTableHolder, 三上丏丆东丙下丂丐, 与七丗丐丛丅万丛丌, 不三东丕丕丂丆丛丌, 丗世三且丑三上丂一
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Material> <>9__1150_2; //Field offset: 0x8
		public static Action<Boolean> <>9__1958_0; //Field offset: 0x10
		public static Comparison<RaycastHit> <>9__2112_0; //Field offset: 0x18
		public static Comparison<RaycastHit> <>9__2117_0; //Field offset: 0x20
		public static Action<Transform> <>9__2216_0; //Field offset: 0x28
		public static Action<Transform> <>9__2216_1; //Field offset: 0x30
		public static Action<Transform> <>9__2217_0; //Field offset: 0x38
		public static Action<Transform> <>9__2217_1; //Field offset: 0x40
		public static Action<Transform> <>9__2218_0; //Field offset: 0x48
		public static Action<Transform> <>9__2218_1; //Field offset: 0x50
		public static Comparison<RaycastHit> <>9__2219_0; //Field offset: 0x58

		private static <>c() { }

		public <>c() { }

		internal void 丂且与七丑且丒丟丑(Material m) { }

		internal void 七丐丑丝丅丈丐丏丁(Transform t) { }

		internal int 丈丟七丁上丅不丌丗(RaycastHit a, RaycastHit b) { }

		internal void 三上丌丗三丄丞丄丈(Transform t) { }

		internal void 上丐丞且丁丅与丅世(bool success) { }

		internal void 不丑不丁丘丞业丅丌(Transform t) { }

		internal int 与丐丙丒上丞丐丙丏(RaycastHit a, RaycastHit b) { }

		internal bool 与世丘上丘丒不东三(丘丞专且世丁且上三 maker) { }

		internal int 丘专不丙丑丘丆七丅(RaycastHit a, RaycastHit b) { }

		internal void 丛丆丆丄与不不丆万(Transform t) { }

		internal void 东丁丂丁七丝丞世东(Transform t) { }

		internal void 东丅一与丕丛丗与丒(Transform t) { }

	}

	public class BonusAttackAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusAttackAdditionalOptions(float 世丏丆丝丆丌丟七丌, float 与丒丘一丌不万万丘) { }

	}

	public class BonusSpeedAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusSpeedAdditionalOptions(float 世丏丆丝丆丌丟七丌, float 与丒丘一丌不万万丘) { }

	}

	public class EffectAdditionalOptions
	{
		[SerializeField]
		internal int SenderPixelID; //Field offset: 0x10
		[SerializeField]
		internal float Time; //Field offset: 0x14

		public EffectAdditionalOptions() { }

		internal string 丏业业专丁丗且丈一() { }

	}

	public class ElectricShockAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal ElectricShockAdditionalOptions(float 世丏丆丝丆丌丟七丌, float 与丒丘一丌不万万丘) { }

	}

	public class MultiplierEffectAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float multiplier; //Field offset: 0x18

		internal MultiplierEffectAdditionalOptions(float 丕丝丗七东且不丝下, float 与丒丘一丌不万万丘, int 世丑丙专东世七丑丘) { }

	}

	[CompilerGenerated]
	private sealed class 一丑丌丛不上世丞上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float curseTimer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float <normalizedTime>5__2; //Field offset: 0x30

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
		public 一丑丌丛不上世丞上(int <>1__state) { }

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
	private sealed class 丁丁丈丆丕东丕丁业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds boom; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30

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
		public 丁丁丈丆丕东丕丁业(int <>1__state) { }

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
	private sealed class 丁丂丁丆丄与丟丏丘 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float delay; //Field offset: 0x30
		public float <>3__delay; //Field offset: 0x34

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
		public 丁丂丁丆丄与丟丏丘(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丁上丑丝丝丏丛且丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public 丁不上丒丝丏东丈丅 currentWeapon; //Field offset: 0x28
		public Animation currentWeaponAnimation; //Field offset: 0x30
		public int shootsCount; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x3C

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
		public 丁上丑丝丝丏丛且丈(int <>1__state) { }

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
	private sealed class 丁与万业丏丐丑七丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <timeToInvise>5__2; //Field offset: 0x28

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
		public 丁与万业丏丐丑七丑(int <>1__state) { }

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
	private sealed class 丁丘丅且不专丅丘与 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private GameObject trailEffectObject; //Field offset: 0x28
		public GameObject <>3__trailEffectObject; //Field offset: 0x30
		private float showDelay; //Field offset: 0x38
		public float <>3__showDelay; //Field offset: 0x3C
		private float showDuration; //Field offset: 0x40
		public float <>3__showDuration; //Field offset: 0x44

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
		public 丁丘丅且不专丅丘与(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丁业丒丝与三三丒下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丁业丒丝与三三丒下(int <>1__state) { }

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

	public sealed class 丂一万一上丐丕不上 : MulticastDelegate
	{

		public 丂一万一上丐丕不上(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 丂下一丌丂一丁丌专
	{
		public float stencil; //Field offset: 0x10

		public 丂下一丌丂一丁丌专() { }

		internal void 上丈丂丌丗业东丅下(Material m) { }

		internal void 上丟东丙丗业丑丛丕(Material m) { }

		internal void 丏丝丐世丙丏业丙且(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 丂下一丐丛丒业丑丑 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丂下一丐丛丒业丑丑(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丂不丘丛不丞业丗丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丂不丘丛不丞业丗丟(int <>1__state) { }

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
	private sealed class 丂丝上丆丅丅丌专丗 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float _lengthAnimShootDown; //Field offset: 0x24
		public float <>3___lengthAnimShootDown; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30
		private CancellationToken token; //Field offset: 0x38
		public CancellationToken <>3__token; //Field offset: 0x40
		private float <lengthAnimShoot>5__2; //Field offset: 0x48
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x50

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
		public 丂丝上丆丅丅丌专丗(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 七一下不一丗与丙丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float t; //Field offset: 0x28
		private WeaponSounds <w>5__2; //Field offset: 0x30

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
		public 七一下不一丗与丙丂(int <>1__state) { }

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
	private sealed class 七丅丈丛一且丛丟丁 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 七丅丈丛一且丛丟丁(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 七丈丞东丗丒丐不与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 七丈丞东丗丒丐不与(int <>1__state) { }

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
	private sealed class 七三丒世与丐丑丙与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七三丒世与丐丑丙与(int <>1__state) { }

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
	private sealed class 丄丁专上且丄丗与丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丄丁专上且丄丗与丑(int <>1__state) { }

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
	private sealed class 丄丄万丅丟丕丒丂万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private string <thisMethod>5__2; //Field offset: 0x28
		private IEnumerator <startSteps>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x38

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
		public 丄丄万丅丟丕丒丂万(int <>1__state) { }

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
	private sealed class 丄丈丄与下丙不丗下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds wpnSounds; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private Animation <weaponAnim>5__2; //Field offset: 0x30
		private float <timeMaxWaiting>5__3; //Field offset: 0x38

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
		public 丄丈丄与下丙不丗下(int <>1__state) { }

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

	public enum 丄与下丞下下丄丏丟 : int
	{
		none = 0,
		burning = 1,
		fireMushroom = 2,
		disabler = 3,
		blackMark = 4,
		dragon = 5,
		lightningEnemies = 6,
		disablerEffect = 7,
		resurrection = 8,
		attrackPlayer = 9,
		timeTravel = 10,
		lightningSelf = 11,
		rocketFly = 12,
		clearPoisons = 13,
		charm = 14,
		voodooSnowman = 15,
		sniperTeleport = 16,
		bigHead = 17,
		gadgetDenied = 18,
		ultimateAbilityOn = 19,
		ultimateAbilityOff = 20,
		damageBoost = 21,
		weakness = 22,
		blindBrownSand = 23,
		lightningEffect = 24,
		setMechPlayer = 25,
		blindWhiteNoise = 26,
		resetMechPlayer = 27,
		blindSnow = 28,
		lightningGroundEffect = 29,
		blindBrownLoki = 30,
		blindCyberCat = 31,
		blindRainbow = 32,
		blindFlashLight = 33,
		blindSmoke = 34,
		blindCartoonStars = 35,
		blindBlots = 36,
		BlindVeteranSniper = 37,
		ammoSteal = 38,
		blindDance = 39,
		blindMummyAndPerfume = 40,
		blindMummySun = 41,
		blindRadiation = 42,
		blindRobotInterference = 43,
		blindAntidote = 44,
		blindFairytale = 45,
		blindFullMoon = 46,
		heal = 47,
		blindStormCloud = 48,
		electricShock = 49,
		blindCrystalDivision = 50,
		consumableAid = 51,
		consumableArmorPlate = 52,
		blindEventHorizon = 53,
		blindSun = 54,
		blindMadColorer = 55,
		BlindRobotInterferenceViolet = 56,
		blindSharingan = 57,
		blindStars = 58,
		blindFirework = 59,
		PortalGrenade = 60,
		blindGhostEpee = 61,
		blindNavigationGlitch = 62,
		blindNavigationUnderwater = 63,
		blindDreamsWarden = 64,
		blindWinterCurse = 65,
		blindLightDevorer = 66,
		blindNumbers = 67,
		blindUnderwaterOverseer = 68,
		BlindPathLighter = 69,
		blindChromium = 70,
		blindScribbles = 71,
		BlindRGB = 72,
		BlindFrozen = 73,
		MobCurse = 74,
		BlindLeaves = 75,
		BlindStainedGlass = 76,
		BlindRadiationPink = 77,
		BlindDigitalNoise = 78,
		BlindFeather = 79,
		BlindDandelion = 80,
		BlindBlueLeaves = 81,
		BlindCultEye = 82,
		BlindBlackFriday = 83,
		BonusSpeed = 84,
		BonusAttack = 85,
		BlindEclipseHardbringer = 86,
		BlindSongDiStreets = 87,
		BlindSandstorm = 88,
		BlindHourglass = 89,
		BlindСlarification = 90,
		BlindLaserBurning = 91,
		BlindSignalTraser = 92,
		BlindThawingRapier = 93,
		BlindSimple = 94,
		BlindRec = 95,
		BlindDebugger = 96,
		BlindDragonScream = 97,
		BlindBlueBurning = 98,
		BlindNationalHero = 99,
		BlindKitsune = 100,
		BlindDisco = 101,
		BlindGrass = 102,
	}

	[CompilerGenerated]
	private sealed class 丄世七丑与东世丌丁 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private int skinIndex; //Field offset: 0x30
		public int <>3__skinIndex; //Field offset: 0x34
		private string _name; //Field offset: 0x38
		public string <>3___name; //Field offset: 0x40
		private string _altName; //Field offset: 0x48
		public string <>3___altName; //Field offset: 0x50
		private bool <prevWeaponUseLowBody>5__2; //Field offset: 0x58
		private 丕丙丏丏下丘不丝丆 <skin>5__3; //Field offset: 0x60
		private string <prefabPath>5__4; //Field offset: 0x68
		private 丘业丘丗丈丑一一丁 <weaponRequest>5__5; //Field offset: 0x70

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
		public 丄世七丑与东世丌丁(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丅丂丝丅丘丑丏下丙
	{
		public int weaponIndex; //Field offset: 0x10

		public 丅丂丝丅丘丑丏下丙() { }

		internal bool 下丟七丟不专一丏三(丁不上丒丝丏东丈丅 ww) { }

	}

	[CompilerGenerated]
	private sealed class 丅下万丛万万三丁丈 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丅下万丛万万三丁丈(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丅丒东东丌丏七丏丌 : int
	{
		Medkit = 0,
		Weapon = 1,
		Pet = 2,
		MedStation = 3,
		Bonus = 4,
		Regeneration = 5,
		HealCollider = 6,
		All = 7,
	}

	[CompilerGenerated]
	private sealed class 丆一不丒业丕丒丌上 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丆一不丒业丕丒丌上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丆丂与丞丑丕丒丅丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private Animation <anim>5__2; //Field offset: 0x28
		private int <punchesCount>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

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
		public 丆丂与丞丑丕丒丅丄(int <>1__state) { }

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
	private sealed class 丆丄丐丆丒丂丏东七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丆丄丐丆丒丂丏东七(int <>1__state) { }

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
	private sealed class 丆三丈东专丆丗丝东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丆三丈东专丆丗丝东(int <>1__state) { }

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
	private sealed class 丆业一丝丟一丕丝丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool isFinished; //Field offset: 0x28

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
		public 丆业一丝丟一丕丝丘(int <>1__state) { }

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

	public struct 万丈丙丈一丟丂上东
	{
		internal 且业万世专丟世业丁 丘丄且丌丁丐丝丂丅; //Field offset: 0x0
		internal string 丆万七世丈丕丏世丒; //Field offset: 0x8
		internal int 丁专丝丆丈丒丁丒丐; //Field offset: 0x10

		internal 万丈丙丈一丟丂上东(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅, string 丆万七世丈丕丏世丒, int 丁专丝丆丈丒丁丒丐) { }

	}

	[CompilerGenerated]
	private sealed class 丈丅丝下下丏一一丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds weapon; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丈丅丝下下丏一一丙(int <>1__state) { }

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
	private sealed class 丈丕世丗不丛丙东丕 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string trailName; //Field offset: 0x28
		public string <>3__trailName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<专丒丂丝业丅丐丝丟> <request>5__2; //Field offset: 0x40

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
		public 丈丕世丗不丛丙东丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丈业丈丏丐丈丑与丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public WeaponContainer weaponContainer; //Field offset: 0x28
		public bool isUltimateNow; //Field offset: 0x30
		private int <seriesGunFlashIdx>5__2; //Field offset: 0x34
		private WeaponSounds <_curWeaponSounds>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x40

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
		public 丈业丈丏丐丈丑与丈(int <>1__state) { }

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
	private sealed class 三万丙丁且丝三丌丄 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private string weaponName; //Field offset: 0x30
		public string <>3__weaponName; //Field offset: 0x38
		private Int32[] modulesTypes; //Field offset: 0x40
		public Int32[] <>3__modulesTypes; //Field offset: 0x48
		private Single[] modulesModifiers; //Field offset: 0x50
		public Single[] <>3__modulesModifiers; //Field offset: 0x58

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
		public 三万丙丁且丝三丌丄(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 三东东专丄丂丞东丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 三东东专丄丂丞东丞(int <>1__state) { }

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
	private sealed class 上丁东万丄下丐丛丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 上丁东万丄下丐丛丏(int <>1__state) { }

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

	public struct 上世上专丄丛三丕丛
	{
		internal string 三上上丒东丘丝一丅; //Field offset: 0x0
		internal float 与丒丘一丌不万万丘; //Field offset: 0x8
		internal int 业丈丝丞下丄丏上不; //Field offset: 0xC
		internal int 丝丑丞下丅世丞丛不; //Field offset: 0x10
		internal bool 丂丂不丈世万丗三专; //Field offset: 0x14
		internal Texture 且丁丈丆丛丞世不丟; //Field offset: 0x18
		internal string 丁不丛业丏丄丗且东; //Field offset: 0x20
		internal string 丘不丅与丆丟三丟丘; //Field offset: 0x28
		internal string 丆丙丂业与丆丞丏丑; //Field offset: 0x30

	}

	[CompilerGenerated]
	private sealed class 上业世专不七丁丟丛 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string gliderName; //Field offset: 0x28
		public string <>3__gliderName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<专丒丂丝业丅丐丝丟> <request>5__2; //Field offset: 0x40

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
		public 上业世专不七丁丟丛(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 下丑丙下丒丂丈丟丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <delay>5__2; //Field offset: 0x28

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
		public 下丑丙下丒丂丈丟丕(int <>1__state) { }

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

	public struct 下且丄丂丂丂专丟三
	{
		internal 丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅; //Field offset: 0x0
		internal float 下上与世业丕万且丗; //Field offset: 0x4
		internal Player_move_c 丂且一丙丅丄丆丕下; //Field offset: 0x8
		internal EffectAdditionalOptions 下业丌专丅丈丄丂七; //Field offset: 0x10

		internal 下且丄丂丂丂专丟三(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, float 与丒丘一丌不万万丘, int 丂且一丙丅丄丆丕下 = -1, EffectAdditionalOptions 与丞万丏万丝丟丟丙 = null) { }

		internal 下且丄丂丂丂专丟三 丟丂丁三一丟丌丁丙(float 与丒丘一丌不万万丘) { }

		internal 下且丄丂丂丂专丟三 丟丂丁三一丟丌丁丙(float 与丒丘一丌不万万丘, int 丂且一丙丅丄丆丕下) { }

	}

	[CompilerGenerated]
	private sealed class 下且业世不丌丂丈丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Vector3 dropPosition; //Field offset: 0x24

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
		public 下且业世不丌丂丈丘(int <>1__state) { }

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
	private sealed class 下世上丅不丙丁丄丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 下世上丅不丙丁丄丌(int <>1__state) { }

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
	private sealed class 丌丑丅不下丆丁丙丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private WeaponSounds <weapon>5__2; //Field offset: 0x28
		private int <time>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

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
		public 丌丑丅不下丆丁丙丐(int <>1__state) { }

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
	private sealed class 丌业不丐丁丘丅丏一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float t; //Field offset: 0x28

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
		public 丌业不丐丁丘丅丏一(int <>1__state) { }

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

	public enum 丌丟丏丌世丆与且丌 : int
	{
		None = 0,
		Health = 1,
		Armor = 2,
		Injured = 3,
		Mech = 4,
	}

	[CompilerGenerated]
	private sealed class 不与丛丕丄七丞丗与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject currentObject; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 不与丛丕丄七丞丗与(int <>1__state) { }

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
	private sealed class 不丑东丙丈世丌业丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 不丑东丙丈世丌业丛(int <>1__state) { }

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

	public struct 不业万丐上丆丝丆且
	{
		internal string 上丅丂丛丑不七丛丌; //Field offset: 0x0
		internal int 丒丏万不丌丒丗丝不; //Field offset: 0x8
		internal string 丁不丄上下丏丑丞丕; //Field offset: 0x10
		internal string 三丝业丏丝丟且专业; //Field offset: 0x18
		internal int 丁丕丛七丟丒不丑丐; //Field offset: 0x20
		internal string 七丗不下丒七七业丐; //Field offset: 0x28
		internal Color 丆丞丏丟丌与下丕丑; //Field offset: 0x30

		internal 不业万丐上丆丝丆且(string 上丅丂丛丑不七丛丌, int 丆专下东三世丝丞且, string 丁不丄上下丏丑丞丕, string 三丝业丏丝丟且专业, int 且三不丑丒丑丈不三, string 七丗不下丒七七业丐, Color 丆丞丏丟丌与下丕丑) { }

	}

	[CompilerGenerated]
	private sealed class 不丝上不丕专丅三丌 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 不丝上不丕专丅三丌(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 与一丈丌且丗丙丘丘
	{
		public bool survivalDeathInMutation; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 与一丈丌且丗丙丘丘() { }

		internal void 丙东丄丌业业业万丒() { }

	}

	[CompilerGenerated]
	private sealed class 与下不丝丙丛丂万世
	{
		public ItemRecord record; //Field offset: 0x10

		public 与下不丝丙丛丂万世() { }

		internal bool 三丟丐丝丝且丒一七(丁不上丒丝丏东丈丅 x) { }

	}

	[CompilerGenerated]
	private sealed class 与丐丗丆丆专丛丐上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <lerpTime>5__2; //Field offset: 0x28
		private float <currentTime>5__3; //Field offset: 0x2C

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
		public 与丐丗丆丆专丛丐上(int <>1__state) { }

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
	private sealed class 与丙丛下丆丒丆丅丐 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private 与下不丝丙丛丂万世 <>8__1; //Field offset: 0x30
		private float <armRaceChangeWeaponTime>5__2; //Field offset: 0x38
		private float <armRaceWaitTime>5__3; //Field offset: 0x3C
		private string <prefabPath>5__4; //Field offset: 0x40
		private 丘业丘丗丈丑一一丁 <weaponRequest>5__5; //Field offset: 0x48
		private float <weaponUpSpeed>5__6; //Field offset: 0x50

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
		public 与丙丛下丆丒丆丅丐(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丏一东丒丄丌丘丒丒 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private WeaponSounds weapon; //Field offset: 0x30
		public WeaponSounds <>3__weapon; //Field offset: 0x38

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
		public 丏一东丒丄丌丘丒丒(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丏专丙丕丛丄下上专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public string weaponName; //Field offset: 0x28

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
		public 丏专丙丕丛丄下上专(int <>1__state) { }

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
	private sealed class 丏丞上专丈上丟丂丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丏丞上专丈上丟丂丄(int <>1__state) { }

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
	private sealed class 丐丁丙丒专丈丘东专 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丐丁丙丒专丈丘东专(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丐三七丏丗东丕东丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丐三七丏丗东丕东丂(int <>1__state) { }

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
	private sealed class 丐不业丌丌丐业不丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丐不业丌丌丐业不丌(int <>1__state) { }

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
	private sealed class 丑万丆万丑丐七下上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float standartFov; //Field offset: 0x28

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
		public 丑万丆万丑丐七下上(int <>1__state) { }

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
	private sealed class 丑丈专丞丌丞世丑丒 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丑丈专丞丌丞世丑丒(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丑丘业一丁一丏专丕 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float _delay; //Field offset: 0x24
		public float <>3___delay; //Field offset: 0x28
		private Vector3 _origin; //Field offset: 0x2C
		public Vector3 <>3___origin; //Field offset: 0x38
		private Vector3 _direction; //Field offset: 0x44
		public Vector3 <>3___direction; //Field offset: 0x50
		private string _railName; //Field offset: 0x60
		public string <>3___railName; //Field offset: 0x68
		private float _len; //Field offset: 0x70
		public float <>3___len; //Field offset: 0x74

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
		public 丑丘业一丁一丏专丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丑丙丑丌丕丝丄丌专 : int
	{
		Health = 0,
		Armor = 1,
	}

	[CompilerGenerated]
	private sealed class 丑东东丞丒丄丈万丂
	{
		public 不上丗丞七丟丛万丄 effect; //Field offset: 0x10

		public 丑东东丞丒丄丈万丂() { }

		internal bool 七丗丟丘丘东丅丒丏(EffectSound x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丟不丟丗丟丒丄丒 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private bool enable; //Field offset: 0x30
		public bool <>3__enable; //Field offset: 0x31
		private bool withEffect; //Field offset: 0x32
		public bool <>3__withEffect; //Field offset: 0x33
		private bool <xrayActive>5__2; //Field offset: 0x34
		private Vector3 <destWeaponPosition>5__3; //Field offset: 0x38
		private float <changeFovSpeed>5__4; //Field offset: 0x44
		private float <zoomSpeed>5__5; //Field offset: 0x48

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
		public 丑丟不丟丗丟丒丄丒(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public struct 丒丁丌丐丄丑丈业下
	{
		internal List<RaycastHit> 丞丛丙万丛万三丟专; //Field offset: 0x0
		internal bool 一丘七丏丝七业丙不; //Field offset: 0x8
		internal float 世一丘丙丌丘丁与与; //Field offset: 0xC
		internal Ray 业业三丏丕丁丒丟上; //Field offset: 0x10
		internal Vector3 丛丞专丘三丄丑丗丑; //Field offset: 0x28

	}

	[CompilerGenerated]
	private sealed class 丒丁丒丅丐万与丂丆 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丒丁丒丅丐万与丂丆(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丒丅丝丂丅丆与不七 : int
	{
		None = 0,
		Health = 1,
		Injured = 2,
		Mech = 3,
	}

	[CompilerGenerated]
	private sealed class 丒丝丝丕丙一丂上丘 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30
		private Rocket _rocket; //Field offset: 0x38
		public Rocket <>3___rocket; //Field offset: 0x40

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
		public 丒丝丝丕丙一丂上丘(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 专丗丆东东专丛专一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 专丗丆东东专丛专一(int <>1__state) { }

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
	private sealed class 专丞与不丑且东业丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丒丏三七业丈上丗丒 activeEffectType; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private PlayerEffectSettings <settings>5__2; //Field offset: 0x30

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
		public 专丞与不丑且东业丞(int <>1__state) { }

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
	private sealed class 丗丄七东丘与世丛专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool showUncharge; //Field offset: 0x28
		public float unchargeDelay; //Field offset: 0x2C
		public float chargeVal; //Field offset: 0x30
		public float delay; //Field offset: 0x34
		private float <delayTimer>5__2; //Field offset: 0x38
		private float <chargedValue>5__3; //Field offset: 0x3C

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
		public 丗丄七东丘与世丛专(int <>1__state) { }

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
	private sealed class 丗丟丙丟万丅丕丐业
	{
		public bool active; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18
		public Color xrayColor; //Field offset: 0x20

		public 丗丟丙丟万丅丕丐业() { }

		internal void 七丘下世世与东丏业(Material m) { }

		internal void 丅丅一丄丈且丅丗丞(Material m) { }

		internal void 下丝丏丕丄丁丟三万(Material m) { }

		internal void 丛三七丒丐且丕丈丆(Material m) { }

		internal void 东丗专丁东世丗业七(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 且丂丕丞丅丁丐丛丈 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private WeaponSounds weapon; //Field offset: 0x28
		public WeaponSounds <>3__weapon; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private int <punchesCount>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x44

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
		public 且丂丕丞丅丁丐丛丈(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 且丑丂世下丏丅业丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float <endWaitTime>5__2; //Field offset: 0x30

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
		public 且丑丂世下丏丅业丞(int <>1__state) { }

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
	private sealed class 且且丆丙丙丛丛东丛
	{
		public Texture damageTexture; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 且且丆丙丙丛丛东丛() { }

		internal void 丄且丕丛丁上下三上(Material m) { }

		internal void 万三三丁与丐丈丛丐(Material m) { }

		internal void 上丙上丂丛丆一丘丟(Material m) { }

		internal void 与世丌丆丂专业东丕(Material m) { }

		internal void 丞东下三丌与万丟丞(Material m) { }

	}

	public enum 且业万世专丟世业丁 : int
	{
		reflector = 0,
		mech = 1,
		invisible = 2,
		jetpack = 3,
		demon = 4,
		disabler = 5,
		drumSupport = 6,
		petAdrenaline = 7,
		protectionAmulet = 8,
		samurai = 9,
		distanceDmgImmunity = 10,
		turtleShell = 11,
		explosionImmunity = 12,
		xRay = 13,
		stasisImplant = 14,
		superMagnet = 15,
		rocketMech = 16,
		denied = 17,
		monsterHunterMech = 18,
		walkBoost = 19,
		royalGua = 20,
		partyBoosterMech = 21,
	}

	public enum 且业丏与七丘东丝丞 : int
	{
		none = 0,
		himself = 1,
		headshot = 2,
		explosion = 3,
		zoomingshot = 4,
		flag = 5,
		grenade = 6,
		grenade_hell = 7,
		turret = 8,
		killTurret = 9,
		mech = 10,
		like = 11,
		poison = 12,
		reflector = 13,
		burning = 14,
		pet = 15,
		mob = 16,
		bleeding = 17,
		critical = 18,
		explosionBarrel = 19,
		fortObject = 20,
		headshotCritical = 21,
		zoneHit = 22,
		vehicle = 23,
		weapon = 24,
		gadgetDenied = 25,
		effectReflection = 26,
		effectReload = 27,
	}

	[CompilerGenerated]
	private sealed class 且业业丝丘丛丘丟丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 且业业丝丘丛丘丟丘(int <>1__state) { }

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
	private sealed class 丕七丛专丗万丛不专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private bool <checkPassed>5__2; //Field offset: 0x28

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
		public 丕七丛专丗万丛不专(int <>1__state) { }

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
	private sealed class 世下丅丂上丗业且丙 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28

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
		public 世下丅丂上丗业且丙(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 世丑与丙上丛丟丞不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public WeaponSounds wpnSounds; //Field offset: 0x28
		private float <timeMaxWaiting>5__2; //Field offset: 0x30
		private Animation <weaponAnim>5__3; //Field offset: 0x38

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
		public 世丑与丙上丛丟丞不(int <>1__state) { }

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

	public struct 世专东丗丙业丝丁丙
	{
		internal Vector3 三三丟丝丕丝上丕专; //Field offset: 0x0
		internal string 丄万上丆与丘且一丆; //Field offset: 0x10

	}

	public enum 世丝三丌丏丕丂丕丞 : int
	{
		Ammo = 0,
		Health = 1,
		Armor = 2,
		Grenade = 3,
	}

	[CompilerGenerated]
	private sealed class 世丟丈丕不丘丝万丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 世丟丈丕不丘丝万丕(int <>1__state) { }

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
	private sealed class 丘一丗万一东丘丕丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int rayNum; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private string <markerName>5__2; //Field offset: 0x30
		private ResourceRequest <request>5__3; //Field offset: 0x38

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
		public 丘一丗万一东丘丕丈(int <>1__state) { }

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
	private sealed class 丘七上丙丈万丐丁丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float timer; //Field offset: 0x28
		private float <normalizedTime>5__2; //Field offset: 0x2C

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
		public 丘七上丙丈万丐丁丂(int <>1__state) { }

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

	internal enum 丘丄七且丗且丞丄丝 : int
	{
		Default = 0,
		Red = 1,
		MarineOps = 2,
		Green = 3,
	}

	[CompilerGenerated]
	private sealed class 丘丅丂丆专丆丒与丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丘丅丂丆专丆丒与丄(int <>1__state) { }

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

	public struct 丘下三不丂东丐不世
	{
		internal 丒世丐丟丄且丝丙丛 七上下上丞东不三丛; //Field offset: 0x0
		internal float 丝丗下丄不一丗丐丏; //Field offset: 0x4
		internal float 丙东丌东与丏丄丐丆; //Field offset: 0x8
		internal int 丟下丁且丅七不世上; //Field offset: 0xC
		internal string 丄万上丆与丘且一丆; //Field offset: 0x10
		internal 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙; //Field offset: 0x18
		internal bool 丞丒下不且七东丂东; //Field offset: 0x1C

		internal 丘下三不丂东丐不世(丒世丐丟丄且丝丙丛 七上下上丞东不三丛, float 丁丙与下丒丈丁丕丛, float 丏丁丌业丒丅业丒丅, float 丙东丌东与丏丄丐丆, int 丟下丁且丅七不世上, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, bool 丞丒下不且七东丂东) { }

		internal 丘下三不丂东丐不世(float 丏丁丌业丒丅业丒丅, WeaponContainer 丙七丕丂丘丈丕丆丟) { }

		internal 丘下三不丂东丐不世(float 丏丁丌业丒丅业丒丅, WeaponSounds 世世丈下丆丟丆业下) { }

		internal 丘下三不丂东丐不世(float 丏丁丌业丒丅业丒丅, WeaponInfoForPoison 世世丈下丆丟丆业下) { }

	}

	[CompilerGenerated]
	private sealed class 丘与且丗三丑丝下上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public int iconIndex; //Field offset: 0x28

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
		public 丘与且丗三丑丝下上(int <>1__state) { }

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
	private sealed class 丘丏丐一丅且东丐万 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float cooldown; //Field offset: 0x30
		public float <>3__cooldown; //Field offset: 0x34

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
		public 丘丏丐一丅且东丐万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丘丐万丏丞东世丂丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool poison; //Field offset: 0x28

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
		public 丘丐万丏丞东世丂丞(int <>1__state) { }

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

	public enum 丘业不丗丗丙且丂丄 : int
	{
		XRay = 0,
		IRay = 1,
	}

	[CompilerGenerated]
	private sealed class 丙丆丏丈丝丙下专三 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丙丆丏丈丝丙下专三(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丙下丟丁丞丅丅丗丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c targetPlayer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		public float timeToMark; //Field offset: 0x30
		private float <normalizedTime>5__2; //Field offset: 0x34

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
		public 丙下丟丁丞丅丅丗丟(int <>1__state) { }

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

	private class 丙丏丑丁丂丘丁东丒
	{
		internal 东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆; //Field offset: 0x10
		private int 一丒且东丝七丝上东; //Field offset: 0x18
		internal float 丘丈丌世业丆下丗业; //Field offset: 0x1C
		internal 丘下三不丂东丐不世 丝丛业丅丄且丏丑丏; //Field offset: 0x20
		internal bool 丝丆丟丝丞且上万丄; //Field offset: 0x40

		internal int 世丒丌万丙丝丒三丝
		{
			internal get { } //Length: 4
			internal set { } //Length: 11
		}

		internal 丙丏丑丁丂丘丁东丒(东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆, 丘下三不丂东丐不世 丒丑专丂业丏下丏丂) { }

		internal void 丒丈世丑丙上下东丑(丘下三不丂东丐不世 丒丑专丂业丏下丏丂) { }

		internal void 丘丟丑东上一丘丆丗(int 丞丟丟上七丗不下丐) { }

		internal int 丝丙不丌上丄丈丂丝() { }

	}

	[CompilerGenerated]
	private sealed class 丙丑丟三上万丕丙丗 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private WeaponSounds hand; //Field offset: 0x30
		public WeaponSounds <>3__hand; //Field offset: 0x38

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
		public 丙丑丟三上万丕丙丗(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丙专世丕且与丞三丟
	{
		public string weaponName; //Field offset: 0x10

		public 丙专世丕且与丞三丟() { }

		internal bool 七不丐不丙且丁业丙(丁不上丒丝丏东丈丅 x) { }

	}

	[CompilerGenerated]
	private sealed class 丙且丙丈丛丏且丌与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 丘业丘丗丈丑一一丁 <request>5__2; //Field offset: 0x28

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
		public 丙且丙丈丛丏且丌与(int <>1__state) { }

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
	private sealed class 业丕与丄东丂世丁丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		public string name; //Field offset: 0x30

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
		public 业丕与丄东丂世丁丟(int <>1__state) { }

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
	private sealed class 丛丄万专丈不丝丏丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丛丄万专丈不丝丏丁(int <>1__state) { }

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

	public enum 丛丆丝业丆丒不七丒 : int
	{
		Equip = 0,
		Regeneration = 1,
		Bonus = 2,
		InjuryHeal = 3,
		Weapon = 4,
	}

	[CompilerGenerated]
	private sealed class 丛丞丐且与丅丗丞且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丛丞丐且与丅丗丞且(int <>1__state) { }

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
	private sealed class 东丑丟下丙世专丟丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 丘业丘丗丈丑一一丁 <request>5__2; //Field offset: 0x28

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
		public 东丑丟下丙世专丟丁(int <>1__state) { }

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
	private sealed class 东世下东丘三万三丙 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28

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
		public 东世下东丘三万三丙(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丝上世丄丆丕丗下丒 : int
	{
		None = 0,
		DefaultType = 1,
		AltType = 2,
	}

	private enum 丝丌一丆且丆丟丝丂 : int
	{
		None = -1,
		NotActivated = 0,
		WaitingForAttack = 1,
		Attacking = 2,
	}

	[CompilerGenerated]
	private sealed class 丝东丏东丆一丂七万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float fireFlashTime; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丝东丏东丆一丂七万(int <>1__state) { }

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
	private sealed class 丝东东丅丗专丁丏专
	{
		public ItemRecord rec; //Field offset: 0x10

		public 丝东东丅丗专丁丏专() { }

		internal bool 丛丝不丙丕三丙丞丅(丁不上丒丝丏东丈丅 w) { }

	}

	[CompilerGenerated]
	private struct 丞丙世且丘东一与丗
	{
		public 丁不上丒丝丏东丈丅 weapon; //Field offset: 0x0
		public ItemRecord itemRecord; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丟丏一一丐丟丌丑丞 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string avatarName; //Field offset: 0x28
		public string <>3__avatarName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<专丒丂丝业丅丐丝丟> <request>5__2; //Field offset: 0x40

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
		public 丟丏一一丐丟丌丑丞(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public struct 丟丏丝与丘七七丟丕
	{
		internal string 丑丙丈世丂丑丞丕七; //Field offset: 0x0
		internal string 丏丑丌下丗丟世专丕; //Field offset: 0x8

	}

	private const float 丟一丈丛且丒丏不三; //Field offset: 0x0
	private const float 世专丞专丆七丐丛丛; //Field offset: 0x0
	private const float 丗业丕丁丂丞万丁丐; //Field offset: 0x0
	private const float 丂丘丆一业业丒丌丝; //Field offset: 0x0
	internal const int 丕丆丝专一万丄东丟; //Field offset: 0x0
	private const string 丛一丟下丄丝丛丁丈; //Field offset: 0x0
	private static int 丝丙专万丆丆丐世与; //Field offset: 0x0
	private const string 上上七丂东下专一下; //Field offset: 0x0
	private const string 丟丅丑丕丈丝三丘丅; //Field offset: 0x0
	private const string 丏丂丂专丕业一丂三; //Field offset: 0x0
	private const float 万下丗不丛丌丝丅丆; //Field offset: 0x0
	private const float 丕东丒丞丌丌丛丝七; //Field offset: 0x0
	internal const int 丆业丛丈丟丁丄不七; //Field offset: 0x0
	private const float 丑世丝丘下丘丈且丑; //Field offset: 0x0
	private const string 七专专丒丂且不丕丂; //Field offset: 0x0
	private const float 丌三丒东丞专丁丕一; //Field offset: 0x0
	private const string 下丐三万下丌丏七丆; //Field offset: 0x0
	private const float 与一丛丆东丏丟丛下; //Field offset: 0x0
	internal const int 丑丛丙丏丟世丟世三; //Field offset: 0x0
	private const byte 与丟丝三不丟丞丘丙; //Field offset: 0x0
	private static int 丌业与上丂世丞专丞; //Field offset: 0x4
	[CompilerGenerated]
	private static Action<PetInfo> 丙丄且丘专丌丏丑丁; //Field offset: 0x8
	internal static float 丛丘下丌丘丄丑丂丁; //Field offset: 0x10
	private static readonly string 与丐与世不丑东专丁; //Field offset: 0x18
	private static readonly string 丄丅一下东与丐业丄; //Field offset: 0x20
	private static readonly string 东丗丆丆下三万丝一; //Field offset: 0x28
	private static readonly string 丟三丈不专业丕丕三; //Field offset: 0x30
	private static readonly string 世且丙丑万丅丐丛专; //Field offset: 0x38
	private static readonly string 丟丙丒且与下丝丕丈; //Field offset: 0x40
	private static readonly string 丙万丗丂三丟且丅万; //Field offset: 0x48
	private static readonly string 丄丅七丗丕下丈丘专; //Field offset: 0x50
	private static readonly string 丕与丑丅不丒丞丈一; //Field offset: 0x58
	private static readonly string 丆丘万丘丂三专且丟; //Field offset: 0x60
	private static readonly string 丗世丟丅丐丂丏且丛; //Field offset: 0x68
	private static readonly string 丁丐丂丒万丄东三丅; //Field offset: 0x70
	private static readonly string 丞专丗丘丆丘丄丗丈; //Field offset: 0x78
	private static readonly string 丝业丌丌东丟上三丌; //Field offset: 0x80
	private static readonly string 三万丁七丗丞且专万; //Field offset: 0x88
	private static readonly string 与七东丈丏上业上不; //Field offset: 0x90
	private static readonly string 丛丝东丟世下丆丅丅; //Field offset: 0x98
	private static readonly string 世丏丂丏丙丒丆丒下; //Field offset: 0xA0
	private static readonly string 专万且且丑丒下丅丂; //Field offset: 0xA8
	private static readonly string 丟丆与丛专丅丕业丛; //Field offset: 0xB0
	private static readonly string 专丟丄业东丙下下业; //Field offset: 0xB8
	private static readonly string 丏业丙东丞与一七丏; //Field offset: 0xC0
	private static readonly string 丌丝下丛东下万世丞; //Field offset: 0xC8
	private static readonly string 丒丄不丂丛丈专丗丙; //Field offset: 0xD0
	private static readonly string 丁丏丟一七业丛与丈; //Field offset: 0xD8
	private static readonly string 丌上丟丅一与丛不专; //Field offset: 0xE0
	private static readonly string 与业丐丙丗丂丌丐丏; //Field offset: 0xE8
	private static readonly string 七世万世三丕丐东丄; //Field offset: 0xF0
	private static readonly string 丗专丑世上三丌丑三; //Field offset: 0xF8
	private static readonly string 丞丕丌东丈丝丁一丝; //Field offset: 0x100
	private static readonly string 世丌七不丌与上东三; //Field offset: 0x108
	private static KeyValuePair<Int32, String> 丂丆东与丒与丛三与; //Field offset: 0x110
	private static readonly StringBuilder 丝丛七世下丞丏丅与; //Field offset: 0x120
	private static bool 东且丈下丏丁丛丙丐; //Field offset: 0x128
	private static string 丝万丑丘不丙丒东与; //Field offset: 0x130
	private static string 一上七丝丞丂丁丄东; //Field offset: 0x138
	private static string 丟东丈丈专丕丗丝丞; //Field offset: 0x140
	private static Shader 且丌丆丘丞且丈丝上; //Field offset: 0x148
	internal static readonly Vector3 丞丞三丅七丑丅下丈; //Field offset: 0x150
	internal static readonly Vector3 丝丗不三下下上丟丝; //Field offset: 0x15C
	[CompilerGenerated]
	private static bool <丒丕三丅丐丐一丒七>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private static bool <东丂业丕且丐且丆丘>k__BackingField; //Field offset: 0x169
	[CompilerGenerated]
	private static Action 上丞丑丐丈专业丙丞; //Field offset: 0x170
	[CompilerGenerated]
	private static Action<Single> 东万丕专丐丅丈与东; //Field offset: 0x178
	[CompilerGenerated]
	private static Action<Player_move_c> 丟业丘业上丑与与丟; //Field offset: 0x180
	[CompilerGenerated]
	private static Action 丌不丈丏丅丂业不丝; //Field offset: 0x188
	internal static string 丟下万世业丄丅丞丈; //Field offset: 0x190
	private static readonly int 丗丘丟丒丞丙丏上三; //Field offset: 0x198
	[CompilerGenerated]
	private static Action<Player_move_c> 丕与不丞丆丞业丝东; //Field offset: 0x1A0
	private static readonly Predicate<丘丞专且世丁且上三> 丁丛丞丁丌丈丑专世; //Field offset: 0x1A8
	private static readonly ProfilerMarker 丛丈丈万丁丏业丄丏; //Field offset: 0x1B0
	private static bool 丏万丙丞丆丘专一业; //Field offset: 0x1B8
	[CompilerGenerated]
	private static Action<丟丏丝与丘七七丟丕> 丄丞丗丞与丞丞与丆; //Field offset: 0x1C0
	internal static float 丟专丈丌丙丐丙丘丄; //Field offset: 0x1C8
	internal static float 下丅万不丘丒丑丒丈; //Field offset: 0x1CC
	[CompilerGenerated]
	private static Action 世七丐丙下丘丂七上; //Field offset: 0x1D0
	internal static 丁丕三丟业丟七专不 七丂专东丛丘三下丆; //Field offset: 0x1D8
	internal static 丁丕三丟业丟七专不 丕不丕丈且丂专一万; //Field offset: 0x1E0
	internal static 丁丕三丟业丟七专不 丞业丌丈丈丂下丝丏; //Field offset: 0x1E8
	[CompilerGenerated]
	private static Action 七丞丟万下丒丄丁丞; //Field offset: 0x1F0
	[CompilerGenerated]
	private static Action<Int32> 丛下丑专丒丈东丙丈; //Field offset: 0x1F8
	internal static Dictionary<String, Single> 丗丗丟业世丘丑丄上; //Field offset: 0x200
	internal static Dictionary<String, Single> 丏丘上丞丁下世丈丗; //Field offset: 0x208
	[CompilerGenerated]
	private static Action<Boolean> 丈丂丅丌丟万业专上; //Field offset: 0x210
	private static float 丒丞丑丑一且丐下万; //Field offset: 0x218
	private static float 丟丛丛七与三下三丕; //Field offset: 0x21C
	private static float 丅上下万三丐丕与丛; //Field offset: 0x220
	private static float 丁丈丏丛丅丛世下丘; //Field offset: 0x224
	public static float detectAimRayLength; //Field offset: 0x228
	private static List<东与一丈丄丅丒丟丁> 世丆丕丆不不世三丝; //Field offset: 0x230
	private static string 下专上万丂与丟丐丏; //Field offset: 0x238
	private static string 一东丂丞丗丏丄下业; //Field offset: 0x240
	internal static string 万丑丑与丆上丈上三; //Field offset: 0x248
	internal static string 下丆丄三丛丝东不不; //Field offset: 0x250
	internal static string 丕丗丐且不业丛丏丌; //Field offset: 0x258
	private static string 七丏丈丕丐丝丛丞丗; //Field offset: 0x260
	private static string 世世上丙丞业丄丟丙; //Field offset: 0x268
	private 世丄丂三东丂丄丘专 丁不丞丐不丕七丅下; //Field offset: 0x30
	[SerializeField]
	internal bool useNewWeaponSystem; //Field offset: 0x38
	private 业丙丗丐丕丌不三丐 丕世不丆与丙世丒一; //Field offset: 0x40
	private 丈丆丆丘丆业一丐不 丂丐丘丝东丌一丗三; //Field offset: 0x48
	internal GameObject 不丏三且丈丂三上丛; //Field offset: 0x50
	internal float 业丐丄上丑丑丑丂丄; //Field offset: 0x58
	internal string 丗万丌丙丂丄业不上; //Field offset: 0x60
	[CompilerGenerated]
	private GliderSettings <丝丆七与丌下与专丘>k__BackingField; //Field offset: 0x68
	internal string 丐下东下东丏丛丏与; //Field offset: 0x70
	private string 丞丈丂丟万丆世业一; //Field offset: 0x78
	private RoyaleAvatar 丐世丝丅丗专世丗丒; //Field offset: 0x80
	public List<GameObject> currentRoyaleAvatarBackElements; //Field offset: 0x88
	private bool 丕丑丅不不丕丆丅丆; //Field offset: 0x90
	internal GameObject 丟三丑不丕专上且丆; //Field offset: 0x98
	internal bool 不上丗且丒丒七业丛; //Field offset: 0xA0
	internal GameObject 与且丐丑丂下丂与业; //Field offset: 0xA8
	private float 三丂丕且丈丒丅丏上; //Field offset: 0xB0
	private float 万丐且丑丌且且丏专; //Field offset: 0xB4
	private Mesh 世世丌丟七丞下且丌; //Field offset: 0xB8
	private Mesh 丈丞上专三上丁下丂; //Field offset: 0xC0
	private Mesh 丏七上不丗丈丒业丁; //Field offset: 0xC8
	private Transform[] 万丏世丐丞三丝丟万; //Field offset: 0xD0
	private Transform[] 丟万一一丐丞丕丕丐; //Field offset: 0xD8
	private Transform[] 不丘丂丟一东万丆丅; //Field offset: 0xE0
	[SerializeField]
	private SkinnedMeshRenderer defaultArmsMeshRenderer; //Field offset: 0xE8
	private Coroutine 东东下丄丌七与七业; //Field offset: 0xF0
	private Coroutine 丐丏专丙丒丞专丌丁; //Field offset: 0xF8
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x100
	private bool 且万丘丌万丄丁丙丌; //Field offset: 0x108
	private Coroutine 三丝丆丘东丈丄万丕; //Field offset: 0x110
	private bool 丂世丗丂上丘丑万丂; //Field offset: 0x118
	private Transform 世丙下不七丂丙丁丕; //Field offset: 0x120
	private Coroutine 丛丅丘七丝三丕专且; //Field offset: 0x128
	private KeyValuePair<Int32, String> 世与丈丘且丏不且丁; //Field offset: 0x130
	private int 业丒一丁不丐三丌丅; //Field offset: 0x140
	private readonly Dictionary<String, Int32> 丛丏上丄丕丟丂丏三; //Field offset: 0x148
	private readonly Dictionary<String, Int32> 丂上丂丞专丑丟下业; //Field offset: 0x150
	[CompilerGenerated]
	private int <万丐丝丅丁丌下业专>k__BackingField; //Field offset: 0x158
	private Dictionary<String, PlayerMechBody> 丘丗丄上七业丙丝丂; //Field offset: 0x160
	public EmojiChat battleEmojiHolder; //Field offset: 0x168
	private readonly Vector3 七专丛丆与丗七丏业; //Field offset: 0x170
	private readonly Vector3 万丟专且丞七且七七; //Field offset: 0x17C
	public BoxCollider headCollider; //Field offset: 0x188
	public Transform headColliderPivot; //Field offset: 0x190
	public AudioClip healthUpSounds; //Field offset: 0x198
	public AudioClip ammoUpSound; //Field offset: 0x1A0
	[SerializeField]
	private GameObject[] royalePlayerBodyObjects; //Field offset: 0x1A8
	public Collider _aimCollider; //Field offset: 0x1B0
	public Collider _bodyAimCollider; //Field offset: 0x1B8
	public Collider _headAimCollider; //Field offset: 0x1C0
	internal 不三东丕丕丂丆丛丌 丈东下不丈丈专业丈; //Field offset: 0x1C8
	public PlayerArrowToPortalController playerArrowToPortalController; //Field offset: 0x1D0
	public GameObject armorPoint; //Field offset: 0x1D8
	public CameraFacingBilloard arrowToPortalPoint; //Field offset: 0x1E0
	[SerializeField]
	private OutlineEffectComponent enemyOutlineEffect; //Field offset: 0x1E8
	[SerializeField]
	private OutlineEffectComponent allyOutlineEffect; //Field offset: 0x1F0
	[SerializeField]
	private CharacterDepthPrepassComponent outlineDepthPrepass; //Field offset: 0x1F8
	[SerializeField]
	private bool alwaysShowAllyOutline; //Field offset: 0x200
	[SerializeField]
	private CameraFacingBilloard enemyBacklight; //Field offset: 0x208
	[SerializeField]
	private CameraFacingBilloard allyBaclight; //Field offset: 0x210
	private readonly List<Renderer> 丑丙世丄且丞丆不丒; //Field offset: 0x218
	private readonly HashSet<Renderer> 丗丂丗丟一丐丝丄丙; //Field offset: 0x220
	private float 世丐丝丗丝万丟丑业; //Field offset: 0x228
	private float 丄丗丘三万七不丙丏; //Field offset: 0x22C
	private bool 三三丗丝丕丕丄丝丌; //Field offset: 0x230
	private bool 丈万丆丁丁丏丅一丙; //Field offset: 0x231
	private bool 丗丐下丄业万七丟专; //Field offset: 0x232
	private bool 下七三丛且七七丄下; //Field offset: 0x233
	private Color 与丕万世下丒丌下丛; //Field offset: 0x234
	private Color 丛丄万丈一下丛丘丆; //Field offset: 0x244
	public GameObject blackMark; //Field offset: 0x258
	public CapsuleCollider bodyCollayder; //Field offset: 0x260
	public ParticleBonuse[] bonusesParticles; //Field offset: 0x268
	public GameObject bootsPoint; //Field offset: 0x270
	public GameObject bulletPrefab; //Field offset: 0x278
	public GameObject bulletPrefabFor252; //Field offset: 0x280
	public GameObject bulletPrefabRed; //Field offset: 0x288
	public GameObject capesPoint; //Field offset: 0x290
	public AudioClip ChangeGrenadeClip; //Field offset: 0x298
	public AudioClip ChangeWeaponClip; //Field offset: 0x2A0
	public AudioClip ChangeWeaponClip_Backup; //Field offset: 0x2A8
	public AudioClip ChangeWeaponClip_Primary; //Field offset: 0x2B0
	public AudioClip ChangeWeaponClip_Melee; //Field offset: 0x2B8
	public AudioClip ChangeWeaponClip_Special; //Field offset: 0x2C0
	public AudioClip ChangeWeaponClip_Sniper; //Field offset: 0x2C8
	public AudioClip ChangeWeaponClip_Heavy; //Field offset: 0x2D0
	public GameObject chatViewer; //Field offset: 0x2D8
	public AudioClip clickShop; //Field offset: 0x2E0
	public AudioClip damageArmorPlayerSound; //Field offset: 0x2E8
	public AudioClip damageBattleRoyalZoneSound; //Field offset: 0x2F0
	public AudioClip damagePlayerSound; //Field offset: 0x2F8
	public AudioClip deadPlayerSound; //Field offset: 0x300
	public ColliderCollisions dronePoint; //Field offset: 0x308
	public GameObject exoskeletonPoint; //Field offset: 0x310
	public AudioClip fallPlayerSound; //Field offset: 0x318
	public AudioClip flagCaptureClip; //Field offset: 0x320
	public AudioClip flagGetClip; //Field offset: 0x328
	public AudioClip flagLostClip; //Field offset: 0x330
	public GameObject flagPoint; //Field offset: 0x338
	public AudioClip flagPointClip; //Field offset: 0x340
	public AudioClip flagScoreEnemyClip; //Field offset: 0x348
	public AudioClip flagScoreMyCommandClip; //Field offset: 0x350
	public GameObject fpsPlayerBody; //Field offset: 0x358
	public AudioClip getWeaponBonusSound; //Field offset: 0x360
	public Camera gunCamera; //Field offset: 0x368
	public GameObject hatsPoint; //Field offset: 0x370
	public GameObject headShotParticle; //Field offset: 0x378
	public AudioClip headShotSound; //Field offset: 0x380
	public GameObject healthParticle; //Field offset: 0x388
	public Texture hitTexture; //Field offset: 0x390
	public AudioClip invisibleActivSound; //Field offset: 0x398
	public AudioClip invisibleDeactivSound; //Field offset: 0x3A0
	public AudioClip jetpackActivSound; //Field offset: 0x3A8
	public GameObject jetPackSound; //Field offset: 0x3B0
	public 万丄三业七丛丂专且 WeaponShieldEffect; //Field offset: 0x3B8
	public GameObject likePrefab; //Field offset: 0x3C0
	public GameObject teammateDamageBuffParticles; //Field offset: 0x3C8
	private bool 丟七丂业且东万且丕; //Field offset: 0x3D0
	public PlayerConsumables consumables; //Field offset: 0x3D8
	internal string 丑三丛丏世一丐七丙; //Field offset: 0x3E0
	private GameObject 丝业与与丗丄丕世下; //Field offset: 0x3E8
	[CompilerGenerated]
	private GameObject <三丅三下丁丗且丈业>k__BackingField; //Field offset: 0x3F0
	private Coroutine 丌东丘丄丛三丆丅丗; //Field offset: 0x3F8
	public bool isHideInHideFromMonster; //Field offset: 0x400
	private TimedVisualEffect 丈丑丁丕三不下丁与; //Field offset: 0x408
	private ParticleSystem[] 丝丘丟丗丁丅丏丙丄; //Field offset: 0x410
	private List<ParticleSystem[]> 丁丘丅不丙丙丗丑三; //Field offset: 0x418
	private Animation 丘丞三且丕丗丟丈业; //Field offset: 0x420
	public Transform wingsPonint; //Field offset: 0x428
	private GameObject 丂丁丆上三丝丝世丒; //Field offset: 0x430
	private List<ParticleSystem> 丒不不丅丄丑业丄丄; //Field offset: 0x438
	public Transform jetPackPoint; //Field offset: 0x440
	private GameObject 丈丕丟丌一丒与丌上; //Field offset: 0x448
	internal Stopwatch 丗不丅世且业丛丅丕; //Field offset: 0x450
	private GameObject 丛丒丕不不丙丂一丛; //Field offset: 0x458
	private BearMechBody 业丐丐三七丌丁且丕; //Field offset: 0x460
	public GameObject mechBearPoint; //Field offset: 0x468
	public AudioSource mechBearExplosionSound; //Field offset: 0x470
	public Transform myCameraContainer; //Field offset: 0x478
	public PlayerSynchStream myPersonNetwork; //Field offset: 0x480
	public Transform myPlayerTransform; //Field offset: 0x488
	public Transform myWeaponTransform; //Field offset: 0x490
	public PlayerScoreController myScoreController; //Field offset: 0x498
	public GameObject nickLabelContainer; //Field offset: 0x4A0
	public TextMesh nickLabel; //Field offset: 0x4A8
	private TextMeshBounds 业丒丑万下东三业丈; //Field offset: 0x4B0
	[SerializeField]
	internal BadNetworkBlinkingController badConnectionIcon; //Field offset: 0x4B8
	public ColliderCollisions[] petPointsFlying; //Field offset: 0x4C0
	public ColliderCollisions[] petPointsGround; //Field offset: 0x4C8
	public PhotonView photonView; //Field offset: 0x4D0
	public PhotonView photonViewGroup0; //Field offset: 0x4D8
	public PixelView pixelView; //Field offset: 0x4E0
	public GameObject placemarkerMark; //Field offset: 0x4E8
	public List<GameObject> cursedMark; //Field offset: 0x4F0
	public GameObject armRaceCrown; //Field offset: 0x4F8
	public ClassIconController classIcon; //Field offset: 0x500
	public PumpkinHuntingPlayerCounter pumpkinCounter; //Field offset: 0x508
	public StatusIconHolder statusIconHolder; //Field offset: 0x510
	public SkinnedMeshRenderer playerBodyRenderer; //Field offset: 0x518
	public SkinnedMeshRenderer playerHeadRenderer; //Field offset: 0x520
	public SkinnedMeshRenderer playerArmsRenderer; //Field offset: 0x528
	public SkinnedMeshRenderer playerLegsRenderer; //Field offset: 0x530
	public GameObject playerDeadPrefab; //Field offset: 0x538
	public Transform PlayerHeadTransform; //Field offset: 0x540
	public AudioClip killerInvisActivSound; //Field offset: 0x548
	public AudioClip portalSound; //Field offset: 0x550
	public AudioClip potionSound; //Field offset: 0x558
	[SerializeField]
	public float shoulderZoomFovForScope; //Field offset: 0x560
	public GameObject turretPoint; //Field offset: 0x568
	public GameObject turretPrefab; //Field offset: 0x570
	public AudioClip WeaponBonusClip; //Field offset: 0x578
	public AudioSource wingsSound; //Field offset: 0x580
	internal Material[] 丑丛丟上丌丟丐丘丕; //Field offset: 0x588
	internal Material[] 丟下丂丆丛丙丂业丂; //Field offset: 0x590
	internal Material[] 丅丅丈丆丏一丑丁丒; //Field offset: 0x598
	internal Material[] 上丛丞上丂丘丒丑丅; //Field offset: 0x5A0
	internal Shader[] 万丛世万丟丆且万万; //Field offset: 0x5A8
	internal Int32[] 业东丂丅丈三丂丈丞; //Field offset: 0x5B0
	internal Material[] 丛不丐三丙业丗一丏; //Field offset: 0x5B8
	internal Shader[] 不丐丆丒与丆丝丐丞; //Field offset: 0x5C0
	internal Int32[] 与丏世丄丈丏三丌丐; //Field offset: 0x5C8
	internal Material[] 丙丄丛丙下世三丁丅; //Field offset: 0x5D0
	internal Material[] 丕下专不丆丝丙丑丌; //Field offset: 0x5D8
	internal Material[] 下上丁丐丗不万丄下; //Field offset: 0x5E0
	internal GameObject 丘下丙专丅丛丆丌丒; //Field offset: 0x5E8
	internal float 丘专丈丅万丆丙上丆; //Field offset: 0x5F0
	internal bool 专丗丅业丟东不丌丟; //Field offset: 0x5F4
	internal bool 万丆丘丐专丕三丈万; //Field offset: 0x5F5
	internal StoreKitEventListener 丕下不不丕丙丒世丑; //Field offset: 0x5F8
	[CompilerGenerated]
	private Action<String> 业丟丆且七丏丞丈与; //Field offset: 0x600
	internal GameObject 万丑与上七丌丟丗丄; //Field offset: 0x608
	internal Texture 丞丂丏世世丅丕丄丘; //Field offset: 0x610
	internal int 丄一丞丑丐丄业丟东; //Field offset: 0x618
	internal int 万丕丑丘东下不丂丂; //Field offset: 0x61C
	internal int 丙丐丟丗下丟丂丅丐; //Field offset: 0x620
	internal int 丘丌业丅东丟丅丁丛; //Field offset: 0x624
	internal int 丟丞丒东东丈丒丅七; //Field offset: 0x628
	internal Vector3 与丕三业丆丅世丌业; //Field offset: 0x62C
	internal float 丒且丞丛丑七下丂且; //Field offset: 0x638
	internal float 丕丙七且丙业万丙丌; //Field offset: 0x63C
	internal int 丏上专丆一丑丈丝丙; //Field offset: 0x640
	internal GameObject 丂丆丒丘丐丁业丌丙; //Field offset: 0x648
	internal int 七丄丈丐一丛丅万丘; //Field offset: 0x650
	private string 丒丅七万丐丞丁且一; //Field offset: 0x658
	internal int 丞且丐丂上丝丗丛丈; //Field offset: 0x660
	internal float 丝丐丕丑与七丙丐丑; //Field offset: 0x664
	internal FlagController 丘丟业丕丞一三丅丝; //Field offset: 0x668
	internal FlagController 与丐丌丅东丏专七上; //Field offset: 0x670
	internal FlagController 丕丌且上万丘丄丘万; //Field offset: 0x678
	internal List<WeaponBonusItem> 丒丒丏与丄上业丟丌; //Field offset: 0x680
	[SerializeField]
	internal List<EffectBones> effectObjects; //Field offset: 0x688
	internal List<Int32> 专万不丛丁丛丈丘丂; //Field offset: 0x690
	internal HashSet<PickUpObject> 与丝专丞丑世丂业丗; //Field offset: 0x698
	internal List<ChestBatleRoyale> 丘七丐丑专丒丕专七; //Field offset: 0x6A0
	internal Transform 且丁丌上丄丟万且丝; //Field offset: 0x6A8
	internal InGameGUI 丒丁一一上丅七丂与; //Field offset: 0x6B0
	public float delayForHideChargeBar; //Field offset: 0x6B8
	internal float 丒丌专丐丌丞丝丘丈; //Field offset: 0x6BC
	internal bool 丘丒丞丞丘丆丒世世; //Field offset: 0x6C0
	internal bool 三丆三丒下丏一丛丕; //Field offset: 0x6C1
	internal bool 不丝丈丁丅丂丄丂丁; //Field offset: 0x6C2
	private bool 东且万丙不七专丝业; //Field offset: 0x6C3
	internal bool 下丌一丏业丐且丗上; //Field offset: 0x6C4
	internal bool 丑下专丒世丆丟丏丏; //Field offset: 0x6C5
	internal bool 业万三丅丐丂丏丘不; //Field offset: 0x6C6
	internal bool 丆丅丆丞丟丒丁东不; //Field offset: 0x6C7
	internal bool 下丛东丐丗世与丝丏; //Field offset: 0x6C8
	[CompilerGenerated]
	private float <丙丕不丗丏东业业丒>k__BackingField; //Field offset: 0x6CC
	private bool 且丑下丆与丟不丌丕; //Field offset: 0x6D0
	internal bool 丈且丛上丒专丂东丅; //Field offset: 0x6D1
	internal bool 丏丒丛丄且丗专丞七; //Field offset: 0x6D2
	internal bool 丈丗专丟丙丘丈万丈; //Field offset: 0x6D3
	internal bool 丑丏丗丑丙且与七丘; //Field offset: 0x6D4
	internal bool 丂下丙丌七丅一丂专; //Field offset: 0x6D5
	internal bool 不上丐丝一丈丈丟与; //Field offset: 0x6D6
	private bool 下上丞丐七丅业丟丒; //Field offset: 0x6D7
	internal bool 丒专丄丂丗专丝下丘; //Field offset: 0x6D8
	private bool 不万丄东丘一专丐世; //Field offset: 0x6D9
	private bool 丝丄世丄丕丁丐丟专; //Field offset: 0x6DA
	internal bool 丁世与丟丁丒丆万丁; //Field offset: 0x6DB
	internal bool 丛丈丒丁与一不丛丞; //Field offset: 0x6DC
	internal bool 丈上上丆丌丗丛丟丄; //Field offset: 0x6DD
	internal bool 东丙丞丗丒丂东丒丄; //Field offset: 0x6DE
	internal bool 丄丑丕丞且丘丈丂七; //Field offset: 0x6DF
	internal bool 丕下不万丅丗丌万七; //Field offset: 0x6E0
	internal bool 丒丆丆世丐丄丐丏不; //Field offset: 0x6E1
	internal bool 万东一丗一丝且丄丞; //Field offset: 0x6E2
	internal bool 丞丁上丆业丕丛丑三; //Field offset: 0x6E3
	internal bool 丅与与下丟丈丒不专; //Field offset: 0x6E4
	internal bool 丈丁一一下东丕丕丟; //Field offset: 0x6E5
	private bool 上丏丗且且一丅丒丁; //Field offset: 0x6E6
	internal bool 丐七专丈丝丈丆丒专; //Field offset: 0x6E7
	internal 不业万丐上丆丝丆且[] 世业丘丛丅且丑万丐; //Field offset: 0x6E8
	internal float 丐丅一丒七丐丄丛丌; //Field offset: 0x6F0
	[HideInInspector]
	internal Vector3 万一丒丞丝一丒上东; //Field offset: 0x6F4
	[HideInInspector]
	internal bool 且丏丒丒业丝一一且; //Field offset: 0x700
	[HideInInspector]
	internal Quaternion 丞三万丏与丙业世丑; //Field offset: 0x704
	internal float 丞丄丁丈七丆丟且三; //Field offset: 0x714
	internal 丁丕三丟业丟七专不 一丞丂丆丅丒丁丄丁; //Field offset: 0x718
	internal List<上世上专丄丛三丕丛> 丂不丑不与丌不丅丆; //Field offset: 0x720
	internal int 丗下丑业世丙丗下丝; //Field offset: 0x728
	internal Transform 丕东丙丏丝且丌与丂; //Field offset: 0x730
	internal GameObject 丞丌东丁一丆丛丌丏; //Field offset: 0x738
	private bool 且丅丐丈业丂上丁且; //Field offset: 0x740
	private WeaponContainer 丁丅丛业丐与丟丕丒; //Field offset: 0x748
	private WeaponSounds 丝丙业丄上丛丗丘东; //Field offset: 0x750
	internal 万丄丙丗丙七丁丕丛 丅世与且丗东丒丛专; //Field offset: 0x758
	internal 东丆丂丐丗三与丏丈 上丟丆上下东七丏丝; //Field offset: 0x760
	internal 东丏丘世丏三丐三丘 丑丁丘与丞丆丐上丄; //Field offset: 0x768
	[CompilerGenerated]
	private int <不丕丐下丗丈世丏丅>k__BackingField; //Field offset: 0x770
	internal PlayerDamageable 丈丕丄丌丒且东丅下; //Field offset: 0x778
	internal FlagController 一丌丝专丁下丌丒丗; //Field offset: 0x780
	internal string 丛业丛丟丙丁丌上丏; //Field offset: 0x788
	internal NetworkStartTable 且上三丟丘世三丛万; //Field offset: 0x790
	internal int 万丂丏丏丒丑七丙丌; //Field offset: 0x798
	[SerializeField]
	internal SkinName mySkinName; //Field offset: 0x7A0
	internal GameObject 丝丝业丁丝丅丗三世; //Field offset: 0x7A8
	internal string 与丙万丂丙丅丟上丝; //Field offset: 0x7B0
	internal NetworkStartTableNGUIController 丆丅上丙丘丏丙东三; //Field offset: 0x7B8
	internal string 万东不七七丝丄丘丁; //Field offset: 0x7C0
	internal Player_move_c 丗丑丝下丆与丗与上; //Field offset: 0x7C8
	internal Texture 丒丌丌世丅一下业不; //Field offset: 0x7D0
	internal Player_move_c 丞万丒丆丁丏丐丙不; //Field offset: 0x7D8
	internal GameObject 丙丝丒丝专七丄不不; //Field offset: 0x7E0
	internal int 三万丗东丏世不东一; //Field offset: 0x7E8
	internal int 丙丈丑丝丐万丕上丁; //Field offset: 0x7EC
	internal int 丆丘丅丏下丌丏丂丟; //Field offset: 0x7F0
	internal bool 丅下丐下七三不不丘; //Field offset: 0x7F4
	internal bool 丛万万丑丝万丟丄丂; //Field offset: 0x7F5
	internal bool 业丄丘丞丘万东丈三; //Field offset: 0x7F6
	internal float 三丗丏与世万丐丂丁; //Field offset: 0x7F8
	internal bool 丁万丒丙丙世东专三; //Field offset: 0x7FC
	internal bool 一丝丟丙丐万丞丒丈; //Field offset: 0x7FD
	internal int 丞丟专专丄丅世丏业; //Field offset: 0x800
	internal int 七世丗丏业丈丕丙丙; //Field offset: 0x804
	internal PixelView 专丝丂丞丄丟一专丁; //Field offset: 0x808
	internal float 丐丘七丄一丅丆且东; //Field offset: 0x810
	internal float 业丗丒专不下业世丈; //Field offset: 0x814
	internal string 丈与丘下丂东东且丗; //Field offset: 0x818
	internal bool 且丘七丁丄丂下丄丒; //Field offset: 0x820
	internal Single[] 丂三且专丝与下东丘; //Field offset: 0x828
	internal float 丑丛七丏丛丂丌丄丆; //Field offset: 0x830
	internal float 上专万丛丝丌丗丗丄; //Field offset: 0x834
	internal float 丏丈丆丐丈业丄丈下; //Field offset: 0x838
	internal float 丞丁不丘七丁丝丒丐; //Field offset: 0x83C
	internal TrainingController 丐丞业与丈下业丐丕; //Field offset: 0x840
	internal string 丗丁七三与世丏丄丙; //Field offset: 0x848
	internal int 三丆丞丒世业东万丞; //Field offset: 0x850
	internal visibleObjPhoton 丌与丑与丒七丘丝业; //Field offset: 0x858
	internal bool 丌丝丛丌丌一世丘丞; //Field offset: 0x860
	internal ZombiManager 丑与丛丒丒三丞丙丛; //Field offset: 0x868
	internal GameObject[] 丑世丟丕丕丐丟丟丁; //Field offset: 0x870
	internal List<SetPosInArmor> 万丟业丁丗丞丕丈丈; //Field offset: 0x878
	private WeaponManager 丅上丙丗万丅丒丁不; //Field offset: 0x880
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x888
	private bool 丅上丅东业丐丙丅三; //Field offset: 0x890
	private Single[] 丕丅万丅三七上东且; //Field offset: 0x898
	private float 丒丌丘丏世与丘丂丑; //Field offset: 0x8A0
	private Single[] 七丕丄三一且一丄丆; //Field offset: 0x8A8
	private Coroutine 业七世丟丌丏丟丒上; //Field offset: 0x8B0
	private bool 上七丈丘且丘丏丄上; //Field offset: 0x8B8
	private bool 丕专丂丂丄丙丟丒丛; //Field offset: 0x8B9
	private GameObject 世七下万下且丆丈丛; //Field offset: 0x8C0
	private PortalForPlayerController 不专三丈万丌丌丙三; //Field offset: 0x8C8
	private bool 七丑丝东丏丛丏丁业; //Field offset: 0x8D0
	private bool 丝丁丝下丛丑丝万下; //Field offset: 0x8D1
	private 丁丕三丟业丟七专不 上丙丙专专且丞丌业; //Field offset: 0x8D4
	private 丁丕三丟业丟七专不 世丈丛丟丄丞丘丅丞; //Field offset: 0x8DC
	private readonly 万专不丅七丂丁下丈 三且丐丙丑丌万丈专; //Field offset: 0x8E8
	private float 丆上业上且业万上一; //Field offset: 0x8F0
	private int 业丂丅丂与一一且丅; //Field offset: 0x8F4
	private int 丅专东下业丁下七下; //Field offset: 0x8F8
	private bool 丆业丏世丁丙丕丁且; //Field offset: 0x8FC
	private Pauser 丗丆上丗东世丈丛七; //Field offset: 0x900
	private List<ParticleSystem[]> 丕专丟丌丆世丂与丘; //Field offset: 0x908
	private float 丆丛丐丏丛一丅东下; //Field offset: 0x910
	private string 丂丙上丛丞丘丏一丒; //Field offset: 0x918
	private string 丏业不且世一万丅世; //Field offset: 0x920
	private float 与丂七丅丐丙业丏丞; //Field offset: 0x928
	private float 丈三丆丞世丗万万丏; //Field offset: 0x92C
	private float 丄丐下丗丞丙不丞丏; //Field offset: 0x930
	private GameObject 丗丑丆世七下专丕丄; //Field offset: 0x938
	private GameObject 丞丑下与丈一不丆世; //Field offset: 0x940
	private GameObject 业一丑丛丕丑丛丁丘; //Field offset: 0x948
	private string 业上丛世一丆且东东; //Field offset: 0x950
	private string 丏东世丅丟七丞世丄; //Field offset: 0x958
	private Vector3 不丆丏丆丑与丕丏丘; //Field offset: 0x960
	private Quaternion 丁丏丙与丐丂一丄丙; //Field offset: 0x96C
	private bool 丁专丕丕下丞且丈丝; //Field offset: 0x97C
	private string 丆丅丄丒丅世丗丅且; //Field offset: 0x980
	private string 丟丞丟万丙丁丝丒七; //Field offset: 0x988
	private int 丌不丘丏丐不丑且丗; //Field offset: 0x990
	private Int32[] 丝上丈东丘上丙与丁; //Field offset: 0x998
	public Dictionary<String, Int32> counterSerialsWeapons; //Field offset: 0x9A0
	public Dictionary<String, Int32> counterHeadshotsSerialsWeapons; //Field offset: 0x9A8
	private int 业丗丅三丞专丕一丁; //Field offset: 0x9B0
	private int 丟丁一丝东与世专丝; //Field offset: 0x9B4
	private 世丈专三丑专下下世 专丏丏丗丄丒丙不丝; //Field offset: 0x9B8
	private string 丟丕丄丒专世且丙丞; //Field offset: 0x9C0
	private int 丁丞丁丏专丗丘丌丁; //Field offset: 0x9C8
	private 丁不上丒丝丏东丈丅 专丄上丝三万丝上世; //Field offset: 0x9D0
	private GameObject 与专丆三与丐不七上; //Field offset: 0x9D8
	private ExperienceController 丂一丒丌丌丂不丏丙; //Field offset: 0x9E0
	internal int 丞与丙丄万万丂下不; //Field offset: 0x9E8
	private int 丒丟丄不丝丁下业丁; //Field offset: 0x9EC
	private readonly String[] 丆万下丛一丌丒一丏; //Field offset: 0x9F0
	private bool 丆丙丆丌丒丒丅东三; //Field offset: 0x9F8
	private 丁丕三丟业丟七专不 丙专东专丈丁丏七专; //Field offset: 0x9FC
	[SerializeField]
	private ImpactReceiver _impactReceiver; //Field offset: 0xA08
	private float 丕专三丞丁丒万丞丟; //Field offset: 0xA10
	private string 不丛丑丟与丅丁丁上; //Field offset: 0xA18
	private string 丒丒丐丙丒一上专丅; //Field offset: 0xA20
	private string 世一三丈丅三丝丕专; //Field offset: 0xA28
	private string 丒且万丑丟丁丝丅三; //Field offset: 0xA30
	private string 丘丞丝丒丗丁专丙专; //Field offset: 0xA38
	private string 下丒丏丏丆七不万丐; //Field offset: 0xA40
	private bool 丘丌丂下七丐丆丗丕; //Field offset: 0xA48
	private bool 不且丈丅丏丒丒七丙; //Field offset: 0xA49
	private bool 世丁不一与业丑丑丁; //Field offset: 0xA4A
	private bool 丙丟丌万丛丌丘且丅; //Field offset: 0xA4B
	private bool 世丒丁丝且丙丏丈丁; //Field offset: 0xA4C
	private bool 三业丒丗丈丌丁丂上; //Field offset: 0xA4D
	private bool 万丆丘丘三东专上丝; //Field offset: 0xA4E
	private bool 丝专一世丛丌丙丈丈; //Field offset: 0xA4F
	private bool 丂丐下上丛专上丌东; //Field offset: 0xA50
	private bool 专丏丒与丟丄丐业东; //Field offset: 0xA51
	private bool 丒不三丕丕丅东丟丘; //Field offset: 0xA52
	private bool 丄丐丏丛丟丑专不一; //Field offset: 0xA53
	private Vector3 丑丒三丙万丒丞丆丞; //Field offset: 0xA54
	private float 丞丛丞丘丁丛一不丂; //Field offset: 0xA60
	private NJGMapItem 上丞丏丗东丁丁与不; //Field offset: 0xA68
	private bool 不丘东三丙丕且与丞; //Field offset: 0xA70
	private GameObject 丗世业与七世且丅丌; //Field offset: 0xA78
	private float 丁且丕丂丛丂下业丝; //Field offset: 0xA80
	private 丁丕三丟业丟七专不 与丛丆一丁下丅一上; //Field offset: 0xA84
	private 丁丕三丟业丟七专不 丁丄丗丄且一丞东丞; //Field offset: 0xA8C
	private int 万丙丗七专丒且专丐; //Field offset: 0xA94
	private float 丈丘三丘且丈丛丝丄; //Field offset: 0xA98
	private float 七丗世丒丕丂世与丄; //Field offset: 0xA9C
	private Color[] 丄与丏一丙丙丙丙七; //Field offset: 0xAA0
	private int 丛丌不世丒丄丂丂丘; //Field offset: 0xAA8
	private Shader[] 七丆丗与三丌丞一一; //Field offset: 0xAB0
	private Material 丈丞丅丕业丒丞丈丅; //Field offset: 0xAB8
	private Material[][] 丞业丒丗七世下丘丏; //Field offset: 0xAC0
	private MinMaxGradient[] 丄一丘丁丞与与丗万; //Field offset: 0xAC8
	private List<MinMaxGradient[]> 与丂丟丕丑与丄丏丂; //Field offset: 0xAD0
	private int 丂丅专丘业丝丌丟丕; //Field offset: 0xAD8
	private List<下且丄丂丂丂专丟三> 丌上业丑一丘丅丝丝; //Field offset: 0xAE0
	internal List<GameObject> 与世丛与一专丒丝丅; //Field offset: 0xAE8
	internal string 丏东与丒万丙丅与万; //Field offset: 0xAF0
	private Coroutine 丟七三七丂丕丅东与; //Field offset: 0xAF8
	private Coroutine 一丛丌丙丁丐且世丌; //Field offset: 0xB00
	private int 丒东世丒三丄下丏丝; //Field offset: 0xB08
	private List<Rocket> 专丑丌东不丌万丘且; //Field offset: 0xB10
	private int 丆上丂丝丙丐专下丁; //Field offset: 0xB18
	private bool 丞丏丟丛丘与丂丈且; //Field offset: 0xB1C
	private int 丒丕与业丒丈丘丁丟; //Field offset: 0xB20
	private Coroutine 丂丕丐丂与丛专丆丕; //Field offset: 0xB28
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0xB30
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0xB34
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0xB38
	private bool 丅丁东业丒万丁丘丅; //Field offset: 0xB3C
	private bool 世丑东七丒专丄丒丞; //Field offset: 0xB3D
	private bool 与下丂且丑丁且丒丑; //Field offset: 0xB3E
	private bool 东丛丛丄丕丏丘丗三; //Field offset: 0xB3F
	private bool 丄丗丂万下丂业东丁; //Field offset: 0xB40
	private Shader 下七丆上万与下与业; //Field offset: 0xB48
	private Vector3 三下且业下七下丞东; //Field offset: 0xB50
	internal float 丝且且丌东丒丈且七; //Field offset: 0xB5C
	private float 三丑专丂丛丂丏三与; //Field offset: 0xB60
	private float 一丁三丒三丞丛上丁; //Field offset: 0xB64
	private float 丕丗丘丗不丌丂丒丕; //Field offset: 0xB68
	private float 万丆丝专下丕丐万专; //Field offset: 0xB6C
	private float 丝东世下丞丑丆丞专; //Field offset: 0xB70
	private float 丒丐丕且东七丒三上; //Field offset: 0xB74
	private Dictionary<String, Int32> 世丁不丄且业丙与丈; //Field offset: 0xB78
	private Color 丗丟丆丑丁世东且与; //Field offset: 0xB80
	private Color 丆丈一丟丌丐丅丌丐; //Field offset: 0xB90
	[SerializeField]
	private Vector3 sniperZoomWeaponPositionFPS; //Field offset: 0xBA0
	[CompilerGenerated]
	private bool <丐丁上业丄丁丄丟丟>k__BackingField; //Field offset: 0xBAC
	[CompilerGenerated]
	private float <丒东丄丈不丙丌丙丏>k__BackingField; //Field offset: 0xBB0
	[CompilerGenerated]
	private int <上万丂业世下专丁不>k__BackingField; //Field offset: 0xBB4
	internal Dictionary<Int32, Single> 丂丆丕丆业丛专丆与; //Field offset: 0xBB8
	internal int 丛丅七丁丕丞不不丄; //Field offset: 0xBC0
	private bool 世丆一七且丒丛丘丒; //Field offset: 0xBC4
	private bool 三万丛下丝一丒业上; //Field offset: 0xBC5
	internal PlayerBotController 丄上丐且下丞丝丟丙; //Field offset: 0xBC8
	private AudioSource 丛丗业东下丕上丞一; //Field offset: 0xBD0
	private AudioSource 丌与七丝丏丆万丙丗; //Field offset: 0xBD8
	private List<Int32> 丏丌丕且丌丑丐丕三; //Field offset: 0xBE0
	private bool 丁世万万丞下上丑不; //Field offset: 0xBE8
	private float 专丞丟丌专东业丂丟; //Field offset: 0xBEC
	private bool 丗东丐万丟专丄三丐; //Field offset: 0xBF0
	private float 丞丏业与丏专下丝一; //Field offset: 0xBF4
	private float 东下与丝下丏丙三不; //Field offset: 0xBF8
	private bool 丟七东不丆专丆丈专; //Field offset: 0xBFC
	private Vector3 丑万丛丙丁上丁下且; //Field offset: 0xC00
	private Coroutine 东东丈丒三丙丑丈丌; //Field offset: 0xC10
	[CompilerGenerated]
	private bool <丙丑丅丗万丅三东丟>k__BackingField; //Field offset: 0xC18
	private bool 丛丞丆丗丙丈丟不丑; //Field offset: 0xC19
	[CompilerGenerated]
	private bool <一丘丈丁丛丛丐丑且>k__BackingField; //Field offset: 0xC1A
	[CompilerGenerated]
	private PetEngine <丑且丅丗世业丙七丅>k__BackingField; //Field offset: 0xC20
	[CompilerGenerated]
	private GraffitiManager <丆丁下丗丈东三丛丗>k__BackingField; //Field offset: 0xC28
	internal int 丑丌丏丁万与丝上丅; //Field offset: 0xC30
	internal int 丄丟丑与专丛丞下丆; //Field offset: 0xC34
	[CompilerGenerated]
	private BattleRoyalZoneChecker <丕丕与丗与丅丆丆下>k__BackingField; //Field offset: 0xC38
	private float 丞丆丙丝丈丞丘丘丞; //Field offset: 0xC40
	public Dictionary<Int32, Int32> weaponsKills; //Field offset: 0xC48
	private Dictionary<String, Int32> 丂万三丝且七丐专丗; //Field offset: 0xC50
	internal bool 丙丆丝三丈丈专丈丙; //Field offset: 0xC58
	internal 丅丕一丙丙东三丅丞 东丂丒丗丝丆丕丙不; //Field offset: 0xC60
	public 丁不上丒丝丏东丈丅[] charWeapon; //Field offset: 0xC68
	public 丁不上丒丝丏东丈丅 charWeaponCurrent; //Field offset: 0xC70
	public 丁不上丒丝丏东丈丅[] extractionWeapon; //Field offset: 0xC78
	public 丁不上丒丝丏东丈丅 extractionWeaponCurrent; //Field offset: 0xC80
	private bool 丈七七丐下丌东东上; //Field offset: 0xC88
	private bool 业丞丐丆与丑丟丈丝; //Field offset: 0xC89
	private bool 专丕丗丄丄世一专丗; //Field offset: 0xC8A
	private Coroutine 丌丏三专丕上且丛一; //Field offset: 0xC90
	[CompilerGenerated]
	private 丂一万一上丐丕不上 丛丏下业万业丁业上; //Field offset: 0xC98
	[CompilerGenerated]
	private Action<Boolean> 万专三丂丁下丙丙东; //Field offset: 0xCA0
	private bool 且丁丂上丗丌丁业七; //Field offset: 0xCA8
	private Coroutine 世东七万丏专丆丙丄; //Field offset: 0xCB0
	private Coroutine 丒丞丕丅不丝丙三丈; //Field offset: 0xCB8
	[CompilerGenerated]
	private EventHandler<EventArgs> 丌下不丌上万丛专丅; //Field offset: 0xCC0
	internal 丝上世丄丆丕丗下丒 丑专丏世丗专业七丝; //Field offset: 0xCC8
	private Coroutine 丅丏丄万丄专丌丏丅; //Field offset: 0xCD0
	private Coroutine 上丘丐丆一丆丕丑丂; //Field offset: 0xCD8
	private bool 丙丈不万一丝且不丘; //Field offset: 0xCE0
	private bool 丅丂丏丘世万且丕丌; //Field offset: 0xCE1
	private Coroutine 丙一丌上丗丑丙丈一; //Field offset: 0xCE8
	private AudioSource 业丗东丂丁丂丙一丂; //Field offset: 0xCF0
	internal bool 丆与且丛丄万丅一丐; //Field offset: 0xCF8
	internal float 丒东丁丗丟丆业丐一; //Field offset: 0xCFC
	internal float 万东丁不丂三不丏专; //Field offset: 0xD00
	internal float 丟丏丝丘不丙东东且; //Field offset: 0xD04
	private Coroutine 与世丛万丏世万丌七; //Field offset: 0xD08
	private string 丘丆世专丆丑丌丏丑; //Field offset: 0xD10
	private 丙一丒丄丂丈与东不 丄丏上丛上七与丅专; //Field offset: 0xD18
	private float 三上丝世丒丕上丂丄; //Field offset: 0xD20
	private float 上下丘上与丁丕且丆; //Field offset: 0xD24
	private float 丞丏丞丛不丏专丈专; //Field offset: 0xD28
	private float 丞丟上业专丗丄七且; //Field offset: 0xD2C
	private float 丛丈丌三世丗丟丄业; //Field offset: 0xD30
	private float 丑丆丝丕丘丁丁丟与; //Field offset: 0xD34
	[SerializeField]
	private AudioClip[] monsterRoar; //Field offset: 0xD38
	[SerializeField]
	private AudioClip killedByMonster; //Field offset: 0xD40
	[SerializeField]
	private List<丙丗丛丈丗丂且专下> monsterMutations; //Field offset: 0xD48
	private Vector3 丁丑下丈丛丛丆丑上; //Field offset: 0xD50
	private Quaternion 专上不丘丛丅丕业丌; //Field offset: 0xD5C
	[HideInInspector]
	public bool isMoving; //Field offset: 0xD6C
	private bool 丁专丝丁丟丅丒丏丟; //Field offset: 0xD6D
	private bool 丟丙丙丙丞丘丘丁丅; //Field offset: 0xD6E
	public float currentDelayTimer; //Field offset: 0xD70
	internal bool 丐专丂东业丌丑七丐; //Field offset: 0xD74
	internal bool 丒七丝丒七不丟丄丟; //Field offset: 0xD75
	private bool 丛丟丝丁丐七丆丏丝; //Field offset: 0xD76
	public bool IsWeaponDelay; //Field offset: 0xD77
	public float WeaponDelayTimeForFireButton; //Field offset: 0xD78
	internal HashSet<Player_move_c> 与丒丏一丙丙丂丛丝; //Field offset: 0xD80
	internal 东与一丈丄丅丒丟丁 上不丒丏万丐丟且丒; //Field offset: 0xD88
	private Coroutine 丂一丗丗丄丛丂丑且; //Field offset: 0xD90
	internal bool 上丑东丘丞丛万丁丝; //Field offset: 0xD98
	internal WorldPosIndicationItem 业丂丘丗不上丛世丝; //Field offset: 0xDA0
	private Color 丒丏丕丐业丘丑东不; //Field offset: 0xDA8
	private Material 世且专且万丕上丒丙; //Field offset: 0xDB8
	private Material 三上丝丐丐丗丕专丝; //Field offset: 0xDC0
	private Material 丟丄丅不丛丈丟与万; //Field offset: 0xDC8
	public Material nickLabelDefaultMaterial; //Field offset: 0xDD0
	public Material nickLabelThroughWallMaterial; //Field offset: 0xDD8
	private Renderer 丛丅丛一丁丅世丗丅; //Field offset: 0xDE0
	internal bool 不万三丝丒丒丄一三; //Field offset: 0xDE8
	private float 丐丗上丌下丏七与世; //Field offset: 0xDEC
	private 丆丄业丞丕业丌世丗 丝东丅丆业丏丟丕丟; //Field offset: 0xDF0
	private Vector3 丆丙世世丘世丈丗且; //Field offset: 0xDF4
	internal float 丐丂三东丙不丏世丙; //Field offset: 0xE00
	private int 丂丒下丞丈丛丅丂丈; //Field offset: 0xE04
	private int 丟丆一丙丌上丕丝丂; //Field offset: 0xE08
	private float 丁丑丗丕丕丗丂三丒; //Field offset: 0xE0C
	private readonly Dictionary<丒丏三七业丈上丗丒, Coroutine> 不丁下世丏下丝丟且; //Field offset: 0xE10
	private readonly Dictionary<丒丏三七业丈上丗丒, PlayerEffectSettings> 不专丑世丘丐丛丄丌; //Field offset: 0xE18
	private Coroutine 丄丁业东世丈丅丝丛; //Field offset: 0xE20
	public float gadgetReflectorCoeff; //Field offset: 0xE28
	private Coroutine 丙与丕业与丒丛下丏; //Field offset: 0xE30
	private InvisExcludeConfig 丆丌丁万丆东丑丆且; //Field offset: 0xE38
	private List<万丈丙丈一丟丂上东> 丟且下世丌丂与丂丗; //Field offset: 0xE40
	private List<万丈丙丈一丟丂上东> 万上丏丟丅丂且三上; //Field offset: 0xE48
	private Vector3[] 业丟下丙丄七丟七且; //Field offset: 0xE50
	private Quaternion[] 与不丒丂丁丒世一丗; //Field offset: 0xE58
	private Quaternion[] 三丕三下丙业与七三; //Field offset: 0xE60
	private bool 万丘丁丁专下丝世丑; //Field offset: 0xE68
	private int 丘东丁东上丟不丆三; //Field offset: 0xE6C
	private float 上且万丞丗丂丝丕下; //Field offset: 0xE70
	private float 丘丄丅三专丙丅丞丁; //Field offset: 0xE74
	private float 丕丈丅不丗世下世世; //Field offset: 0xE78
	private float 下上丙丁丙丘丌下丏; //Field offset: 0xE7C
	private int 一丕上且下丈丘且专; //Field offset: 0xE80
	private float 丏丂丘丕不丒丄丂业; //Field offset: 0xE84
	public AudioClip mushroomActivationSound; //Field offset: 0xE88
	public AudioClip mushroomShotSound; //Field offset: 0xE90
	private float 万丄丛丆丄丑丟丅丞; //Field offset: 0xE98
	private bool 丈丑上丈丝上丏丆丒; //Field offset: 0xE9C
	private float 丙丂一丞下业丈万丛; //Field offset: 0xEA0
	internal string 丞东丁七丆丛不丛丞; //Field offset: 0xEA8
	internal string 上丝丑一丙丝七丘一; //Field offset: 0xEB0
	private RayAndExplosionsStackItem 东丕丘专下七丑丄下; //Field offset: 0xEB8
	private GadgetAudioComponent 业丕三丕丟业下丕丈; //Field offset: 0xEC0
	public AudioClip timeWatchSound; //Field offset: 0xEC8
	public AudioClip medkitSound; //Field offset: 0xED0
	public AudioClip reflectorOnSound; //Field offset: 0xED8
	public AudioClip reflectorOffSound; //Field offset: 0xEE0
	public AudioClip resurrectionSound; //Field offset: 0xEE8
	public GameObject reflectorPulseSound; //Field offset: 0xEF0
	public AudioClip dragonWhistleSound; //Field offset: 0xEF8
	public AudioClip disablerActiveSound; //Field offset: 0xF00
	public AudioClip disablerEffectSound; //Field offset: 0xF08
	public AudioClip drumActiveSound; //Field offset: 0xF10
	public AudioClip petBoosterActiveSound; //Field offset: 0xF18
	private bool 丕丒丕丐七世丛丈丕; //Field offset: 0xF20
	private GameObject 万业专丂丝丝丝丛丁; //Field offset: 0xF28
	private GameObject 业丆丅七丞一三三丘; //Field offset: 0xF30
	private GameObject 丕丕与三丌丘丅丞丘; //Field offset: 0xF38
	private GameObject 不丒丁业丘丆七丙专; //Field offset: 0xF40
	private GameObject 一丅业丗不与业丈丛; //Field offset: 0xF48
	private GameObject 七丘专丅不业业丙七; //Field offset: 0xF50
	private GameObject 丛丞不丐丙丈丝丙丞; //Field offset: 0xF58
	private GameObject 丑与上三丐世上三丗; //Field offset: 0xF60
	private GameObject 丒丘丈丌丏丈世丙与; //Field offset: 0xF68
	private GameObject 丂专丐与万丌与丝丒; //Field offset: 0xF70
	private GameObject 丄丁万丕且丟一一丝; //Field offset: 0xF78
	private GameObject 丆与与丛七丒东专丕; //Field offset: 0xF80
	private GameObject 丙丑上三七一三业且; //Field offset: 0xF88
	internal bool 一丐丈丙丟丂上且丒; //Field offset: 0xF90
	internal bool 上七丗下专专三丁三; //Field offset: 0xF91
	internal Vector3 世不丒丅丌丙丞丁丈; //Field offset: 0xF94
	private PlayerMechBody 丈下七丅不业丞丝下; //Field offset: 0xFA0
	private PlayerMechBody 业三丟丕丛丕丄丈专; //Field offset: 0xFA8
	private PlayerMechBody 丗丘世丕丄丂专丟丞; //Field offset: 0xFB0
	private PlayerMechBody 业丛丌一世丆丄一万; //Field offset: 0xFB8
	private PlayerMechBody 丆丛一丛且与下专与; //Field offset: 0xFC0
	private PlayerMechBody 丌丅丕丐丈丗业丝三; //Field offset: 0xFC8
	[HideInInspector]
	internal PlayerMechBody 与丄东丟丏一丁上丕; //Field offset: 0xFD0
	private 东丏丘世丏三丐三丘 一丂丗丒专三专世丒; //Field offset: 0xFD8
	[HideInInspector]
	internal 世丈专三丑专下下世 七丐丟丞一丅上丞东; //Field offset: 0xFE0
	[CompilerGenerated]
	private bool <丅丕丛丂丐丈不丘七>k__BackingField; //Field offset: 0xFE8
	[CompilerGenerated]
	private bool <丈丞丘不七东上丝丟>k__BackingField; //Field offset: 0xFE9
	internal bool 丈业丛丑丈丏与丗丄; //Field offset: 0xFEA
	internal bool 丅不七丙丕上丑不业; //Field offset: 0xFEB
	internal bool 丂丛专下丟丆丕上丘; //Field offset: 0xFEC
	[CompilerGenerated]
	private bool <下一七一丅丈东丏丞>k__BackingField; //Field offset: 0xFED
	[CompilerGenerated]
	private float <丂丁丂丗下丐丈且七>k__BackingField; //Field offset: 0xFF0
	internal Action 业丑三丈丘丛万丙东; //Field offset: 0xFF8
	internal Action 专专丛且丑七下三万; //Field offset: 0x1000
	internal bool 丒世业丏丕不丏丅下; //Field offset: 0x1008
	private Coroutine 丘且丌丅三丝丒与业; //Field offset: 0x1010
	private bool 丅东下丑丁丂不东丙; //Field offset: 0x1018
	internal float 丛丑丝不丟七丅专丘; //Field offset: 0x101C
	private GameObject 七且专丂丗丛丙丌丛; //Field offset: 0x1020
	private bool 上万丒丑万丆丐七丗; //Field offset: 0x1028
	private long 下丟不且丞丘下丙丛; //Field offset: 0x1030
	private Coroutine 且丈专丙丁丂东丗丅; //Field offset: 0x1038
	[CompilerGenerated]
	private Action<丑丁七丟东丙三一专> 丗下七丗丗丞丐丈丙; //Field offset: 0x1040
	[CompilerGenerated]
	private Action<丗世三且丑三上丂一> 七一丟下丛三丝七七; //Field offset: 0x1048
	[CompilerGenerated]
	private Action<丒丝丑七与丛丐万三> 业丁不世三丝丅丂丘; //Field offset: 0x1050
	private 丈丄世东丕丞七丐丝 丐不丁丗丞丒丁丕业; //Field offset: 0x1058
	private 丈丄世东丕丞七丐丝 一丘三丆下与丁东丏; //Field offset: 0x1060
	private 丈丄世东丕丞七丐丝 下上三丗一丅七东丏; //Field offset: 0x1068
	internal bool 丒东丘丗丌丘业丕丌; //Field offset: 0x1070
	internal bool 且丛丘丟丏业下丗三; //Field offset: 0x1071
	private bool 专丞丟万专丆丆且丘; //Field offset: 0x1072
	internal float 丌世丅专丐丗一丆丐; //Field offset: 0x1074
	internal float 三丞丗丒上东七丛丑; //Field offset: 0x1078
	internal 丌丁丘且丗丅丝丈丆 三丟三丛业丈丅专世; //Field offset: 0x1080
	private float 丐东丝三不世丄丁丙; //Field offset: 0x1088
	private int 三丌丑丂丂丛三七丏; //Field offset: 0x108C
	private int 东丝丄丝东三不且丐; //Field offset: 0x1090
	internal bool 丐丒丈上丁丘丕丕丌; //Field offset: 0x1094
	internal bool 丝丒丑丅丗业万丙丆; //Field offset: 0x1095
	private float 丞丑七丑丛丁下丞丆; //Field offset: 0x1098
	private float 丌业丐丙丆且丞丝丞; //Field offset: 0x109C
	private float 丟东丑丑丛丈七丈丒; //Field offset: 0x10A0
	private bool 丘世丆丛丈上东三且; //Field offset: 0x10A4
	private float 万丌一丏一丘丆专丗; //Field offset: 0x10A8
	internal bool 专丁七丂丞业丕万三; //Field offset: 0x10AC
	internal bool 三丕东丕丒丕一丐东; //Field offset: 0x10AD
	internal bool 丌丝万下万不丞丈下; //Field offset: 0x10AE
	internal bool 丂丗丐丛七丑丐专丑; //Field offset: 0x10AF
	private float 七三丙丏业且三丆丛; //Field offset: 0x10B0
	private float 丈丆丏下上上丁丟丏; //Field offset: 0x10B4
	internal bool 一丄且且丑下丂丏与; //Field offset: 0x10B8
	private float 丁丕万世三七丙丄丑; //Field offset: 0x10BC
	[SerializeField]
	internal HealthBarByMeshRenderer HealthBarByMeshRendererPlayerBody; //Field offset: 0x10C0
	[SerializeField]
	internal bool IsHasHealthBarByMeshRendererPlayerBody; //Field offset: 0x10C8
	[SerializeField]
	internal HealthBarByMeshRenderer HealthBarByMeshRendererMechBody; //Field offset: 0x10D0
	[SerializeField]
	internal bool IsHasHealthBarByMeshRendererMechBody; //Field offset: 0x10D8
	[SerializeField]
	private Transform SumDamagesIndicationHolder; //Field offset: 0x10E0
	private bool 丆七上丆丈丆与丄丕; //Field offset: 0x10E8
	private bool 下丞丑一丐丅丌丙不; //Field offset: 0x10E9
	private bool 专丛丒丏丁丐且世丕; //Field offset: 0x10EA
	private bool 丟丅且一丈丝丘上丛; //Field offset: 0x10EB
	private bool 丙丂丏丆丅与丐丐一; //Field offset: 0x10EC
	private bool 丈丝丏世世下丗丏且; //Field offset: 0x10ED
	private float 一丙丞丈丞丂业上丞; //Field offset: 0x10F0
	private float 丟一丘丑专丏丘丘丒; //Field offset: 0x10F4
	private float 丝丝丈丘不丑丈丆丞; //Field offset: 0x10F8
	internal Player_move_c 丞且丐丈丈丏且丞专; //Field offset: 0x1100
	[SerializeField]
	internal Player_move_c healingByPlayer; //Field offset: 0x1108
	private float 三专丈万丐丛专丝且; //Field offset: 0x1110
	public float lastDamageTime; //Field offset: 0x1114
	private float 丙丒丒丐丗丐丏一丕; //Field offset: 0x1118
	internal bool 万下专丅丄三丙丁丄; //Field offset: 0x111C
	private bool 丅且丁丕丑丅下七丒; //Field offset: 0x111D
	[CompilerGenerated]
	private Action 丂丐丆丑丙丌丝丞与; //Field offset: 0x1120
	private float 且业丄丅丙世丌丙丞; //Field offset: 0x1128
	private float 丄三丅世丕丗丅万丗; //Field offset: 0x112C
	private float 与丁与丗上丐丑下丘; //Field offset: 0x1130
	private bool 不且丞三万丐丟丐东; //Field offset: 0x1134
	private 世专东丗丙业丝丁丙 一丕丛丝上且丆丄不; //Field offset: 0x1138
	internal Action 丙与不与七不丂专下; //Field offset: 0x1150
	private CancellationTokenSource 丘三丂东万丈丏丞丅; //Field offset: 0x1158
	private Vector3 三丝丕丒丗丆丗丂下; //Field offset: 0x1160
	private Quaternion 三丛丙世丘丆一丂专; //Field offset: 0x116C
	private List<业与东丞七丛万且丝> 丙丆丟上丅丐专丆丁; //Field offset: 0x1180
	internal Vector3 万七一丘专丘丂丟丑; //Field offset: 0x1188
	private float 丕东世丅丕丐丒且丟; //Field offset: 0x1194
	private ProgressBarView 丞丘东丅丏丒上业丆; //Field offset: 0x1198
	private bool 不丘丄丂丂丂丈一丕; //Field offset: 0x11A0
	[CompilerGenerated]
	private Action 丈丞丑丐丟丘一丑上; //Field offset: 0x11A8
	private int 丑丂丆丁丌不丁丞专; //Field offset: 0x11B0
	internal Vector3 丗丅丏丞丛一丑世一; //Field offset: 0x11B4
	private float 丑专丝丈且三丞丄业; //Field offset: 0x11C0
	internal float 丙丟丟且与丒东丂丟; //Field offset: 0x11C4
	private Ray 丗专与丛丈三丟下丕; //Field offset: 0x11C8
	public Coroutine SeriesShootCoroutune; //Field offset: 0x11E0
	internal Dictionary<String, Rocket> 丁东专丏世丒且丘万; //Field offset: 0x11E8
	private Random 东下丏丘丂上世丟丙; //Field offset: 0x11F0
	[SerializeField]
	private float distanceToChangeRayRayDirection; //Field offset: 0x11F8
	internal Dictionary<String, Int32> 丈丆丑丆丐东丐一丟; //Field offset: 0x1200
	internal bool 丈东专丁丆丙丘丘丁; //Field offset: 0x1208
	internal List<String> 丅丅丂专丏丞与七与; //Field offset: 0x1210
	private bool 上七业丒三丝丘丄丙; //Field offset: 0x1218
	private bool 且丗业丌丞丈丂七丄; //Field offset: 0x1219
	private bool 丗丛东丐丘丛业业世; //Field offset: 0x121A
	private int 七丄且丗丗丙业丂丞; //Field offset: 0x121C
	private float 世万丁丝七丈丒专世; //Field offset: 0x1220
	private float 丕丕丂上丙丁丌丆丅; //Field offset: 0x1224
	private bool 万一下丐与三上东丞; //Field offset: 0x1228
	internal readonly string 不丛一丅上三业丞世; //Field offset: 0x1230
	internal readonly string 丂业丟丆丅丛丙东丕; //Field offset: 0x1238
	internal readonly string 丗丛丁万东东业丗丘; //Field offset: 0x1240
	private GameObject 万丕下下不业一丐七; //Field offset: 0x1248
	private GameObject 丏丌三三一丙丝不下; //Field offset: 0x1250
	private GameObject 丗丌三业丛丛丞下东; //Field offset: 0x1258
	internal Dictionary<String, GameObject> 一丐下万丆世丐业万; //Field offset: 0x1260
	private List<丙丏丑丁丂丘丁东丒> 丁丒丐丘与业丕丐丐; //Field offset: 0x1268
	private bool 丕一丕丙丝丕丙与一; //Field offset: 0x1270
	private float 丌丝一专东专与丒不; //Field offset: 0x1274
	internal bool 东下丕业丟丗且丘万; //Field offset: 0x1278
	internal float 丅万业不东与三丗丒; //Field offset: 0x127C
	private float 丌丁丂丈专丛七万丞; //Field offset: 0x1280
	private float 丙丑丘东万且丒丏丂; //Field offset: 0x1284
	private Coroutine 万丌业丌七丛三世东; //Field offset: 0x1288
	private bool 丁万丐万丐丟丁丁丏; //Field offset: 0x1290
	private CancellationTokenSource 与不丏丙丏丆下丈丌; //Field offset: 0x1298
	private bool 一万下丗丙七丕丌不; //Field offset: 0x12A0
	private Coroutine 上且丌丈一七且与丘; //Field offset: 0x12A8
	public bool isWantedInExtraction; //Field offset: 0x12B0
	private float 丘与七世丂丘丌丛丞; //Field offset: 0x12B4
	private int 丙丏丆世丐丁七三丘; //Field offset: 0x12B8
	private int 一丕丄丄丈上专丒万; //Field offset: 0x12BC
	private 丁不上丒丝丏东丈丅 七丘丑专下丟丘丗丞; //Field offset: 0x12C0
	private 丁不上丒丝丏东丈丅 丟且丌丌专一丄且上; //Field offset: 0x12C8
	private float 丐丅丏且与丈丄不丝; //Field offset: 0x12D0
	private bool 丏万丐丏丏丛丆丈丞; //Field offset: 0x12D4
	private bool 与业丁万丙丝三专丘; //Field offset: 0x12D5
	private float 丂业万丝丐丁丂丐丕; //Field offset: 0x12D8
	private bool 丗东丕丑丂七丟上且; //Field offset: 0x12DC
	private double 丟丙业与丟万丒专丁; //Field offset: 0x12E0
	private 不丒丁上丐丏丙丛丄 丘丘丁七丟与一丟丛; //Field offset: 0x12E8
	private GameObject 一世丌不世东万下专; //Field offset: 0x12F0
	private string 世丐上丆世丁业一丌; //Field offset: 0x12F8
	private 丞丛一丈丟下丝丌丘 丘下上丙世世丗专不; //Field offset: 0x1300
	private Coroutine 与丞业且丆丐万丐业; //Field offset: 0x1308
	private bool 丛世丑丒丂丄七丌万; //Field offset: 0x1310
	private float 丟丒业丄丒一三东专; //Field offset: 0x1314
	private float 丞与上下七万东世丘; //Field offset: 0x1318
	private float 世丆丏丑七万丏丕三; //Field offset: 0x131C
	private Coroutine 专上业不丐不丆丁丁; //Field offset: 0x1320
	private bool 世丂丅丞一丈世丛东; //Field offset: 0x1328
	private float 下丝丏丞万一丛丆丘; //Field offset: 0x132C
	private List<丘丞专且世丁且上三> 丂丞与与丙丕不下丌; //Field offset: 0x1330
	[SerializeField]
	internal Transform cameraRotationBroadcast; //Field offset: 0x1338
	private RaycastHit 丙下丒世业丁丝丛丌; //Field offset: 0x1340
	private bool 丅丕丛丒丐丈丗丒丒; //Field offset: 0x136C
	private bool 下与丐与世丝七世三; //Field offset: 0x136D
	private Coroutine 丌丒丝一丈七丅丅丝; //Field offset: 0x1370
	private bool 与丑丕丝且丄一丂丟; //Field offset: 0x1378
	private HashSet<东与一丈丄丅丒丟丁> 七万与丘丏丈丄三丗; //Field offset: 0x1380
	private float 丌丞一下丆丅丅丛丒; //Field offset: 0x1388
	internal bool 丁与丒下专丛丘东且; //Field offset: 0x138C
	internal bool 丕且丕丝丌万三丅不; //Field offset: 0x138D
	private Coroutine 丈丆东上丄丒丞东下; //Field offset: 0x1390
	private Coroutine 丆万丒业世丟专丟业; //Field offset: 0x1398
	private Coroutine 丒业丙丝丏丑丘丝丄; //Field offset: 0x13A0
	private Coroutine 下七丑业丁与业与丞; //Field offset: 0x13A8
	internal bool 丗世丅丄丕三丈专丏; //Field offset: 0x13B0
	internal bool 丒丘丘丁丅七下丑不; //Field offset: 0x13B1
	internal float 丕丐下万上世丈丗丂; //Field offset: 0x13B4
	internal float 上丅七万丙丈丆东且; //Field offset: 0x13B8
	internal float 丅丈七且丒丞丞丅丏; //Field offset: 0x13BC
	private Coroutine 丄丘丏丙丂业丐丗丛; //Field offset: 0x13C0
	private bool 丗不丏丒下丏丟不下; //Field offset: 0x13C8
	private bool 下东世上东丗不一丕; //Field offset: 0x13C9
	private float 丛丅丕丞一一丐丐丝; //Field offset: 0x13CC
	private List<东与一丈丄丅丒丟丁> 丙丒丗下丟专丒丌丒; //Field offset: 0x13D0
	internal bool 三丟业丞丟上丙且丌; //Field offset: 0x13D8
	private Coroutine 丐丁上东世丛丌下丌; //Field offset: 0x13E0
	internal float 丗丕丛丆且业丄丘丑; //Field offset: 0x13E8
	private int 丕且丛丗东丟丟丙丅; //Field offset: 0x13EC
	private int 丐丛三丐且丝一世丁; //Field offset: 0x13F0
	private Coroutine 丁且丕丂丂丞下三下; //Field offset: 0x13F8
	private bool 丟丂丐丏下一东世丌; //Field offset: 0x1400
	private string 业丛世丆业三与东丈; //Field offset: 0x1408
	private Coroutine 丐三万丙七丒且丅丞; //Field offset: 0x1410
	private FreezerRay[] 不东丆丟丂丄丑丌丙; //Field offset: 0x1418
	private WeaponSounds 丂丙丙万且丗丏丁丕; //Field offset: 0x1420
	private float 丂三世丗丌与与丐丌; //Field offset: 0x1428
	public SupportAimController aimController; //Field offset: 0x1430
	private float 丏丐且丁专丅上且下; //Field offset: 0x1438
	private float 七三东丆丝丆丟丆丙; //Field offset: 0x143C
	private float 世三上丁七一丒丌丗; //Field offset: 0x1440
	private bool 东丏丙丂丕丈丒与丂; //Field offset: 0x1444
	private bool 丙世丙丛专一七丂不; //Field offset: 0x1445
	private 不丑且丏丑且与丏丑 丂专丏丟丏丕丂丝且; //Field offset: 0x1448
	private float 东丁三丌专世丝万丕; //Field offset: 0x1450
	private bool 业丙丝业丅东不万丙; //Field offset: 0x1454
	private bool 丞丗丕丕丏丑东丛丑; //Field offset: 0x1455
	private bool 丌业丌丏丁丕丞丕丄; //Field offset: 0x1456
	private 丝丌一丆且丆丟丝丂 丑丂丅丟丘丐丏丙丕; //Field offset: 0x1458
	private 不三东丕丕丂丆丛丌 丐丟丄丗丕丐一丏丕; //Field offset: 0x1460
	private float 一丗上丏不丄业一丒; //Field offset: 0x1468
	private bool 七上丘丝专上丙丂丕; //Field offset: 0x146C
	public Player_move_c currentTargetMoveC; //Field offset: 0x1470
	[CompilerGenerated]
	private 东与一丈丄丅丒丟丁 <丌与丑七丂丈丌世丅>k__BackingField; //Field offset: 0x1478
	private Coroutine 东丙三业丐七丈丝丂; //Field offset: 0x1480

	internal event Action 丂丐丆丑丙丌丝丞与
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	public override event Action<丗世三且丑三上丂一> 七一丟下丛三丝七七
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action 七丞丟万下丒丄丁丞
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action<丟丏丝与丘七七丟丕> 丄丞丗丞与丞丞与丆
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal event Action<Boolean> 万专三丂丁下丙丙东
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal static event Action<Boolean> 丈丂丅丌丟万业专上
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal event Action 丈丞丑丐丟丘一丑上
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal static event Action 上丞丑丐丈专业丙丞
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal event EventHandler<EventArgs> 丌下不丌上万丛专丅
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal static event Action 丌不丈丏丅丂业不丝
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	public override event Action<丑丁七丟东丙三一专> 丗下七丗丗丞丐丈丙
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action<Player_move_c> 丕与不丞丆丞业丝东
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action 世七丐丙下丘丂七上
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action<PetInfo> 丙丄且丘专丌丏丑丁
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	public override event Action<丒丝丑七与丛丐万三> 业丁不世三丝丅丂丘
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event Action<String> 业丟丆且七丏丞丈与
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal static event Action<Int32> 丛下丑专丒丈东丙丈
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal event 丂一万一上丐丕不上 丛丏下业万业丁业上
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal static event Action<Single> 东万丕专丐丅丈与东
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<Player_move_c> 丟业丘业上丑与与丟
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	public GameObject 一七丅丑三世下丑丄
	{
		 get { } //Length: 30
	}

	private bool 一丆万丌万丕丛丛丆
	{
		private get { } //Length: 150
	}

	public override float 一丆上业东丕东与业
	{
		 get { } //Length: 9
	}

	internal float 一丆丝万丆丄丙丝丁
	{
		internal get { } //Length: 623
	}

	private bool 一下七上与一丞一丒
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	internal bool 一丌万丗世七丁七一
	{
		internal get { } //Length: 163
	}

	private GadgetAudioComponent 一丘丒且丁丘下七丗
	{
		private get { } //Length: 390
	}

	internal GameObject 一丘丕万丒万丈丈东
	{
		internal get { } //Length: 360
	}

	internal static int 一丞三东下专丞三世
	{
		internal get { } //Length: 102
	}

	public bool 丁丁丌一丐丅丙业业
	{
		 get { } //Length: 148
	}

	internal GameObject 丁丂丞业丂丕丙东丕
	{
		internal get { } //Length: 8
	}

	internal bool 丁万下不丑丑不丈丒
	{
		internal get { } //Length: 165
	}

	internal bool 丁丈丗丙丙业丝丕丛
	{
		internal get { } //Length: 185
	}

	public bool 丁上丛且且丟丏丁与
	{
		 get { } //Length: 148
	}

	public override bool 丁下七下丁丐丁丗丛
	{
		 get { } //Length: 3
	}

	internal BattleRoyalZoneChecker 丁丑万丐丟且业上万
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 丂丅上丑七三丘丒丟
	{
		internal get { } //Length: 568
	}

	internal TimedVisualEffect 丂丗万丗丁业丑丒一
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal float 丂世万专丏业丄丏丅
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private GameObject 丂丙且与丏丆丌一东
	{
		private get { } //Length: 8
		private set { } //Length: 188
	}

	public override Transform 丂丟丘丙丑上丈东丅
	{
		 get { } //Length: 8
	}

	internal GameObject 七丅丅一丟下丄丄丑
	{
		internal get { } //Length: 537
	}

	public Transform 七三丈丄丂丘丞丄丂
	{
		 get { } //Length: 30
	}

	internal BaseCamera 七丏不东万丂且丘下
	{
		internal get { } //Length: 45
	}

	private bool 七丐丄丒丂丟丐丗丞
	{
		private get { } //Length: 1061
	}

	public override Transform 七丑丅东丗业世世丌
	{
		 get { } //Length: 8
	}

	internal bool 七专丅丕与丝丘丁丈
	{
		internal get { } //Length: 19
	}

	internal GameObject 七世丟丆上专丞业丛
	{
		internal get { } //Length: 321
	}

	internal int 七丘丏不丈且与业一
	{
		internal get { } //Length: 7
		internal set { } //Length: 1697
	}

	internal static float 七丛专丑丘上世丕丆
	{
		internal get { } //Length: 366
	}

	internal int 丄丆丆丗丙丂丆丈丄
	{
		internal get { } //Length: 14
		internal set { } //Length: 72
	}

	public override Transform 丄下丐丆下下丗三丗
	{
		 get { } //Length: 8
	}

	public RoyaleAvatar 丄世丙丅丌丝不与世
	{
		 get { } //Length: 8
	}

	internal int 丄世丝丁业丑丕丑丆
	{
		internal get { } //Length: 14
	}

	internal AudioSource 丄丙下丒丞丁丄专丘
	{
		internal get { } //Length: 8
	}

	public Animation 丄东丙且东不七万业
	{
		 get { } //Length: 30
	}

	internal int 丄丝世丗丅丘且且丏
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Material 丅丄东不丐七丑丗且
	{
		private get { } //Length: 181
	}

	public SynhRotationWithGameObject 丅三丟丛丐三丘丘三
	{
		 get { } //Length: 30
	}

	private bool 丅丌丟东七丝丌且丑
	{
		private get { } //Length: 558
		private set { } //Length: 7
	}

	internal int 丅丐世丌一丐丒丘万
	{
		internal get { } //Length: 41
	}

	internal static bool 丅丙丈丏丛万丆万与
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal PlayerMechBody 丅丝丞世且丑七丕丅
	{
		internal get { } //Length: 257
	}

	internal GameObject 丅丟丏丐丄丌丟丙丅
	{
		internal get { } //Length: 318
	}

	private float 丆一丟丁东万丄丒丏
	{
		private get { } //Length: 64
	}

	internal bool 丆丂与专丐七与丈丌
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal bool 丆丅万且业东不上丏
	{
		internal get { } //Length: 8
		internal set { } //Length: 218
	}

	internal bool 丆万丘丕万世一万三
	{
		internal get { } //Length: 129
	}

	internal float 丆且丌丘东丆万丄丁
	{
		internal get { } //Length: 174
	}

	internal bool 丆业丄丞一丅丕丅丐
	{
		internal get { } //Length: 253
	}

	internal string 万丁万不丛东丝丐丈
	{
		internal get { } //Length: 8
	}

	public override Collider 万丅且业一丗业丆丄
	{
		 get { } //Length: 8
	}

	internal bool 万三东丄专丅丏万上
	{
		internal get { } //Length: 105
		internal set { } //Length: 124
	}

	internal BearMechBody 万下与丕一丄一丏丗
	{
		internal get { } //Length: 554
	}

	internal bool 万丌丝丕一三丗丄丐
	{
		internal get { } //Length: 8
	}

	internal float 万丏丝丏丄丒丁丁丐
	{
		internal get { } //Length: 32
		private set { } //Length: 265
	}

	internal bool 万丑丞一业丆一丒专
	{
		internal get { } //Length: 8
	}

	public override Vector3 万业丌丘一七三丝丒
	{
		 get { } //Length: 62
	}

	internal bool 万丞丅万丛丙丄东业
	{
		internal get { } //Length: 8
	}

	public float 丈一丝一七丐三丐东
	{
		 get { } //Length: 108
	}

	internal 丈丆丆丘丆业一丐不 丈丆丆丘丆业一丐不
	{
		internal get { } //Length: 106
	}

	public override bool 丈丈丛丝丝与丙丈丕
	{
		 get { } //Length: 165
	}

	public override bool 丈丏业丄丕丌七丗丝
	{
		 get { } //Length: 104
	}

	internal GameObject 丈丕丞且丗一万丝丗
	{
		internal get { } //Length: 357
	}

	internal GraffitiManager 丈业丑丗三与东丘与
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 三丈丁丒专丄丒丄丒
	{
		internal get { } //Length: 9
	}

	internal GameObject 三丒丘丂丘下丝且丐
	{
		internal get { } //Length: 357
	}

	public override 丑丅丕一丛万丁与丆 三丗丌丙三七丌下下
	{
		 get { } //Length: 25
	}

	internal 世专东丗丙业丝丁丙 三丘专东与丌丞丕丘
	{
		internal get { } //Length: 27
	}

	internal bool 三丛三与业与万万丆
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int 三丛与丆丞一三东丐
	{
		internal get { } //Length: 14
		internal set { } //Length: 72
	}

	public Transform 上万业丄业丝万丐丈
	{
		 get { } //Length: 8
	}

	internal bool 上与丙丞世万且丁且
	{
		internal get { } //Length: 8
		internal set { } //Length: 178
	}

	internal bool 上丙丑上丝三上七丅
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 上丛丌丌丟丂丒万七
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal PlayerMechBody 下丂丘丞丐丗丛丆丙
	{
		internal get { } //Length: 254
	}

	private bool 下丈丝丒丝丈丄丄丑
	{
		private get { } //Length: 395
	}

	internal bool 下丐丁丙上世万丏丝
	{
		internal get { } //Length: 102
	}

	internal 丁不上丒丝丏东丈丅 丌七世丙万且一上丗
	{
		internal get { } //Length: 134
	}

	private float 丌丄丄且丞丘丙丐且
	{
		private get { } //Length: 84
	}

	private Material 丌丅丏丁丈丐丞一丑
	{
		private get { } //Length: 315
		private set { } //Length: 287
	}

	internal bool 丌丅丞丒业丆丐世丐
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public GameObject 丌丆三丒丂丅三七丌
	{
		 get { } //Length: 30
	}

	internal bool 丌上一丝丅一万专丏
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丌丐上丟三丐丛丕丛
	{
		internal get { } //Length: 420
	}

	public AudioClip 丌专上三丕丂丂业丗
	{
		 get { } //Length: 30
	}

	internal PlayerMechBody 不下丆七丗且丝丆丒
	{
		internal get { } //Length: 254
	}

	internal bool 不丗专丒丂七三世世
	{
		internal get { } //Length: 141
	}

	internal float 不丘专丈丐丛丏三丂
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	public override Vector3 不丙丒七丌下丏丕丞
	{
		 get { } //Length: 179
	}

	public Transform 与一丆丟一七丝丁丙
	{
		 get { } //Length: 30
	}

	internal bool 与丅丟丄丒丄七丌东
	{
		internal get { } //Length: 113
	}

	private bool 与不业丞与丟丟丝下
	{
		private get { } //Length: 265
	}

	internal bool 与丙丟丈世丙上七业
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal bool 与业丆世丝丈丌丗丆
	{
		internal get { } //Length: 8
		internal set { } //Length: 13
	}

	internal float 与丝不丒丙丙万七丘
	{
		internal get { } //Length: 9
		internal set { } //Length: 184
	}

	internal Animation 丏上上三且丗与丐丆
	{
		internal get { } //Length: 173
	}

	internal PetEngine 丏与三丈专丂丑上丌
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 丏丑丐丒一三丞丟万
	{
		internal get { } //Length: 8
	}

	private bool 丏东丐丟丙丙丅一丁
	{
		private get { } //Length: 241
	}

	public override int 丐七下丞丂丆丏丐丙
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal int 丐丏一世三丞丘丙三
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool 丐丒丞丕上丒一丄七
	{
		private get { } //Length: 221
	}

	internal GameObject 丐丗丂世丕丄丝丏丄
	{
		internal get { } //Length: 360
	}

	public override Vector3 丐丗三丂上下丑丏三
	{
		 get { } //Length: 62
	}

	internal GameObject 丐丕丝丏丆专丈万专
	{
		internal get { } //Length: 357
	}

	public SkinnedMeshRenderer 丐丞丁世万丝七丐七
	{
		 get { } //Length: 30
	}

	public float 丑三丕丂丙一丙一东
	{
		 get { } //Length: 904
	}

	internal GameObject 丑下上丒丛丂丕世丂
	{
		internal get { } //Length: 345
	}

	private AudioSource 丑丙丄丈丛丞下丛丂
	{
		private get { } //Length: 191
	}

	internal int 丑丝丟上丗丒丆丌丆
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	internal static int 丒丂东东丑丟丁世丒
	{
		internal get { } //Length: 186
	}

	internal bool 丒下一且丌七丛丞丞
	{
		internal get { } //Length: 8
	}

	internal static int 丒丌丆三丝世丂东丕
	{
		internal get { } //Length: 522
	}

	internal bool 丒丌丑丅与丞与丙丛
	{
		internal get { } //Length: 8
	}

	internal PortalForPlayerController 丒不业丕七丐丕丅一
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal int 丒丑丐丗丑且七东丝
	{
		internal get { } //Length: 90
	}

	internal float 丒丙丝丏丝上丐丗丗
	{
		internal get { } //Length: 27
	}

	internal Transform 丒丟上不丏七七丈丏
	{
		internal get { } //Length: 8
	}

	internal bool 专丁丌且丙丗丁且丈
	{
		internal get { } //Length: 125
		internal set { } //Length: 89
	}

	internal Coroutine 专丂不丐上丈丌丌丏
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal 不三东丕丕丂丆丛丌 专丂业丑且丂不丗丑
	{
		internal get { } //Length: 8
		private set { } //Length: 156
	}

	internal int 专七丒丑东丂与丗丈
	{
		internal get { } //Length: 14
		internal set { } //Length: 15
	}

	private GameObject 专万与丏丂专丟丄丅
	{
		private get { } //Length: 208
	}

	internal bool 专上丂三且不万七丕
	{
		internal get { } //Length: 8
	}

	internal static bool 专丏三下三业不专东
	{
		internal get { } //Length: 82
		internal set { } //Length: 437
	}

	internal GameObject 专丏丐七丁上世丗与
	{
		internal get { } //Length: 360
	}

	internal float 专世丟丂丅下丑不与
	{
		internal get { } //Length: 32
		internal set { } //Length: 377
	}

	public override Vector3 专业三丛丅丆且下不
	{
		 get { } //Length: 62
	}

	private int 丗丅丞上丛且且丏丈
	{
		private get { } //Length: 1094
	}

	internal PlayerMechBody 丗丈丘丂丛丞丂七不
	{
		internal get { } //Length: 257
	}

	internal 丁不上丒丝丏东丈丅 丗下丒丄东丛七不丐
	{
		internal get { } //Length: 206
	}

	internal static bool 丗丌丈不世丞丕三万
	{
		internal get { } //Length: 357
	}

	internal bool 丗且丆丛且下丂一丏
	{
		internal get { } //Length: 187
	}

	internal int 丗业且丙丌专丛上丗
	{
		internal get { } //Length: 7
		internal set { } //Length: 184
	}

	private GameObject 且下上万专七丙丂世
	{
		private get { } //Length: 122
	}

	internal bool 且丗三丛丏丛下万与
	{
		internal get { } //Length: 500
	}

	internal WeaponContainer 且且且丛丂一丝上丂
	{
		internal get { } //Length: 8
	}

	internal Coroutine 且东一业万丌丁丅三
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal bool 丕一丈丒七丝丁世丛
	{
		internal get { } //Length: 8
	}

	internal bool 丕一丐丟丞丂万丂三
	{
		internal get { } //Length: 8
		internal set { } //Length: 217
	}

	public Vector3 丕下丙上丟丏丕丞丄
	{
		 get { } //Length: 1996
	}

	internal static bool 丕丌丏三丌七丑丕丏
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal Single[] 丕不不下专不丐丛三
	{
		internal get { } //Length: 8
	}

	internal WeaponSounds 丕不丘一丂丗丅丙业
	{
		[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
		internal get { } //Length: 261
		internal set { } //Length: 382
	}

	internal float 丕东上丆丅且丒丕丙
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal static float 丕东丕丞丌东丟丘丟
	{
		internal get { } //Length: 388
	}

	private bool 丕丟丐丄丁上上丗丘
	{
		private get { } //Length: 18
	}

	internal 世丄丂三东丂丄丘专 世丄丂三东丂丄丘专
	{
		internal get { } //Length: 106
	}

	internal float 世丄不丟一丁丟万丏
	{
		internal get { } //Length: 9
	}

	internal bool 世三丛专丈一丗丑业
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	public Animation 世上丂丝丄丄丆丁丛
	{
		 get { } //Length: 30
	}

	public override Collider 世不丛万丐不丅专丕
	{
		 get { } //Length: 8
	}

	internal Single[] 世丒丏不丛丞三三丝
	{
		internal get { } //Length: 8
	}

	public SkinnedMeshRenderer 世东丙专一丕丛丌丁
	{
		 get { } //Length: 30
	}

	private bool 世丟东与万丁丏丏丆
	{
		private get { } //Length: 492
	}

	internal GameObject 丘丁丈丕丆三丁不上
	{
		internal get { } //Length: 321
	}

	internal Animation 丘丂丗丅上丗不不业
	{
		internal get { } //Length: 134
	}

	public override float 丘与丅丗丞上下丌万
	{
		 get { } //Length: 46
	}

	internal bool 丘与下不丌丞丄丒丐
	{
		internal get { } //Length: 8
		internal set { } //Length: 780
	}

	internal bool 丘丑丙东丙丝丄上万
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal GameObject 丘专丒丟丌与上丑上
	{
		internal get { } //Length: 357
	}

	internal static float 丘丕东丙丄万且丐业
	{
		internal get { } //Length: 366
	}

	internal int 丘东丗丁丝丁东下丘
	{
		internal get { } //Length: 7
	}

	internal 丙一丒丄丂丈与东不 丙一丒丄丂丈与东不
	{
		internal get { } //Length: 8
	}

	public override Collider 丙丄丑东丝丒专丑丐
	{
		 get { } //Length: 8
	}

	private short 丙丆丆丕东丑且七与
	{
		private get { } //Length: 6
	}

	internal List<ParticleSystem> 丙丆不丟丐丏上东专
	{
		internal get { } //Length: 160
	}

	internal int 丙丈丙万丐丑丘丁丙
	{
		internal get { } //Length: 7
		internal set { } //Length: 184
	}

	internal WeaponSounds 丙三不丅丝丘丗东不
	{
		internal get { } //Length: 134
	}

	internal ImpactReceiver 丙丑丁与丐丝丞不丌
	{
		internal get { } //Length: 194
	}

	private Material 丙丒丈丑丄业丝三丈
	{
		private get { } //Length: 181
	}

	internal float 丙丗上丒丗丅东丄丗
	{
		internal get { } //Length: 9
	}

	private AudioSource 丙丛业丅丕丕丏丟丌
	{
		private get { } //Length: 305
	}

	public float 丙丞业业丈丘不丗丞
	{
		 get { } //Length: 216
	}

	internal bool 业丂丟一丄专丗丙丏
	{
		internal get { } //Length: 253
	}

	internal GliderSettings 业丅丙丕三丒东东丂
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal GameObject 业丆丑丈丛与丒上丘
	{
		internal get { } //Length: 342
	}

	private float 业丏七丐丈东业世业
	{
		private get { } //Length: 372
	}

	internal float 业丏丟丅丁丐丗世七
	{
		internal get { } //Length: 9
		internal set { } //Length: 9
	}

	internal GameObject 业丐一丈三三下丝丞
	{
		internal get { } //Length: 357
	}

	internal GameObject 业丕丕丏且丝七三丟
	{
		internal get { } //Length: 360
	}

	internal 业丙丗丐丕丌不三丐 业丙丗丐丕丌不三丐
	{
		internal get { } //Length: 106
	}

	internal 东与一丈丄丅丒丟丁 丛与与丞丅与丛丗世
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 丛专一丙丝丐丅丅丁
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal GameObject 丛丛东丟丁丕丏不与
	{
		internal get { } //Length: 360
	}

	public bool 丛丝丒丂不丞丕丘三
	{
		 get { } //Length: 8
		 set { } //Length: 766
	}

	private bool 丛丝丘专丛丁三丟丌
	{
		private get { } //Length: 891
	}

	internal float 东上丟丟丌丏丘专不
	{
		internal get { } //Length: 241
	}

	internal float 东下一丏且丑丅下且
	{
		internal get { } //Length: 9
	}

	internal Transform 东丏丆且丘专丛丅丒
	{
		internal get { } //Length: 54
	}

	internal GameObject 东且丞不下丐丒下一
	{
		internal get { } //Length: 357
	}

	internal Pauser 东世丆丄下与丏专一
	{
		internal get { } //Length: 8
	}

	internal GameObject 东丞丆丆万丙丛丝一
	{
		internal get { } //Length: 321
	}

	internal 万专不丅七丂丁下丈 丝一世世丐上丘丌丛
	{
		internal get { } //Length: 8
	}

	internal bool 丝丁且丂丙业东不丝
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal bool 丝上世且丙七丏世丘
	{
		internal get { } //Length: 89
	}

	public float 丝与世丈丂东丐丆万
	{
		 get { } //Length: 108
	}

	internal Transform 丝丕专丆丁且丆丛万
	{
		internal get { } //Length: 8
	}

	internal GameObject 丝丝世丁不丕丒世丂
	{
		internal get { } //Length: 360
	}

	internal PlayerMechBody 丞丂丘不三丌万业丁
	{
		internal get { } //Length: 257
	}

	public private GameObject 丞万丄且上七丂丛丌
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GameObject 丞上丙一丗丕丂且且
	{
		 get { } //Length: 30
	}

	internal float 丞丏丒丈丏丑丘业丑
	{
		internal get { } //Length: 32
		internal set { } //Length: 33
	}

	internal WeaponManager 丞丗业一不丈丞与万
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal PlayerMechBody 丞丘丘丗不万专东东
	{
		internal get { } //Length: 329
	}

	public float 丟丏丒丏丗丘业万丒
	{
		 get { } //Length: 216
	}

	internal bool 丟丕一丐丞丞丛丁一
	{
		internal get { } //Length: 22
	}

	internal GameObject 丟丝丂丗与丆丙丝丆
	{
		internal get { } //Length: 360
	}

	private static Player_move_c() { }

	internal Player_move_c() { }

	public void ActivateRedLightExplosion() { }

	public void ActivateWeaponReloadExplosion(string 下丙丒万丅业丌丅不) { }

	[CompilerGenerated]
	public override void add_OnDamagedByMe(Action<丑丁七丟东丙三一专> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void add_OnHealedByMe(Action<丒丝丑七与丛丐万三> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void add_OnHidedFromView(Action<丗世三且丑三上丂一> 丞丟丟上七丗不下丐) { }

	private void Awake() { }

	public void BoostKiller() { }

	public void CharGiveWeapon(int 丟丝万丏丟丑丈丗业) { }

	public void CheckDamageBoostForHeadshotKillStatic() { }

	public bool CheckPassengerInCar() { }

	public void ExtractionGiveWeapon(int 丟丝万丏丟丑丈丗业) { }

	private void FixedUpdate() { }

	public void GadgetHandsEffectStartFire(float 丄专丄世与与丆丏丙) { }

	public override Collider get_aimCollider() { }

	public Vector3 get_bazookaPointShoot() { }

	public Transform get_bearHeadColliderPivot() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_BotTargetAimCenter() { }

	public override float get_BotTargetCurrentSpeed() { }

	public override bool get_BotTargetIsDead() { }

	public override 丑丅丕一丛万丁与丆 get_BotTargetMeaning() { }

	[CompilerGenerated]
	public override int get_BotTargetPriority() { }

	public override Transform get_BotTargetTransform() { }

	public override Vector3 get_BotTargetVelocity() { }

	public float get_charDmgCoef() { }

	public float get_charHeadshotCoef() { }

	public RoyaleAvatar get_CurrentRoyaleAvatar() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override float get_DamageIndicationHeightOffset() { }

	public float get_getCurrentMultiplicatorDamageCoeff() { }

	public float get_getCurrentMultiplicatorHpCoeff() { }

	public override Collider get_headAimCollider() { }

	public bool get_isAimedByPlayer() { }

	public override bool get_IsAiming() { }

	public bool get_isCurrentWeaponCharMain() { }

	public bool get_isCurrentWeaponCharSecond() { }

	public override bool get_isTargetDead() { }

	public AudioClip get_mechBearActivSound() { }

	public GameObject get_mechBearBody() { }

	public Animation get_mechBearBodyAnimation() { }

	public SkinnedMeshRenderer get_mechBearBodyRenderer() { }

	public SkinnedMeshRenderer get_mechBearHandRenderer() { }

	public GameObject get_mechBearHands() { }

	public SynhRotationWithGameObject get_mechBearSyncRot() { }

	public Transform get_MechHeadTransform() { }

	public float get_myScoreMultiplicatorProgress() { }

	public Transform get_myTransform() { }

	public override Vector3 get_MyTransformPosition() { }

	public override Transform get_SumDamagesIndicatorPlaceHolder() { }

	public override Transform get_targetTransform() { }

	[CompilerGenerated]
	public GameObject get_TeammateShieldEffect() { }

	public Animation get_wingsBearAnimation() { }

	public GameObject get_wingsPointBear() { }

	public float GetAutoFireDistance() { }

	public int GetNumShootInDouble() { }

	public int GetNumShootInDoubleWithoutChange() { }

	[IteratorStateMachine(typeof(丑丈专丞丌丞世丑丒))]
	public IEnumerable GrenadeStartFire(float 丄专丄世与与丆丏丙) { }

	public void HideScoresAndKillStreak() { }

	public bool IsTargetBehindThickWall(Transform 下丑丞丛丛丏世丐丆, float 丏丘丛专丒丛丙丑丑) { }

	public void MakeInvisibleForSeconds(float 丑世万丝与上七丗丗) { }

	public void MakeInvisibleForSecondsLocal(float 丑世万丝与上七丗丗) { }

	public void MakeInvisibleForSecondsRPC(float 丑世万丝与上七丗丗) { }

	public void MaxBackpackAmmo() { }

	internal void OnApplicationPause(bool 且丞且丄丂东一且丏) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	internal void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public override void RegisterTargetForBot() { }

	[CompilerGenerated]
	public override void remove_OnDamagedByMe(Action<丑丁七丟东丙三一专> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void remove_OnHealedByMe(Action<丒丝丑七与丛丐万三> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void remove_OnHidedFromView(Action<丗世三且丑三上丂一> 丞丟丟上七丗不下丐) { }

	public void SendChat(string 三上上丒东丘丝一丅, bool 丙丕丅七丙一业丝丆, string 丆丙丂业与丆丞丏丑) { }

	public void SendPortalOnline(int 且丝东万丘丛丞上专, Vector3 三三丟丝丕丝上丕专, Quaternion 丞与丘丈丈丗丌丟丑, int 东上一丝不丌世且三, bool 世七丗且丕丑丞丐不 = false) { }

	public void SendWantedExtraction(bool 丟世丞业丗不丏丂与, 丆与丘万丌丒丒丌丁 万上与丗丏丒且丁丐) { }

	public void SendWantedExtraction(bool 丟世丞业丗不丏丂与, PhotonTargets 丑世万丝与上七丗丗) { }

	[CompilerGenerated]
	public void set_BotTargetPriority(int 丞丟丟上七丗不下丐) { }

	public void set_isAimedByPlayer(bool 丞丟丟上七丗不下丐) { }

	public void SetDefaultAnimatorController() { }

	public void SetPortalRPC(int 一与不丞丐下丌上丌, int 且丝东万丘丛丞上专, Vector3 三三丟丝丕丝上丕专, Quaternion 丞与丘丈丈丗丌丟丑, int 东上一丝不丌世且三, bool 世七丗且丕丑丞丐不 = false) { }

	public void SetPortalRPC(int 一与不丞丐下丌上丌, int 且丝东万丘丛丞上专, Vector3 三三丟丝丕丝上丕专, Quaternion 丞与丘丈丈丗丌丟丑) { }

	public void SetRoyaleAvatarToPlayerBody() { }

	public void SetThermalVisible(bool 专丂丘与下丕专一东) { }

	public void ShowChat() { }

	[IteratorStateMachine(typeof(丄丄万丅丟丕丒丂万))]
	private IEnumerator Start() { }

	public void SuperShootEnd() { }

	public void SyncCountKillsOnWeaponRPC() { }

	public void SyncGadgetReflectorCoeff() { }

	public void SyncTeammateRegenByMe(丑丙丑丌丕丝丄丌专 丕丟与丘丕七丏万丆) { }

	public void TrySetLandingTrails() { }

	public void TryThrowCurrentGadget() { }

	public override void UnregisterTargetForBot() { }

	private void Update() { }

	public void UpdateAvatarVisuals() { }

	public void UpdateBackpackAmmo() { }

	public void UpdateRoyaleAvatarBackElementsVision() { }

	internal Transform 一一下丂丒业东丅丕() { }

	internal void 一丂丏且丌丛七业丟(bool 丘丄丌丂丒与丟万下, float 下一且下业丂丂丄丌 = 0, float 丞丐丞丕丙丟丐专丛 = 0) { }

	[CompilerGenerated]
	private void 一七三七一丘丞三丂() { }

	private bool 一丄万一丟丁下丟丗() { }

	internal void 一丄丕不万下丑丆世(丆与丘万丌丒丒丌丁 丑与丆丟丂不丕丝丕, 丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, EffectAdditionalOptions 与丞万丏万丝丟丟丙) { }

	private void 一万七丟世丛丘丑丗(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 一丈业上业丏且七丝() { }

	internal void 一三丄下丒丝东丁下(GameObject 一东丂三业不丕上丅) { }

	internal bool 一三丝丄丟专业丙丌() { }

	internal Transform 一上丈业丒专世丘三() { }

	private void 一上不丁上丝丟丕丄() { }

	private void 一上丏丟丈东东丂丗(bool 下丛万丄丈一丗丘丕, float 丞丟丟上七丗不下丐) { }

	internal bool 一下丁丁专七丘丁丗(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅) { }

	private void 一下丏丁丕丕不七丒(int 丗丆世丂不丁且丄专, int 丏与三丏丂三上世丘) { }

	private void 一下专东七丄不丄下() { }

	[IteratorStateMachine(typeof(东世下东丘三万三丙))]
	private IEnumerable 一下专东七丄不丄下(float 丄专丄世与与丆丏丙) { }

	private bool 一不丒丄与丄丟丕与(丁上且丏丕东丆丟不 丂东一上丗三丞专下, int 丒丂一一不不丂丒专) { }

	private void 一不世丌丅丁丄七专(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕, bool 丆丁丛业丄丞丒丗丆) { }

	private void 一丏专丆丛三一丈七() { }

	internal void 一丐丘丙与下丄专世(GameObject 下丑丞丛丛丏世丐丆, float 丗丁丏丕丒丗丟丆丝, float 丂丂丙丅专丛丞丟世) { }

	internal void 一丐丘丙与下丄专世(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 丗丁丏丕丒丗丟丆丝, float 丂丂丙丅专丛丞丟世) { }

	internal void 一丑丆丘万一丘下世(int 一丛丈不丟东丈丈且, string 丑丑丌丄世不丟且丘) { }

	private void 一丑业丗丆专丁上丝(float 丝丛丂丟丐万与丈丂, byte 业丒丁一丗上丑丛与, byte 东专一上东不一丘丝, byte 且专丙丄丅丗一万万, Vector3 丁丗丑世丄丑丄丛丁) { }

	internal void 一丑业丗丆专丁上丝(float 丝丛丂丟丐万与丈丂, byte 业丒丁一丗上丑丛与, byte 东专一上东不一丘丝, byte 且专丙丄丅丗一万万) { }

	private void 一丑业丗丆专丁上丝(float 丝丛丂丟丐万与丈丂, byte 业丒丁一丗上丑丛与, byte 东专一上东不一丘丝, byte 且专丙丄丅丗一万万, byte 丕丝与丐一专丏丑丂, int 丝世上丁与丕不专丘, string 丄万上丆与丘且一丆) { }

	internal void 一丑业丗丆专丁上丝(float 丝丛丂丟丐万与丈丂, byte 业丒丁一丗上丑丛与, byte 东专一上东不一丘丝, byte 且专丙丄丅丗一万万, byte 丕丝与丐一专丏丑丂, int 丝世上丁与丕不专丘, short 业七丛丕万丑丈且丌) { }

	internal void 一丒丈三上丑丄丗业(bool 丘丄丌丂丒与丟万下, int 且与丂业丁丂丑且丂, int 丕丟丗不丁下丂不丄 = 0) { }

	internal bool 一丒丐东丈丘世丝丕() { }

	internal void 一专丌丛不专丈丌丐() { }

	private void 一世七世丕丈丅丅丆() { }

	private void 一世丅丁丈丙丂东丏(int 丏丛七专三丕丆世一) { }

	internal bool 一世丐世丘丒丛丌且(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	[CompilerGenerated]
	private void 一世丝丘丟丕丑且业() { }

	internal float 一丘丒丕丐丑丄丏与() { }

	internal bool 一丘专七世丑丝丁丐() { }

	[CompilerGenerated]
	private void 一丘丟丈丁丘丂业丟(float 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(下且业世不丌丂丈丘))]
	private IEnumerator 一丙丛丟丛世东与不(float 丄专丄世与与丆丏丙, Vector3 丒一与丁丆丒不丌东) { }

	private bool 一业万丁丒丑丌东丘(WeaponSounds 世世丈下丆丟丆业下) { }

	internal int 一东丈不丑且丏且与() { }

	private void 一东丕丕丛世丑丟丟() { }

	private Material 一丝丐上丞丆丛丏万() { }

	private void 一丟丂丟丑丗丅万丒() { }

	private void 丁一丘丐丁丒不丝万(int 万丙丝东丕丌丐丐丕, float 丄专丄世与与丆丏丙) { }

	private void 丁丁万丟万且丗丆丞() { }

	private void 丁丁丐世丗丑丄丁丛(float 万且东世丅丙丆丄七, float 东业三下丞丌且一专) { }

	private void 丁丂七专不东不世专() { }

	internal bool 丁七下且丕丐专东业(Vector3 丒丂丅与与丂世丁丞, 不三东丕丕丂丆丛丌 丈丏丐丈丑丘丌丟下) { }

	private void 丁丄丄不上丙丅丒丂() { }

	private bool 丁丄丘三丌丛业丒业() { }

	[CompilerGenerated]
	internal static void 丁丅七三丘三业不上(Action<Single> 丞丟丟上七丗不下丐) { }

	internal void 丁丅丑丄专丏丘业且() { }

	internal void 丁丆一丝三上丒丆与(bool 下丛万丄丈一丗丘丕, float 丂世丌丄上丑专下一 = 1, float 丘丂丞丙专专一丙不 = 0) { }

	internal void 丁丆丝丌丗丒丆业丙(float 不丈丏丞且丑丕东丕, float 上丆丗丙丐丘丅丄丈, int 且丒一万丕丑丄丕丏, int 世东下丑丙万与丞丐, 丛业丙丐与且万丒万 丏丂不与三丏丞不不) { }

	private void 丁丆丟万东万且丗上() { }

	internal GameObject 丁丈不世丄万不万丛() { }

	[CompilerGenerated]
	internal 东与一丈丄丅丒丟丁 丁丈丐丙丗丘专东且() { }

	internal void 丁上下上丞世万丌万(int 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(与丙丛下丆丒丆丅丐))]
	private IEnumerable 丁丌丂业丒丝一丄丝() { }

	internal void 丁丌丒丏不不丟上专() { }

	private void 丁不丂丝丁丄丘丁七(float 丄专丄世与与丆丏丙) { }

	internal void 丁不丅丒丄不丁丄且(string 东丝丅丒专东丂丒与, int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘, int 丏不万丝东上丅上丙, EffectAdditionalOptions 与丞万丏万丝丟丟丙 = null) { }

	internal bool 丁不丝业一丞业丏丕(WeaponSounds 世世丈下丆丟丆业下, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三) { }

	private void 丁丏丝上丁丒下丞丅() { }

	internal void 丁丐丑丅上三丘与丕(string 丐下丄丆丏世丁一一) { }

	private void 丁丑丘丟下丆丂不下(int 丛世丑丘丆上世丌三, int 三丂下丘丑丞丞丈三) { }

	private void 丁丑丟三丒丌万丘且(string 丈丘不不且业七丏丏) { }

	private void 丁丒上丘一丂丝丒下(string 丘七丕世丞东专丝丕) { }

	private void 丁丒上丘一丂丝丒下(string 丘七丕世丞东专丝丕, int 丙七丘专上丑丄丆丌) { }

	internal float 丁丒丗丈三业丝三丝() { }

	internal bool 丁丗丌东三专一丆丝(东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄) { }

	[CompilerGenerated]
	internal static void 丁且丑丛业丈丝世不(Action<Single> 丞丟丟上七丗不下丐) { }

	internal void 丁丕丆丘丄丗丗丈丌(bool 丟上丙丅丆丟丛丐丑, bool 且下丙业业专三七丑 = false) { }

	internal void 丁丕世三丝一专丛世(WeaponSounds 丞丟丟上七丗不下丐) { }

	private bool 丁丘万丗不丞丙且丑() { }

	internal void 丁丙丟七一丄且与丞(专下丕万丙丘下丘丙 丙丐丒且丈不万不丗, Vector3 丟不丐三且丒且丙丕, float 丞万丁丄上下不丑丞, float 世不丌丗且丗丁不三, float 东丂丆业且丝丗三丒 = 0, bool 丐丒丒不万丘丏一丏 = false) { }

	internal void 丁业丗丒丄丁丛丐下(string 丆万七世丈丕丏世丒, string 万丒丄丕七丆丏丅丑 = null) { }

	internal void 丁东不丂丕且丄丈丞() { }

	private void 丁丝下一七丐丞世丝(Rocket 丈丞丘下丟丈专丑丄, bool 业万丗一一丙丁七一) { }

	private void 丁丝不与丟丗不丈丄(且业万世专丟世业丁 专万丁丌且丌万丟丘, 东丏丘世丏三丐三丘 丝丛业丅丄且丏丑丏, int 丁专丝丆丈丒丁丒丐) { }

	internal bool 丁丞世一七丄丘丏丑() { }

	private void 丂一丘丂丟七东丕丐() { }

	internal void 丂丁上丂丙专丞东东() { }

	internal void 丂丁丝丘丙三世丄丄(bool 丄丌万一专丁丆丕丄) { }

	internal void 丂丂三上丟丛丝万丐(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 丌丝丛与丛下丂丝三, float 丗丕丛丆且业丄丘丑) { }

	internal void 丂丂三上丟丛丝万丐(GameObject 下丑丞丛丛丏世丐丆, float 丌丝丛与丛下丂丝三, float 丗丕丛丆且业丄丘丑) { }

	internal int 丂丂丑丂丛丝丄上丝(int 丝下丙丁丒下丛下丁) { }

	private bool 丂丂丙丝丞丛丒不世() { }

	internal bool 丂七丅专不一丌丆不() { }

	internal void 丂丄业丂丐丈丒三一(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 业三万丌一丞丝丞丘, 丄与下丞下下丄丏丟 丕丅丄丁专业丂丆丂) { }

	private void 丂丅业丛丆世丐丆丈(string 丄万上丆与丘且一丆, int 一丑丁世专东丂丛丄) { }

	internal void 丂丆七丐丗丛丒丂丗(bool 专丗万丆丞万丈丄与, 且业丏与七丘东丝丞 丘下世丘丏与丒下丕 = 0) { }

	[IteratorStateMachine(typeof(丝东丏东丆一丂七万))]
	private IEnumerator 丂万且丒世东丒丄丁(float 下万丌丘丈丂世丕一) { }

	internal bool 丂丈丄丌丄丛丁七丅(丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘, RaycastHit 丟丆且丛丁且丏丄丈, float 丂下丌丕丟上丞万丌 = 1, bool 丂丕业丌丏下丗丌丅 = false, int 与丕世丕下丄丏与丗 = 0) { }

	[CompilerGenerated]
	private void 丂下七丗不丅丄丕世() { }

	internal IEnumerator 丂下丄专丒丙三丒丕() { }

	internal PlayerMechBody 丂丌业丈业专且丐丌() { }

	[CompilerGenerated]
	internal int 丂不丌丈丂丕业上丙() { }

	internal void 丂与丌丂七丌丅东专() { }

	private 丙丝上专业专下丛丁 丂与丝丞丑丘丌丐三() { }

	private void 丂丏与且三丞三丂丄(string 上丞业丒下且丙丗专) { }

	private void 丂丏丒上万丒一丄丁(int 丝世上丁与丕不专丘, int 丕专丏丛丆丁丑业丌, string 丄万上丆与丘且一丆, int 丕丝与丐一专丏丑丂, bool 且丗丐丗万且且东丅 = false) { }

	internal void 丂专丏丝东丑丑业丝(string 丘七丕世丞东专丝丕, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌 = 1) { }

	private void 丂丘东业万不丌丄丐() { }

	private void 丂丘东业万不丌丄丐(int 万丙丝东丕丌丐丐丕) { }

	internal bool 丂丙丆业丕下丗下下() { }

	private void 丂丙不丌丝丒不丞丒() { }

	private void 丂丙丙丈专丑万丄上() { }

	internal Coroutine 丂业东世且丑丅下丆() { }

	private void 丂业丝丁丁丏与丐不(丄与下丞下下丄丏丟 万丙丐万世丕丗三丞, bool 东丂下丁丕丆丄一丒) { }

	private void 丂业丝丙三丐丘不与() { }

	private bool 丂丛与不丂上丈业丂() { }

	[IteratorStateMachine(typeof(不丝上不丕专丅三丌))]
	private IEnumerable 丂丛丟丑丌不丆万丗() { }

	internal Transform 丂丝东东万丏万丒丕() { }

	private string 丂丟丘丄丂东丝丏丝(丏业丑丒丝丝丟与与 且丐丘丝丆丙万丕且) { }

	internal bool 七一丙丏丟业丟丂丞(丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘, RaycastHit 丅丞下三丝丕万丙三) { }

	[IteratorStateMachine(typeof(丄世七丑与东世丌丁))]
	private IEnumerable 七一丙丘东丒丌丞七(string 丘七丕世丞东专丝丕, string 丆一七丙东丅丅丄一, int 一丑丁世专东丂丛丄) { }

	internal void 七丁丙丏丘且丕丙丁(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 七丂丄与丗东丏三丝(int 丙丌上且七万专丆专) { }

	[IteratorStateMachine(typeof(丘一丗万一东丘丕丈))]
	private IEnumerator 七丂万丆丕丗丌丈专(int 一丆丏丙丟丒不丆世) { }

	internal int 七丄七丛且丗丅丝丄() { }

	private void 七丅丆专丆一且丞丗(bool 丞丟丟上七丗不下丐) { }

	internal int 七丅丙丟丕万万丝丘() { }

	internal bool 七丆丁丄丒丛专丛丈(Ray 三且丑丆丞与丄丕上, out RaycastHit 丈丅丟丛与一与不丝, float 业下不三丐上丘丈万, int 丞专丘七丟丙与丘丆, 七丂三专丈七丈不丑 与丞丒与三丂丛丈万) { }

	private void 七三丘世上丐万一丄() { }

	internal bool 七上丆丆丙丗七一一() { }

	private void 七下专丈丙丁丝丈丕() { }

	private void 七下专丈丙丁丝丈丕(丆与丘万丌丒丒丌丁 上丑下专丙专专丂丙) { }

	internal bool 七与丌上业丄丁丂上(Vector3 丞与且丕丕丌丕丙丒, out RaycastHit 丅丞下三丝丕万丙三) { }

	internal void 七与丑下丘且丄丅丑() { }

	internal void 七丏一丕不丑与不专(bool 丞丟丟上七丗不下丐) { }

	private bool 七丑丙万一东丌丙丆(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 七丒世丑专丗丝丁丞(东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	private void 七专下上不丞世一且(string 丟丝万丏丟丑丈丗业) { }

	private void 七专下下东丄专丙丙(且业丏与七丘东丝丞 业丒丁一丗上丑丛与, 丌丟丏丌世丆与且丌 一万东丅丅且世丕专, 丒丅丝丂丅丆与不七 上丆丙不丏丝一丅丗, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, string 丄万上丆与丘且一丆, int 丛三丏一丙丗东且丆) { }

	[CompilerGenerated]
	internal void 七且丕丙上丞不丐丐(Action<Boolean> 丞丟丟上七丗不下丐) { }

	internal void 七世丛上丗下丈丄与() { }

	internal void 七东丂丆与一丗丙丘(丅丕一丙丙东三丅丞 丂丟丌丙七丛丐丒丘 = null) { }

	private void 七东不丁丈丌丆丟丙() { }

	private GadgetAudioComponent 七丞丆丈丕下丆丄丆() { }

	internal void 七丟丘丅世丒丌丞丕() { }

	internal static void 丄一丌三丟世万七丐(GameObject 且丄丐丄丒丌东丙万, Texture 丘且七丂上与丌丗丒, GameObject[] 专不丝丑万与万不专) { }

	internal static int 丄一丏业与丝丞丞丈() { }

	private void 丄一丗世丆专丘七上() { }

	private void 丄一丟丑下丏丈万上(bool 丈丅丘丈丏且东下丑, float 与且丛万万丗丗丑丕 = 0, bool 丒七丁丘三丌下丝丛 = false, float 丛丛万丂丌上丅丕万 = 0) { }

	internal void 丄丁不丙专丐丄丟丅(bool 丕丏丝丐丅丞万丗丁 = false) { }

	[IteratorStateMachine(typeof(七丅丈丛一且丛丟丁))]
	private IEnumerable 丄七不丗世丗丏上丑() { }

	private void 丄七且丁丄丗万丕丁(不三东丕丕丂丆丛丌 丞丟丟上七丗不下丐) { }

	internal void 丄七丛业东七不丆丁(float 丗丄丆丏丏丙丂业一, 丅丒东东丌丏七丏丌 与七万丘且上丅丘丌) { }

	private void 丄七丞业丝丟专丑七(float 丙世上丂业万丅丝丛, 丌丟丏丌世丆与且丌 一万东丅丅且世丕专, 丒丅丝丂丅丆与不七 上丆丙不丏丝一丅丗, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, string 世世丈下丆丟丆业下, int 丝世上丁与丕不专丘) { }

	private float 丄丄丒东丈业丌丝下(float 丝上丏一与丘丅丞丈) { }

	internal int 丄丅丈丘丅丞丁上丟() { }

	[CompilerGenerated]
	private void 丄丅专丅丙七下丝丂(PetEngine 丞丟丟上七丗不下丐) { }

	private void 丄丅东且业专丆丂下() { }

	internal void 丄丆下丌丛七丑与与(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 丌丝丛与丛下丂丝三, float 丗丕丛丆且业丄丘丑) { }

	private static bool 丄丆不丒丐世丏丈世(int 世丑丙专东世七丑丘) { }

	internal void 丄丆丕三丁东丁丅丘() { }

	internal void 丄丆丘专一丒与万与(int 丞丟丟上七丗不下丐) { }

	private void 丄丈丑万不丟业不一() { }

	[CompilerGenerated]
	internal void 丄丈丗丙丂丙丅丁上(丂一万一上丐丕不上 丞丟丟上七丗不下丐) { }

	private void 丄丈东丝丈不丈不不() { }

	internal void 丄三丈业丐丟丝丌七(bool 丄丆丟专丞且东丛丟, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	[IteratorStateMachine(typeof(且丂丕丞丅丁丐丛丈))]
	private IEnumerable 丄上下一与丝丆丑且(WeaponSounds 世世丈下丆丟丆业下) { }

	private void 丄上丒丂世丕丈与丏(ItemRecord 丄丐丛一丅丏业丑上) { }

	internal int 丄上世专丆一丈丝丐() { }

	internal IEnumerator 丄下丟丐丂丂东丐一(bool 业万丗一一丙丁七一, WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 丄丌丈上丐丞万与丄() { }

	internal void 丄丌下三丝丝一丛丅(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 三专世丙专丙丒下且) { }

	internal void 丄丌下丕专丈丟丄丏(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 丄不丗专丝丟丂东一(bool 下丛万丄丈一丗丘丕) { }

	private void 丄丏丄丁丂与下丟万() { }

	private void 丄丏上丁丄丒丘丛且(string 三上上丒东丘丝一丅) { }

	private void 丄丐丆丙七丒丙丂一(float 与丂与丁丕且丘丕万) { }

	private void 丄丒丅丐丆上丙丄东(Vector3 丘丞丝丞丐丆东三丆, string 丄专东丛三丈与丛世, float 业下一丂丆与丂下丞) { }

	private void 丄专丙一业丟且丄且() { }

	internal void 丄丗丅上与丁丑丅丂(string 上丝丑一丙丝七丘一) { }

	internal void 丄丗与丗丙丗万丛丑(Rocket 丅七与丆七丐万丒下 = null, float 丄专丄世与与丆丏丙 = -1) { }

	private void 丄丗丑丆三丛专万下(bool 丒丞七丗业丛丞丅丆) { }

	[CompilerGenerated]
	internal bool 丄且万丂丄且下下一() { }

	private void 丄且丕丆下业且不且() { }

	private void 丄丕东专七不丄丆丛(CategoryNames 一丆丘丑丁一与丄七, string 东万丗丑业且丅七丐) { }

	[CompilerGenerated]
	private void 丄世不丘七万丕丂丏(BattleRoyalZoneChecker 丞丟丟上七丗不下丐) { }

	private void 丄丘丂万世东丑丈不(bool 业丁与丑丄丘丑东丌, bool 下丈丆丒丄丕丁东丟, 不三东丕丕丂丆丛丌 业不丈丙丙丁不业业 = null) { }

	internal void 丄丘下上丗万丝世丅() { }

	[IteratorStateMachine(typeof(上丁东万丄下丐丛丏))]
	internal IEnumerator 丄丘业丕且丁七丕丙() { }

	internal void 丄丙一与不丁丝丞专() { }

	internal void 丄业丆丈不东与七与(string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙, int 下丕丕下丕丌丑丂丝) { }

	internal void 丄业丆丈不东与七与(东丏丘世丏三丐三丘 丌丘丆丘东丆一丂丌, int 且丌丑丟丟一世不丙, int 下丕丕下丕丌丑丂丝) { }

	internal void 丄丝丙丕丗三不且丙(FreezerRay 三且丑丆丞与丄丕上) { }

	internal bool 丄丞丟丌业丆丄与丐() { }

	internal void 丅一丆三丐丙丂丞上(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal PlayerMechBody 丅丅丂世丈丂丏万丑() { }

	internal void 丅丅丐丏下与丟丙丁(Player_move_c 丝丆丈丌丟丄丑下丌, string 东丝丅丒专东丂丒与, float 与丒丘一丌不万万丘) { }

	private void 丅丅丝丑三丅上丄丂(且业丏与七丘东丝丞 业丒丁一丗上丑丛与, bool 丘丞丆丝世丛丝与一 = false) { }

	private void 丅丆业丟丞七丕丒丕(float 下与丏世丝万世丈不, byte 与七万丘且上丅丘丌) { }

	private void 丅三世与世且三丑万(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕) { }

	internal void 丅上丌丁万世丟七一() { }

	private void 丅上与下丙丞业丞万(Material 万东专世七业与丞七) { }

	private void 丅上丝专丝上丑丌与() { }

	private void 丅丌七下丗丘丞丆丘() { }

	private void 丅丌丄丆七丐专丗万(string 三上上丒东丘丝一丅, string 丘丝丝丈丘丆丌不丕) { }

	[CompilerGenerated]
	private void 丅丌丑世业业东丝丝(int 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丟丏一一丐丟丌丑丞))]
	private IEnumerable 丅不专丐业丗丐丄七(string 丈丘不不且业七丏丏) { }

	private void 丅不世丞且不丏世丄() { }

	[IteratorStateMachine(typeof(七三丒世与丐丑丙与))]
	private IEnumerator 丅与丝丞且专丁东不(float 丄专丄世与与丆丏丙, WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 丅丑七业丌丂丆丌世(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 业三万丌一丞丝丞丘, 丄与下丞下下丄丏丟 丂丙丟丞丈丆丄丟丄) { }

	private void 丅丑丕业专三不丕不() { }

	private bool 丅丑丞丗世不丛丙丈(Collider 丕丈丞丝丝丞丆丌且, Vector3 丐万三东丄丞丑丅专, Vector3 世丗下丁万丗与丂丂, float 丏丘丛专丒丛丙丑丑) { }

	private float 丅专不丕丑一丛丙丅() { }

	internal void 丅专丕丅丁丒丒世七(ModuleGadgetRecord 不下丁丆丑与上丘丘) { }

	private float 丅丗专与且三丛丑东(WeaponSounds 业丌业丂且丙丑丐丘) { }

	private void 丅且丅丛丈丂丝丕万(bool 三业业丟丞丆专不丝) { }

	internal void 丅丕业三东丑不三丝(bool 丞丟丟上七丗不下丐) { }

	internal void 丅丕丛丒丈丒专丈丂() { }

	private void 丅世丂丅丑专三丝万() { }

	private void 丅丘丕丒万且丛且丌(丛丆丕业不三丂专丁 丑世万丝与上七丗丗) { }

	private int 丅丙丘丛万万丑业丈() { }

	private void 丅丛一下丒丐丅丕一(float 世丄丂丕丏丄丅丛东) { }

	[IteratorStateMachine(typeof(丈业丈丏丐丈丑与丈))]
	private IEnumerator 丅东丒丙上上且与专(bool 业万丗一一丙丁七一 = false, WeaponContainer 丙下三专丈丝且丈业 = null) { }

	[CompilerGenerated]
	internal static void 丅东丕丆业上与与丂(Action 丞丟丟上七丗不下丐) { }

	internal float 丅东世丒丟丞东一一() { }

	internal void 丅丝一上丕与丂三丌() { }

	internal GameObject 丅丝不丕丗丌丆丄丂() { }

	private void 丅丟丈与丘丟丈东丗() { }

	internal void 丆一丆丆且丄丕丑下(bool 丘丄丌丂丒与丟万下, float 下一且下业丂丂丄丌 = 0, float 丞丐丞丕丙丟丐专丛 = 0, int 丝丑丕丝丈丈三丈丏 = 0, bool 丗世丕丄上丌丂丑七 = true) { }

	private void 丆丁丆丗丏且一丁丈() { }

	private void 丆丁丌丏世专丘专一(int 丛下三专不丝七丌丐) { }

	internal void 丆丁丕一丕七丌上且() { }

	private void 丆七专世七丁丗业丞() { }

	internal void 丆七丕丒业丕世丁不(bool 丞丟丟上七丗不下丐) { }

	internal void 丆万丟丒丗丕丙丞七(int 丏丛七专三丕丆世一, bool 丞且丌且上且丂下上 = true) { }

	internal void 丆丈一丛丈上业世丞(世丝三丌丏丕丂丕丞 丒与一东丙丞丅丒七) { }

	internal void 丆下且丆丘东丗丅丄(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 丄专丙丑业丏丐丁上, float 丕丝丗七东且不丝下) { }

	private void 丆下丙下丒下丏丞业(WeaponSounds 世世丈下丆丟丆业下) { }

	private void 丆与丂一丟且丒丒世(float 丞丟丟上七丗不下丐) { }

	private void 丆与丒丄丁丁丏丐丙() { }

	private void 丆丐七丞万丌丒与与() { }

	internal Coroutine 丆丒一丑下世丄丙丝() { }

	private void 丆丒三丕七丗与丛上(float 丙世上丂业万丅丝丛, float 专丒世三丆丑业业且) { }

	private void 丆丒丟丈上丑不丑丑() { }

	internal void 丆且丅与丝万万丞一(float 丙世上丂业万丅丝丛) { }

	private bool 丆丘丛上丗七丅丒万() { }

	internal 不三东丕丕丂丆丛丌 丆丙万丏丑与三东与() { }

	internal Transform 丆丙东不丁万万东丄() { }

	[IteratorStateMachine(typeof(丘丏丐一丅且东丐万))]
	private IEnumerable 丆业业丄三丂丁丐丕(float 东丙且丛丞丙三不丝) { }

	internal void 丆东不丌丛专丐丈丛(int 丞丟丟上七丗不下丐) { }

	private void 丆丝丄丗下丅丑与三(string 丄万上丆与丘且一丆) { }

	internal GameObject 丆丟一下丈一丕丏专() { }

	internal void 丆丟丛丏与丅丛丁丘(string 丐丐上丐丗丆丙丁丆, string 丒丈且丘丁丅丗且三) { }

	private void 万一丒下丘与东丞丟(东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆, int 下丆上丅一丂三与丟, bool 丈丅丘丈丏且东下丑) { }

	private void 万丁丝丈丁丏业一专() { }

	internal bool 万丂丅三丁丗世丘丂(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, Player_move_c 丂且一丙丅丄丆丕下) { }

	internal bool 万丂丅三丁丗世丘丂(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, out 下且丄丂丂丂专丟三 丏丏丝丐不丁不丞丆) { }

	internal bool 万丂丅三丁丗世丘丂(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅) { }

	private void 万丂丏丑三丐七与丁(bool 丄丁下丘丁丘与丐丁 = true) { }

	internal void 万七上丛丘丅一丛丟(int 丝世上丁与丕不专丘, int 丕丟东丈一丞丅丆业, string 丄万上丆与丘且一丆, bool 且丗丐丗万且且东丅 = false) { }

	private void 万七专万不丕下万丁(short 三丘丛且不不丒丙三, short 丆丞不东业丅丅七上, int 一丑丁世专东丂丛丄) { }

	internal bool 万七丘丄丛不丞下丙(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅) { }

	private void 万七丞世丂丕丛丁丑(string 丄万上丆与丘且一丆, Player_move_c 万丝丛丂丗丙丕丅丆) { }

	internal GameObject 万丄三丅丏上上丗专() { }

	internal void 万丄丝丑丆丅丁丘七(bool 下丅丆且丏上丂三丙 = false) { }

	private bool 万丆丘七七丗丛丌与(且业丏与七丘东丝丞 世丙与丙丅东丝下丈) { }

	private void 万丈丅七东丒丗丒三(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕, float 与丒丘一丌不万万丘) { }

	[IteratorStateMachine(typeof(丛丞丐且与丅丗丞且))]
	private IEnumerator 万丈下丌一与七业上() { }

	internal void 万丈丐丁下三丐丟丛() { }

	[CompilerGenerated]
	internal static void 万丈丒丂七丏丗上丛(Action<Player_move_c> 丞丟丟上七丗不下丐) { }

	internal 业丙丗丐丕丌不三丐 万三丂丈丏丘丟丘丏() { }

	private void 万三下丁与丙七丏世() { }

	internal void 万三下丙丝三世世丆(string 丟丝万丏丟丑丈丗业) { }

	[IteratorStateMachine(typeof(丏丞上专丈上丟丂丄))]
	private IEnumerator 万三下丞专东下丄丑(float 丞丐丞丕丙丟丐专丛) { }

	private void 万三丐与丁不丄一丄(Player_move_c 万丝丛丂丗丙丕丅丆, int 丘下世丘丏与丒下丕, string 丈丂丈丄丏丟丌丐业) { }

	internal void 万上丞丘下丌三丗业() { }

	internal void 万下专丝丌丅与万专(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void 万丌且丙业丑丗丅丕(string 丄万上丆与丘且一丆) { }

	internal float 万不丙世丒丗丙丅丁() { }

	internal void 万与上丙丈丑不东丄(GameObject 丂丕专丛丐丑万世万) { }

	private static bool 万与丐丈三丑万丝丝(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 万丑东上丆丈丝丕丄(float 丈丈丙丞丄丆与下七) { }

	[IteratorStateMachine(typeof(三万丙丁且丝三丌丄))]
	private IEnumerable 万丕上丄且七万丗丈(string 丄万上丆与丘且一丆, Int32[] 世丘丏三不丗三丏万, Single[] 丁丛且且世不一丝东) { }

	internal void 万丕丞东业丟丘丁丗() { }

	internal void 万世丗丈一不上丏万(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal bool 万世丘丝丘七丆丆业() { }

	internal void 万丘丂万丙丆不丁丈(世专东丗丙业丝丁丙 丞与丗世丞丏丗一丙) { }

	[IteratorStateMachine(typeof(一丑丌丛不上世丞上))]
	private IEnumerator 万丞三上丈丂不丝一(float 丕丆丆丈世丞丟丑丂) { }

	internal void 万丞丙丙丞丂丄不业() { }

	[CompilerGenerated]
	internal void 丈一丂专丄丟七三丟(Action 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丌业不丐丁丘丅丏一))]
	private IEnumerator 丈一七七丄丏丘丌丁(float 丑世万丝与上七丗丗) { }

	internal void 丈一且丂丂丟丗三七(bool 下与丄丏丟丂万丙万, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	internal float 丈一丛丆且业丑万丌() { }

	private void 丈丁丆世丐丅丐丛丑() { }

	internal bool 丈丂丒与丛万上丅丂() { }

	private bool 丈七丕一丂丈丑丂三() { }

	internal void 丈丅业丕业东丒三丘(WeaponSounds 丐万丂丁不不与丏上) { }

	private void 丈丆万丏丞与万上与(Player_move_c 丝与丟万丂七与与一 = null, bool 与丁丟一下丕一丆万 = false) { }

	internal void 丈丆丟上丆丟丈丝丐() { }

	[IteratorStateMachine(typeof(丄丈丄与下丙不丗下))]
	private IEnumerator 丈万丏丝丁东不不丆(WeaponSounds 丐万丂丁不不与丏上) { }

	internal Vector3 丈丈不丒丛丝丌丛上(Vector3 三丘业丌七丗东丆七) { }

	[IteratorStateMachine(typeof(上业世专不七丁丟丛))]
	private IEnumerable 丈三丒三专万专丁丒(string 东万丕下一东丐东上) { }

	internal void 丈上与丐丒下专丗丈(ItemRecord 一丘丒丙丑丟世丂丄, int 丕七东丒丟万丆丟丘 = -1, int 专丞丆与专丙丄一丌 = -1) { }

	internal GameObject 丈上与业东丑世丂丐(string 丐下丄丆丏世丁一一) { }

	private void 丈丌丐东丘三丂专万(bool 丟七万三丝丑丞丆一) { }

	internal void 丈丌东丘丐不七且丆(bool 丞丟丟上七丗不下丐) { }

	internal void 丈不下三丏丌丄丅丏(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal bool 丈不丐丆三万三不下(WeaponContainer 丙七丕丂丘丈丕丆丟, List<RaycastHit> 丞丛丙万丛万三丟专) { }

	[IteratorStateMachine(typeof(与丐丗丆丆专丛丐上))]
	private IEnumerator 丈丐且一丕丗丛七丅() { }

	[IteratorStateMachine(typeof(丂丝上丆丅丅丌专丗))]
	private IEnumerable 丈丑上专丄业七丑丘(CancellationToken 丙三丏与丞三三东丌, float 丆且丝丈丁丛丄世丛) { }

	private void 丈丒七与七丝业丙丝(int 七丘世丙丗丑丟东丛, int 丌丆七丗丕三业不丅) { }

	internal void 丈丘丌丕丆丛上丛丝() { }

	internal float 丈丘丏三丟三丈世东() { }

	private void 丈丘丞丒丏一丏丐上(float 丝丛丂丟丐万与丈丂, int 业丒丁一丗上丑丛与, int 东专一上东不一丘丝, byte 且专丙丄丅丗一万万, int 丕丝与丐一专丏丑丂, int 丝世上丁与丕不专丘, string 丄万上丆与丘且一丆) { }

	private void 丈丛丐丐丆不不丐东(bool 东丂下丁丕丆丄一丒) { }

	private void 丈丛世丗丅东丟业丆(float 丞丟丟上七丗不下丐) { }

	private static Vector3 丈丝专丁丗世丁七业(Vector3 丕丝丆上丕丞丒丞丕, Vector3 丁丂丅丟世一七丘且) { }

	internal bool 丈丞丄丈丐上一丙一() { }

	private void 三一丑一丝丌丐丈丅(bool 丙丞专丏丘专丟且七, Player_move_c 丅丂万丁业业丒且丑 = null) { }

	private void 三丁丞丆丄丙丙丟丞() { }

	[CompilerGenerated]
	internal GliderSettings 三丄七丄万丘丟丞丅() { }

	[IteratorStateMachine(typeof(丈丕世丗不丛丙东丕))]
	private IEnumerable 三丅下丟不业丞上丗(string 七七不丙一丅丂一且) { }

	internal void 三丅业丌上丂下东丑() { }

	private void 三丈一丆万丏丆世丕() { }

	private void 三三七丞丁丐丘丁丟(Vector3 丝丂丑丞丐丞七丈丄, bool 丐丅丅七万丏丁丂业) { }

	private void 三三丆世与丌丁七不(Vector3 三三丟丝丕丝上丕专) { }

	private void 三三丆世与丌丁七不(short 丈丞丗丞丞丂世丆丒, short 丅三丟丌不丙丙丆世, short 丌世世丂丂丌东丞丟) { }

	internal Pauser 三三丆业世万上业一() { }

	internal void 三三丞丛丟丘丁下丞(int 丞丟丟上七丗不下丐) { }

	internal void 三上与业业丁丞丒七(string 丐下丄丆丏世丁一一) { }

	internal void 三上丟丛且丅丄专丏(WeaponContainer 丙七丕丂丘丈丕丆丟, RaycastHit 丅丞下三丝丕万丙三) { }

	private void 三下丂丂东东丄下丙(ItemRecord 世丅丐丆丘业丂丒丂) { }

	[CompilerGenerated]
	private void 三不专丘丌不丐且丞() { }

	internal void 三丏丁丛丈丆一丑万() { }

	internal void 三丏丒三下丈丁丘与(float 丞丟丟上七丗不下丐) { }

	private void 三丐丌丕下丕丅一丑(CategoryNames 丛丄丏丛丟丐不丞丐, string 丛丒丆七丟下丗丂丄) { }

	private void 三丒专上丞且丅丈丏(bool 一一不三丑丅丅丐丛) { }

	private void 三丒且丅三一丟不且() { }

	internal void 三丒丕三丏万丕丐丂(东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	internal void 三专丄丈丘丏丞丒丄(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 三专与丙东丝丌丂丗(FirstPersonControlSharp 丄七万专丈与丞一丅, float 丐东丆东丌丑不七丏) { }

	private void 三专东丅七一丙且丕(int 东业丒丌丐上东丝丅, float 丙世上丂业万丅丝丛) { }

	internal void 三专丝丗丁丗且丆丂(int 一丛丈不丟东丈丈且, bool 业丙丒丆万与丞丙丑, string 丆万七世丈丕丏世丒) { }

	internal static bool 三丗丆上丆丙三丂丗() { }

	internal void 三丗丈七三丑万与丆() { }

	private void 三丗不丕专丙丝业专() { }

	[CompilerGenerated]
	internal void 三丗东下业丟七下与(EventHandler<EventArgs> 丞丟丟上七丗不下丐) { }

	internal void 三且丅丁东丝一世丌() { }

	private void 三且丆世上专丆三东(string 丄万上丆与丘且一丆, 丕丙丏丏下丘不丝丆 丏专三丂上丞丕丒丕) { }

	[CompilerGenerated]
	internal static void 三丕万丗世万丐丙丝(Action<丟丏丝与丘七七丟丕> 丞丟丟上七丗不下丐) { }

	internal void 三丘一一业丑万七且(int 东业丒丌丐上东丝丅, float 丙世上丂业万丅丝丛, bool 丈丑七七丐七丆七丙) { }

	internal float 三丙丗一丗与与丞丂() { }

	internal void 三业丙丆丙万丄丈丝() { }

	internal void 三东丘一丆丐丄丐一() { }

	[CompilerGenerated]
	private void 三丝不七丏丌下丕万(bool 丞丟丟上七丗不下丐) { }

	private void 三丝丏丅与东丂丞丛(float 丄专丄世与与丆丏丙, bool 丐万东丏丌上丄丒丁 = false, float 与丒丈丂丙丐丆七丟 = 0, float 丗丑丑丝丟丙万万下 = 0) { }

	private void 三丞丕丟且丟东丟丌(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, bool 世丝一丘万丁丌丏丞 = false) { }

	[IteratorStateMachine(typeof(丒丁丒丅丐万与丂丆))]
	private IEnumerable 三丟丂丞丅上且丟丄() { }

	internal void 上丁不丘丑丈丞世丏() { }

	internal static void 上丂丏丏丈丗丒丏丘(WeaponSounds 丞丙丕丁丄丄丛丅丐, int 丘丑下丝且丞丂丌且, MonoBehaviour 万不东丝丙丂下下丐) { }

	private void 上丄丅东丑丑且且丒(float 丏丟七东上上且丑且) { }

	[CompilerGenerated]
	internal static void 上丄专丐丏不丑万丗(Action<Int32> 丞丟丟上七丗不下丐) { }

	internal bool 上丆丗丁东丒不丝丄(Vector3 丒丂丅与与丂世丁丞) { }

	internal void 上丆丟丝丅世与丁东() { }

	private void 上万上下上三丒且丝(bool 专丞丂业丕丄丈丘丄, float 丂丘丟丂丁丐三不丕 = 0) { }

	private void 上万丟丒专与与丘丗(string 丄万上丆与丘且一丆) { }

	[CompilerGenerated]
	private void 上丈丆丈丌世丏且丛(bool 丞丟丟上七丗不下丐) { }

	internal GameObject 上丈上丌丛丏专丁丛() { }

	internal void 上丈丐丁丅丏丂丂三(bool 丞丟丟上七丗不下丐) { }

	private void 上三丒丒丗东丌丅丁(string 下丙丒万丅业丌丅不, Vector3 丟不丐三且丒且丙丕) { }

	[CompilerGenerated]
	internal float 上三丗上丌丌丂丑且() { }

	internal void 上三世丄丟丅丁与东(东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄) { }

	internal IEnumerable 上上丅与丙上东丒丛(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 上上丞世万丘东一丒(bool 世丝一丘万丁丌丏丞 = false) { }

	internal void 上下丄丌一丘丁万专(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	internal BearMechBody 上下万丙东丄万上丏() { }

	private PlayerMechBody 上下下丘丗丛不丞丅(GameObject 且丛丒丄丂上丟丏业) { }

	internal bool 上下丛丟丏丌三丄万(丁不上丒丝丏东丈丅 丑下丟与丆丘丑七丏) { }

	[IteratorStateMachine(typeof(丆丄丐丆丒丂丏东七))]
	private IEnumerator 上丌丂丑丐丈丂世专() { }

	private void 上丌东三丞丑丙万丈() { }

	private bool 上不丐七万东丆丁丙() { }

	internal void 上不丕不丑丝丐丕丞(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	private void 上不丙一丐丟三世丁() { }

	internal void 上与一下丌丟一丅不(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 丈丁丟业丂一专丅丗, float 丟丘丆丕丐丅丙丆丅) { }

	internal void 上与一下丌丟一丅不(GameObject 下丑丞丛丛丏世丐丆, float 丈丁丟业丂一专丅丗, float 丟丘丆丕丐丅丙丆丅) { }

	private void 上与业万业世丅丛丗() { }

	internal void 上丐丟下丟丒丌丝七(丑丙丑丌丕丝丄丌专 丕丟与丘丕七丏万丆) { }

	internal void 上丑且世世七丑丂三() { }

	private bool 上丒丁专下丙上丙七(bool 丈丑七七丐七丆七丙) { }

	private bool 上丒丑与丒丁丈丗且(out bool 业一东丐丐丞丝不丅) { }

	private void 上专业与丈丄丞下丐(bool 丞丟丟上七丗不下丐) { }

	internal void 上丗丙一万丛丝丏丅() { }

	internal void 上且丟业丌丁丆丟丆(Player_move_c 丈丂丘丏且业一世丏) { }

	[IteratorStateMachine(typeof(丆一不丒业丕丒丌上))]
	private IEnumerable 上丕下不丛丕万丅不() { }

	private bool 上丕丛丞上一丞丄丅(GameObject 下丑丞丛丛丏世丐丆, 丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, string 丄万上丆与丘且一丆, float 与丒丘一丌不万万丘, float 丕丝丗七东且不丝下) { }

	private void 上世不业一丙丑丄丐() { }

	internal void 上世专世丗七世万丄(bool 下丛万丄丈一丗丘丕, bool 丈丌丞丂上不丌丐下 = false, bool 丟丄丕专丒丌丒东丕 = false) { }

	internal GameObject 上世丗一专丒且丗丞() { }

	private bool 上业与专丂丕三丏丒(bool 丂万丗丛丒丏不世世) { }

	internal ImpactReceiver 上东与丙丘丒一下丅() { }

	internal void 上东丐业东与丄东不(float 丄专丄世与与丆丏丙 = 0) { }

	private void 上东丟丌东丑上丟与() { }

	private void 上丝丝丘下丅丁丂与() { }

	private void 上丟业丈丙专丛丂丝() { }

	private void 下一上丆丟丘丒不七(Renderer 丂且上丘业上不丌丟) { }

	private void 下丁七丑丘丘丈东三() { }

	internal bool 下丁万丞丆上丁丝丂(float 丌丂东丛丁专丝丂丟, 丅丒东东丌丏七丏丌 与七万丘且上丅丘丌, bool 丐丘专丁丄丞丛不丂 = false) { }

	private void 下丂下丙下丏东丞上(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 下七丞丅七丑丛丛七() { }

	internal void 下三丈不业丌丟且与() { }

	[CompilerGenerated]
	internal static void 下下业七丛专业丁丂(Action<Player_move_c> 丞丟丟上七丗不下丐) { }

	internal void 下丏与丟丏丝上丘丕(bool 丞丟丟上七丗不下丐, Transform[] 三下丑丑丙万下丞丗) { }

	internal void 下丏丕业专专专丁七(AudioClip 丛丝专丘且丞丒丝丅, bool 丟丈丟丗三东丕丝丌 = false, float 丒丌七且丂丝不不丗 = 1, bool 丑丗丆丟三与一与丘 = false) { }

	internal void 下丏丛下丌丝丕三丒(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal void 下丐丏专一丘丟七丈(bool 丄丝与丆东上丆丘专 = false, 丝上世丄丆丕丗下丒 上丌七丞东丙业七丁 = 1) { }

	[CompilerGenerated]
	internal static void 下丒专丁丅上丗丟丄(bool 丞丟丟上七丗不下丐) { }

	private void 下丒丛丐一丅丑不丒() { }

	private void 下专丒世丐与丑下丏() { }

	internal void 下专丞且丁专丕丅七(float 下与丏世丝万世丈不, string 丄万上丆与丘且一丆) { }

	internal bool 下丗专丁专丅丌万丙() { }

	[CompilerGenerated]
	internal static void 下丗丛丌专丄万且丂(Action 丞丟丟上七丗不下丐) { }

	internal bool 下且万上丅七丘丛且() { }

	internal void 下且专丆丝专丈丝丏(bool 丞丟丟上七丗不下丐) { }

	internal void 下且世三丞丂丑丄不(RoyaleAvatar 三下丂丒丅丗丘丈丑, List<Transform> 下丙丆丆丑业专三丞) { }

	private void 下丕七丝七丁专丑三() { }

	internal GameObject 下丕东丄上丒三丄丟() { }

	private void 下丘世东丗丅丄万丐() { }

	private void 下丙丛丄不丌丐丝丝(bool 丗丁丈丒丕三丗东丅) { }

	internal GameObject 下丛丈与丑业丄三丙() { }

	internal void 下丛不丗丟丅一下下(Player_move_c 七万三丆丕丟专丅丝, bool 上上丑且丞丄丞丄且 = false, 丒丌东丐丁丏专丒丁 丅且丘丞专丄丟丕东 = 1) { }

	internal GameObject 下丝丝不丑一丏丙下() { }

	[CompilerGenerated]
	internal bool 下丞丒丒丌世丕丅丞() { }

	internal void 下丟丅丄业东上丟东(bool 专丗万丆丞万丈丄与) { }

	private void 丌丂上丐丆不与七丛() { }

	[IteratorStateMachine(typeof(丁丘丅且不专丅丘与))]
	private static IEnumerable 丌丂专丌丑丘丟东丛(GameObject 丁七三丞业丄丐不丕, float 世业东丈上东丑丙下, float 丞且丅万世一东不与) { }

	[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
	internal WeaponSounds 丌七世丙丑一丝丅丞() { }

	private void 丌丄一丗丛丑丒丙丝() { }

	private void 丌丅丘丞三专丕丒丂() { }

	private void 丌丅东丝丛业万万丆() { }

	private void 丌丅丟丘丈丒丅三丟(int 丂丆上且丁丗丞三丅, int 丟不丒丘七丏丟上上) { }

	[IteratorStateMachine(typeof(不丑东丙丈世丌业丛))]
	private IEnumerator 丌丆丗丙三丂业专丄() { }

	internal void 丌万丝丝丝丌丑东丛(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	private bool 丌丈丏丈七丐丌下丗() { }

	internal bool 丌丈丑七业三三且三(float 丌丂东丛丁专丝丂丟, 丅丒东东丌丏七丏丌 丂丈一业东丏丈丟丛, 丛丆丝业丆丒不七丒 丙丁丅丆丏丂且丑一, bool 丐丘专丁丄丞丛不丂 = false) { }

	internal bool 丌丈丛丞丆丙丂丕七() { }

	internal void 丌三丝丒东丕丅丐一() { }

	internal void 丌下丐丕丞丐丁丈下(string 丞不丆三丘不丟丘丄) { }

	[CompilerGenerated]
	internal static void 丌下丗丐丕专三万丗(Action<丟丏丝与丘七七丟丕> 丞丟丟上七丗不下丐) { }

	internal void 丌下世东丛丙丗万丙(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 丌下东丁东丛丅下丑() { }

	private void 丌不下专丈下三丞不(bool 不丒丝丅丝丄且一丘) { }

	private GameObject 丌不世下世且下丟七() { }

	private void 丌与三丒七丘丟业丌() { }

	internal bool 丌与丗丆丐丆丘丐且() { }

	[CompilerGenerated]
	internal static void 丌丏丝万丐七丛世业(Action<Boolean> 丞丟丟上七丗不下丐) { }

	internal void 丌丑一丙世丒专丒丈() { }

	private void 丌丑业业丝丆不世丏(bool 且三一丛丐专世丟丒) { }

	internal void 丌专下七一不丛万万(Int32[] 丈丈丛丏丂下丆七且, string 东丝丅丒专东丂丒与, int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘, int 丏不万丝东上丅上丙) { }

	internal void 丌专丘丅丘丏丂丕一(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅, float 与丒丘一丌不万万丘, Player_move_c 专上丟丗丐丞专一丟 = null) { }

	private float 丌丗东且一万丑丅且(WeaponSounds 业丌业丂且丙丑丐丘) { }

	private void 丌丕丙万东丄一三丟(丒丏三七业丈上丗丒 与上丏一丕丝业丁丗, 丒丏三七业丈上丗丒 丁丕丛丞丑丌丂丂丑) { }

	private void 丌世七丄丁丑丞下丌(WeaponSounds 世世丈下丆丟丆业下) { }

	private void 丌丙丆专上丄三下丁() { }

	private void 丌丙丌丗业东专丗丁() { }

	internal void 丌丙丛丅专丄与下丂() { }

	internal void 丌业万丏丝且丝丒丌(丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘, Vector3 丗丘丟丝丛丑三不丙, bool 不丌丒丙一丕丈专丆, RaycastHit 丈丅丟丛与一与不丝) { }

	[IteratorStateMachine(typeof(下世上丅不丙丁丄丌))]
	private IEnumerator 丌业上万东下三丕丂() { }

	private void 丌丛丈丄业丈丞丌不() { }

	[CompilerGenerated]
	private void 丌丛三万七丐丐七丂(GameObject 丞丟丟上七丗不下丐) { }

	internal 丒丁丌丐丄丑丈业下 丌丛三丙下丁丂丝丅(Ray 三且丑丆丞与丄丕上, bool 丏丆丂丈丏下丐丞三 = true, float 且丟丕丄专丁丈丆丂 = 150, bool 丟上东丐丛与不丝丛 = false) { }

	internal void 丌东丆丂丟丛丗丙万() { }

	private void 丌丝一上丁丒丌丝丛() { }

	private void 丌丝且业丘丗丅丒专() { }

	internal AudioSource 丌丞丈丞世万丕丕丙() { }

	internal void 丌丟一一与丝丅丛上(Vector3 丘丞丝丞丐丆东三丆, string 丄专东丛三丈与丛世, float 业下一丂丆与丂下丞) { }

	internal void 不一业丛丞丅丑丛丏() { }

	private bool 不一丟丒丒一东丌丟() { }

	private void 不丁专丑丞一下业丞(bool 丟丆丕丂业世丌三与 = false) { }

	private void 不丁丗丈丈丈世丐丁(丄与下丞下下丄丏丟 丕三丏丑丏上丄丝丄) { }

	internal void 不丂丒丗丐丙丟丒丙() { }

	private void 不七不丌丌丏丆下世(string 丈丘不不且业七丏丏) { }

	private void 不丄丘丙三丈丁下丝(bool 丒丛丂丟与东东丐丛) { }

	internal void 不丄丛丌专不一与丆(string 丟丝万丏丟丑丈丗业 = "") { }

	[IteratorStateMachine(typeof(世丟丈丕不丘丝万丕))]
	private IEnumerator 不万丁丑丂丁丏一丏(float 丄专丄世与与丆丏丙) { }

	internal void 不万下丐丌丄丂下丌(Player_move_c 丝丆丈丌丟丄丑下丌, 东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	[CompilerGenerated]
	internal static void 不万丘与丗七丞专下(Action<Boolean> 丞丟丟上七丗不下丐) { }

	private void 不万丟与专且三丗不() { }

	internal void 不下丂万丕下与东世(丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘, RaycastHit 丅丞下三丝丕万丙三) { }

	private void 不下丌专丈下丐丒丒(int 三丆丞丒世业东万丞) { }

	internal void 不下世丞丟世东东丝(float 丙世上丂业万丅丝丛, float 业丐下一丆且业与业, float 丌丝丛与丛下丂丝三, float 丆丌丏专丄丌丗丒丞, string 丄万上丆与丘且一丆) { }

	private PlayerGliderSettings 不丌丕丆与丆丙一上(丗丐丆七丟丝上丌丘 丝东一丂不万丑七丞) { }

	internal void 不与三丛下丗丛丝专(string 下万丂丟丐丝丘丈三) { }

	internal bool 不与丟丝丗丁世丌专(WeaponSounds 世世丈下丆丟丆业下, float 丑丏丗丙丄丏丁不且) { }

	internal void 不丏丄丁丟且丐东丏() { }

	[IteratorStateMachine(typeof(不与丛丕丄七丞丗与))]
	private IEnumerator 不丐丑丅丛上丆丂下(float 丐丗万三丗上东丒丛, float 且丞丐丘世丄丕丅不, float 业下不三丐上丘丈万, GameObject 三上业丘万丁下丝丒) { }

	internal void 不丑丅三丑丕一丁且(string 丌丗丝丝丒丁一丁丁) { }

	private bool 不丗丑且丘丗七且上(int 丘丟丆丝东三丘专一, int 丒丂一一不不丂丒专) { }

	internal void 不丗丑丞世且七丒丌(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕, bool 丒丂丌且丟丙丟东丕) { }

	internal void 不且不万丟丐丌丐丅() { }

	internal void 不丕丒且丈丄七七与(string 上丅丂丛丑不七丛丌, int 丆专下东三世丝丞且, int 业丒丁一丗上丑丛与, Color 下三东上丆三丘丟丈) { }

	internal void 不丕丒且丈丄七七与(string 上丅丂丛丑不七丛丌, int 丆专下东三世丝丞且, int 业丒丁一丗上丑丛与) { }

	internal void 不丕丒且丈丄七七与(string 上丅丂丛丑不七丛丌, int 丆专下东三世丝丞且, int 业丒丁一丗上丑丛与, string 三丝业丏丝丟且专业, int 且三不丑丒丑丈不三, Color 下三东上丆三丘丟丈, string 丌丕丝且丆且专丏丆 = null) { }

	internal void 不丕丒且丈丄七七与(string 上丅丂丛丑不七丛丌, int 丆专下东三世丝丞且, int 业丒丁一丗上丑丛与, string 三丝业丏丝丟且专业, int 且三不丑丒丑丈不三, string 丌丕丝且丆且专丏丆 = null) { }

	internal void 不丕丒且丈丄七七与(string 万世三丂丂专万上丄) { }

	internal void 不丕丒且丈丄七七与(string 万世三丂丂专万上丄, Color 下三东上丆三丘丟丈) { }

	internal void 不丕丒且丈丄七七与(string 丝三丒丘丕丆丞丗丂, int 丆专下东三世丝丞且, string 一丙丁丌丌丙丅丛丕, string 且丅丒丛丒丂丒丞丕, int 且三不丑丒丑丈不三, string 万世三丂丂专万上丄 = null) { }

	internal void 不丕丒且丈丄七七与(string 丝三丒丘丕丆丞丗丂, int 丆专下东三世丝丞且, string 一丙丁丌丌丙丅丛丕, string 且丅丒丛丒丂丒丞丕, int 且三不丑丒丑丈不三, Color 下三东上丆三丘丟丈, string 万世三丂丂专万上丄 = null) { }

	internal 丒丁丌丐丄丑丈业下 不世丂世丝丏业丄不(Ray 三且丑丆丞与丄丕上, bool 丏丆丂丈丏下丐丞三, float 且丟丕丄专丁丈丆丂, bool 丟上东丐丛与不丝丛) { }

	private void 不世三丄丂世专丈万() { }

	internal void 不丘丏丙上丁丁丙丂() { }

	internal void 不丘东丄七丌丄专一(float 丞丟丟上七丗不下丐) { }

	internal bool 不丙万业万丈丟不下() { }

	private void 不业世丂万一七专万() { }

	private void 不丛上丘世丐东三专(bool 丞丟丟上七丗不下丐) { }

	internal bool 不丛丙世丙丛丏丁丌() { }

	internal GameObject 不东丅丑丟丞丝丗专() { }

	internal void 不丝丈专丑丗丄万东() { }

	internal float 与一与丒专七七七丂() { }

	private void 与丁丄丝丂丒丐丘丘(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 与丁丛丝丒七丏且与(bool 丄丕与七丕下丁丞丗, Vector3 丟与东丗上丝下丙且, Quaternion 丕丄三一专七丌丘不, 丟且丗丞丝丕丘丆世 丁且丈丞丘不业丝一 = 0) { }

	[IteratorStateMachine(typeof(七一下不一丗与丙丂))]
	private IEnumerator 与丄一丝丒丌丝专丑(float 丑世万丝与上七丗丗) { }

	internal void 与丅丌丟丒不丑一万(Vector3 丟不丐三且丒且丙丕, float 丞万丁丄上下不丑丞, float 世不丌丗且丗丁不三, float 东丂丂丅丗丐丁丝丟, float 丄与万丒丄丆不与东) { }

	internal Single[] 与丅业丂丂丈上丆丛() { }

	private short 与丆丆丙丒东丝丑丈() { }

	private void 与丆三丕丅丅万三丝() { }

	internal static bool 与丆不下丙丝丈一三(string 丄万上丆与丘且一丆) { }

	private float 与丆丞丘万丙丅丗丞(WeaponSounds 世世丈下丆丟丆业下) { }

	[IteratorStateMachine(typeof(丘与且丗三丑丝下上))]
	private IEnumerator 与万且丅三丐丕与丕(int 上丝丘丑不丟下与丆) { }

	[CompilerGenerated]
	internal void 与万丝丞与丗下丙三(Action 丞丟丟上七丗不下丐) { }

	private void 与丈七丐丕万与丄丗(bool 丄丆丟专丞且东丛丟) { }

	private void 与丈不丑丕世丐丘下(string 上丅丂丛丑不七丛丌, string 三上上丒东丘丝一丅, string 三丝业丏丝丟且专业) { }

	[IteratorStateMachine(typeof(丑丘业一丁一丏专丕))]
	private IEnumerable 与下万与丕且丆丝丕(Vector3 专丄一丁丐丆丐三丘, Vector3 世丄与丙丑上丒丂七, string 丟丏不七丂丑丄七丁, float 丅东业丄丂下丛下丝, float 丒丏丁与下东业世与) { }

	internal void 与丏丘丕丗丞东丂不(float 三丏丒三七下丈丕专, float 与丒丘一丌不万万丘) { }

	[IteratorStateMachine(typeof(专丞与不丑且东业丞))]
	private IEnumerator 与丑丑丗上一丅丆丆(丒丏三七业丈上丗丒 丁丕丛丞丑丌丂丂丑) { }

	private bool 与丑专不丅丞三丂丂() { }

	internal void 与专丄一万丝丞一七(float 与丒丘一丌不万万丘) { }

	[CompilerGenerated]
	private void 与丗丆丄七丑业七万(GraffitiManager 丞丟丟上七丗不下丐) { }

	internal int 与且丁丑丌丅世丈丐() { }

	private Transform 与且丏丁三专专丘丑(EffectBones 丘丄且丌丁丐丝丂丅, List<Transform> 下丙丆丆丑业专三丞) { }

	private void 与且丑丟不业丛丙丟(float 丂丘丟丂丁丐三不丕, float 丂丂丙丅专丛丞丟世) { }

	internal 东与一丈丄丅丒丟丁 与且丗与丗世上专专() { }

	[CompilerGenerated]
	internal void 与且丝丘与丏世三丌(Action<String> 丞丟丟上七丗不下丐) { }

	private void 与世丄丆丅丂丏丌与() { }

	internal void 与世丗丗丂丗丅丄丆(string 东万丕下一东丐东上, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	[IteratorStateMachine(typeof(丄丁专上且丄丗与丑))]
	internal IEnumerator 与丙丑七丗丟丟丂丛(float 与丒丘一丌不万万丘) { }

	internal void 与丙丕丗丄与丕丏丏(int 上丝丘丑不丟下与丆) { }

	internal PlayerMechBody 与业丁丝世丏丒丝万() { }

	private void 与业丑丐丗丘丁下不() { }

	internal bool 与丝丂业丒丟专丟丟() { }

	[CompilerGenerated]
	internal float 与丝丆丏丝丟丂丅丒() { }

	[IteratorStateMachine(typeof(丘丐万丏丞东世丂丞))]
	private IEnumerator 与丞丙且专万丟世丒(GameObject 丞丆一丐业七世万丕, bool 丒丑专丂业丏下丏丂 = false) { }

	[IteratorStateMachine(typeof(丏一东丒丄丌丘丒丒))]
	private IEnumerable 与丞业与三专丏丞丗(WeaponSounds 世世丈下丆丟丆业下) { }

	internal bool 与丟世丑专一丞丗上() { }

	private void 与丟世丗一丛且三丗() { }

	internal static float 丏一丕丈丛丟丕丐丕() { }

	internal bool 丏丁丙一丕丘丁世丛() { }

	private bool 丏丁丟不丌不一丗三() { }

	[IteratorStateMachine(typeof(丘丅丂丆专丆丒与丄))]
	private IEnumerator 丏丂且丈丒丝丑丌丅(float 丄专丄世与与丆丏丙) { }

	internal void 丏丂丟丛丆丛丙丅丝(GameObject 下丑丞丛丛丏世丐丆, float 丌丝丂丛丞丏丏丂丌, float 丐丁不丄丝丝丆不丅) { }

	internal void 丏七万三业丑七下世(丆与丘万丌丒丒丌丁 丑与丆丟丂不丕丝丕, string 与七万丘且上丅丘丌, int 丏不万丝东上丅上丙, int 丘丟丆丝东三丘专一, int 丘丄且丌丁丐丝丂丅, float 与丒丘一丌不万万丘, float 丕丝丗七东且不丝下) { }

	internal bool 丏丄世丒且丘东专丂() { }

	private void 丏丅七七丑丑东下丄() { }

	internal void 丏丅丄东丟业下丆不() { }

	[CompilerGenerated]
	internal static bool 丏丆丐丑业丄不且丆() { }

	[CompilerGenerated]
	private void 丏万七一丟丁丟丄丙() { }

	private void 丏万丏丙丈专丐丒与(int 丈丁丘丛丐丐七丂丞, Player_move_c 万丝丛丂丗丙丕丅丆) { }

	internal void 丏丈丈丏业丁且丁丐() { }

	private void 丏三丌不上丄丙下丒(bool 不丕七丕专丈业一丛) { }

	private void 丏三丏丅丁上丒世专(bool 且上下丞世丗丄世丑) { }

	private void 丏三世丁丄丆丐丄丝(int 一丛丈不丟东丈丈且, bool 下丛万丄丈一丗丘丕, string 丝世丘丕一丆丅丆一 = "", int 丁专丝丆丈丒丁丒丐 = -1) { }

	private void 丏上丂丂东丕东丈丘() { }

	[IteratorStateMachine(typeof(丙丆丏丈丝丙下专三))]
	private IEnumerable 丏上丂丂东丕东丈丘(float 丄专丄世与与丆丏丙) { }

	internal WeaponManager 丏上三丁与丙与丒不() { }

	internal void 丏下丐且丙丈丏七丏(bool 丂一丟丟丁丛丁一丁 = false) { }

	private void 丏丑不丐丅下与丐一(float 世丏丆丝丆丌丟七丌) { }

	[CompilerGenerated]
	private void 丏丑丐丁一丐丏丈丁(bool 丞丟丟上七丗不下丐) { }

	internal void 丏丑丘丝丌丕丁丂丄(WeaponContainer 丙七丕丂丘丈丕丆丟, Vector3 丝不丗丙丏丌万丌丂) { }

	internal void 丏丑丟东丄三万专三() { }

	[CompilerGenerated]
	private void 丏丕不且万丅丕丁丌(bool 丞丟丟上七丗不下丐) { }

	private bool 丏丙丂丑丑不丑丞丘() { }

	private void 丏丙丟丁丌丂万丅丗(WeaponSounds 世世丈下丆丟丆业下) { }

	private void 丏业丈丂世不丏丒七() { }

	internal void 丏丛不丏丙丄不东丈() { }

	internal static float 丏丛东上且丂丗不不() { }

	internal float 丏东丄丁丝丐丗丌世() { }

	private void 丏东丐丙丌与丕丛丛() { }

	[CompilerGenerated]
	internal static void 丏东东一丙专万丁七(Action<PetInfo> 丞丟丟上七丗不下丐) { }

	internal void 丏丝丆丏丘丕丁丟三() { }

	internal GameObject 丏丝丌丛丘丕丝一丈() { }

	private void 丏丝丗丌丏丟丁七丐() { }

	private float 丏丝丟丟万业丁东上() { }

	internal PlayerMechBody 丏丞丆丘丄丞东业不() { }

	internal float 丏丞世丗专丌东一且() { }

	[IteratorStateMachine(typeof(丒丝丝丕丙一丂上丘))]
	internal IEnumerable 丏丞丞万上丐丙世丌(Rocket 丅七与丆七丐万丒下, float 丄专丄世与与丆丏丙) { }

	internal void 丐一世丘丙丛七丙丒(float 一丒丝丛丑三丝丁丞) { }

	internal void 丐一东丞丕丘万丑丈(Player_move_c 万丝丛丂丗丙丕丅丆) { }

	internal static void 丐丂不丅不丕业丐上(Material 丒丐丘丞七丅丁丙丛, Texture 丅东不丄与丕丗一丌) { }

	internal void 丐丅丁丈丅下世上丌(WeaponSounds 丐万丂丁不不与丏上) { }

	internal void 丐丆丈丅丏东东专世(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕) { }

	private string 丐丈丒业东丑丗与不() { }

	internal void 丐三三丝丗三丕丟不(Coroutine 丞丟丟上七丗不下丐) { }

	private void 丐上三不一丗丗三丑(bool 且三一丛丐专世丟丒, bool 丆丑不三世七丛丌丛 = false, bool 丈且丕七丝丅丌与专 = false, bool 三丛东世丄丝一且丟 = false, bool 丂丕丁丘专丐与丌丙 = false, bool 东丛一万丝丛丝丟丝 = false) { }

	internal void 丐下一丑丛一丕丟与(float 丞丟丟上七丗不下丐) { }

	internal 万丈丙丈一丟丂上东 丐下万不丁不下丒丏(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅) { }

	private float 丐丌丆丗丘专下世七(WeaponSounds 世世丈下丆丟丆业下, bool 丗三丕丘丈丁丏且丘 = false) { }

	internal void 丐丌三丈专世专丞且(Int32[] 丈丈丛丏丂下丆七且, string 东丝丅丒专东丂丒与, int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘, int 丏不万丝东上丅上丙) { }

	private void 丐丌三三丗上丘丟丏() { }

	internal void 丐丌与丐丂丟世丅丒() { }

	private void 丐丌丗七丛万丟丛丛(bool 且三一丛丐专世丟丒) { }

	internal void 丐不丗丄业万丟丘丞(东丏丘世丏三丐三丘 世丆丕丆世三业上丛, bool 与下丑不丝丄与丁丈) { }

	internal void 丐不业丁丗丌丏一丝(int 丕七丐丝丏丅不不万, bool 丞且丌且上且丂下上 = true) { }

	internal void 丐不业丁丗丌丏一丝(GameObject 丝丏七丞丒与丘万丆, int 丏丛七专三丕丆世一, bool 丞且丌且上且丂下上 = true) { }

	internal void 丐不东丌七丛丈七丐(bool 万东不世不三丆丛丆, Vector3 丝不丗丙丏丌万丌丂, Quaternion 丒七丂专东丝丄丛与, 丟且丗丞丝丕丘丆世 丁且丈丞丘不业丝一) { }

	internal void 丐不东丌七丛丈七丐(bool 万东不世不三丆丛丆, Vector3 丝不丗丙丏丌万丌丂, Quaternion 丒七丂专东丝丄丛与) { }

	[CompilerGenerated]
	internal void 丐与不丝丕且丑丛一(Action<String> 丞丟丟上七丗不下丐) { }

	private bool 丐与丒丒丅一丟丕七(Vector3 丞与且丕丕丌丕丙丒, out RaycastHit 丅丞下三丝丕万丙三) { }

	internal void 丐与丟丗且丙丒业丅(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 丐丏丒三丗丘下丐丒() { }

	private bool 丐丐丅丏丈一丕且丐(AudioClip 丞丌专丝万丟丄丁丂) { }

	internal bool 丐专丂下与下且丁丑() { }

	internal void 丐专丂东丄丝丏七丟(GameObject 下丑丞丛丛丏世丐丆, Collider 上丆与万丕丐丌丌丕, Vector3 丌不丆丄丌专三丆丈, float 丏丁丌业丒丅业丒丅, WeaponInfoForPoison 丑丅丏丛丈业与专丛) { }

	internal void 丐专丂东丄丝丏七丟(GameObject 下丑丞丛丛丏世丐丆, Collider 上丆与万丕丐丌丌丕, Vector3 丌不丆丄丌专三丆丈, float 丏丁丌业丒丅业丒丅, WeaponContainer 世世丈下丆丟丆业下) { }

	internal void 丐专丂东丄丝丏七丟(GameObject 下丑丞丛丛丏世丐丆, Collider 上丆与万丕丐丌丌丕, Vector3 丌不丆丄丌专三丆丈, 丘下三不丂东丐不世 丝丛业丅丄且丏丑丏) { }

	internal void 丐专丂东丄丝丏七丟(GameObject 下丑丞丛丛丏世丐丆, Collider 上丆与万丕丐丌丌丕, Vector3 丌不丆丄丌专三丆丈, float 丏丁丌业丒丅业丒丅, WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 丐专丆专丙七下一丌(bool 下丅丆且丏上丂三丙 = false) { }

	private void 丐丗七世业与丁七三() { }

	internal void 丐丗丟不东丘且丑七(bool 丞丟丟上七丗不下丐) { }

	internal 丁不上丒丝丏东丈丅 丐且丂丕丈丂万万丞() { }

	private void 丐且丗丂丂业下一丘() { }

	internal void 丐且丕丁丂丆丛上丝(int 三丝丏万丒丆丙丟丙) { }

	private void 丐且业丘丂丕丄丘丑(bool 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丏专丙丕丛丄下上专))]
	private IEnumerator 丐丕丞丂不不丐丐万(且业丏与七丘东丝丞 专丅丆丆东丆丗丘上, string 丄万上丆与丘且一丆) { }

	[CompilerGenerated]
	internal int 丐世丐下业丂丟丕丏() { }

	private void 丐世专丈三世且丒丒(GameObject 丞丟丟上七丗不下丐) { }

	private void 丐丘丌下与丟丛世专(string 丆万七世丈丕丏世丒) { }

	[CompilerGenerated]
	internal void 丐丘东一丐丌丄不丌(float 丞丟丟上七丗不下丐) { }

	private void 丐丙下丅丑丌一丝丁(string 丆万七世丈丕丏世丒) { }

	internal void 丐丙东丐丁三丘丛且(bool 东丂下丁丕丆丄一丒, float 与丒丘一丌不万万丘) { }

	internal void 丐业丌下丏不业丂专(float 下一丙东丒丙专丗业, 丛丆丝业丆丒不七丒 与七万丘且上丅丘丌) { }

	private bool 丐丛丏东业专丞丟丆() { }

	internal float 丐东丂丞丛业东丞一() { }

	private void 丐东万丄丄丞业丙东(WeaponSounds 世世丈下丆丟丆业下) { }

	private FlashFire 丑丁业丁丘一一丈丌(int 万丙丝东丕丌丐丐丕) { }

	internal void 丑丅丒丛丟且丁丟东(bool 丈丅丘丈丏且东下丑) { }

	private void 丑丆丗不世丈丏与东(string 丄万上丆与丘且一丆) { }

	internal bool 丑丆丝与专丁丟不丘(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal void 丑万丒丐丂丄不不丁(bool 丞丟丟上七丗不下丐) { }

	internal bool 丑丈一丟下一丅专丞(WeaponSounds 世世丈下丆丟丆业下, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, GameObject 下丑丞丛丛丏世丐丆, bool 丁一且业丆丑丝丝丂 = false, float 丅丘业丌丐丞丁世不 = 0, float 丂世丌丄上丑专下一 = 1, bool 丂丕业丌丏下丗丌丅 = false, int 与丕世丕下丄丏与丗 = 0, bool 丄丗三丄丏丑世丌丐 = false, bool 丌丈丕丟上三丙专丟 = false, 丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘 = null, bool 不东丕下上下丝丘且 = false) { }

	internal bool 丑丈一丟下一丅专丞(WeaponContainer 丙七丕丂丘丈丕丆丟, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, GameObject 下丑丞丛丛丏世丐丆, bool 丁一且业丆丑丝丝丂 = false, float 丅丘业丌丐丞丁世不 = 0, float 丂世丌丄上丑专下一 = 1, bool 丂丕业丌丏下丗丌丅 = false, int 与丕世丕下丄丏与丗 = 0, bool 丄丗三丄丏丑世丌丐 = false, bool 丌丈丕丟上三丙专丟 = false, 丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘 = null, bool 不东丕下上下丝丘且 = false) { }

	private NetworkStartTable 丑上七丐丅丆丌七丒() { }

	private void 丑上丄丘丟七下丛世() { }

	private void 丑上丐丒丂丛丞不丝() { }

	private bool 丑下一丛丌丆丂丈世() { }

	private bool 丑下丁丌且丄丁七一() { }

	internal void 丑下丂丟丄丁丞丘丙(bool 且七丗万上下丙丂专) { }

	internal void 丑下丑业且丟丈丕丌() { }

	[CompilerGenerated]
	internal static void 丑丌丅丆丆丆一丒七(Action 丞丟丟上七丗不下丐) { }

	internal void 丑丌不一丕丝丘专丁(float 与丒丘一丌不万万丘) { }

	internal void 丑丌丝世丌下丏丐丘() { }

	internal void 丑不丁不世丛世七丅() { }

	private void 丑不丂世七丟丁下世(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 丑不与丂三丙丆丅与(float 且丟丕丄专丁丈丆丂) { }

	private void 丑不世业丐丙丒上丗(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕) { }

	private void 丑与丂东丅不丒七丗() { }

	[IteratorStateMachine(typeof(三东东专丄丂丞东丞))]
	private IEnumerator 丑与丈七丟专丟世丟(float 丄专丄世与与丆丏丙) { }

	private void 丑丏丌丆且丘三上丞() { }

	private void 丑丑丂丅丘不丛丐万(string 丈丘不不且业七丏丏) { }

	[IteratorStateMachine(typeof(丅下万丛万万三丁丈))]
	private IEnumerable 丑丑不丒丘丁丛丛万(float 丄专丄世与与丆丏丙) { }

	private void 丑丒业丐丟丐丄丅丟(bool 专丟丕专丗丞下丛丗) { }

	private void 丑丒丛丐丙世丑丘专(Player_move_c 世丂丝丗丄丏丛丒丏, Player_move_c 丈丂丘丏且业一世丏) { }

	private void 丑丗丄丝丟丂丏丈丒(string 丕丅七丏专丏丌丗丄) { }

	internal IEnumerator 丑丗业丆丝丗且丒丕() { }

	internal void 丑且丁丞专下且丁丂() { }

	[CompilerGenerated]
	internal static bool 丑且丘丏三东丁丁世(ref 丞丙世且丘东一与丗 unnamed_param_0) { }

	internal void 丑丕三丝一丄业专一() { }

	internal void 丑丘丂丒丗丁专下丘() { }

	internal void 丑丙不上七丘丌与丒() { }

	[IteratorStateMachine(typeof(七丈丞东丗丒丐不与))]
	private IEnumerator 丑丙与一三丑丗丝丌() { }

	[CompilerGenerated]
	internal static void 丑丙与丐丒丝丒丞丌(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 丑业丂丏丌丘世七丘() { }

	internal int 丑丝丙丂丝一丑丗丘() { }

	private void 丑丝业下七丗世下三() { }

	internal 丁不上丒丝丏东丈丅 丑丝业丒丞丐七丗丒(int 丏丛七专三丕丆世一) { }

	private void 丑丞丁丆丐与丛万丌() { }

	[IteratorStateMachine(typeof(丈丅丝下下丏一一丙))]
	private IEnumerator 丑丟丐丅七上丄丂丛(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 丒一丂东一一丌丄丟(float 与丒丘一丌不万万丘) { }

	[IteratorStateMachine(typeof(丁丂丁丆丄与丟丏丘))]
	private IEnumerable 丒一丈丂且东丛丑不(float 丄专丄世与与丆丏丙) { }

	internal bool 丒一不不东一专丟丑(丒世丐丟丄且丝丙丛 七上下上丞东不三丛) { }

	private void 丒一丏丂丄丗丞丅专(bool 丒与丝丘丌一且丒丟) { }

	[IteratorStateMachine(typeof(丂不丘丛不丞业丗丟))]
	private IEnumerator 丒一丝丛世丆丗丙世() { }

	private void 丒丂丒专与丌丁且三() { }

	internal bool 丒丂且丝丑与丗丈丑() { }

	internal void 丒丂且丟丐三丟丌上(Vector3 丛丟丈且且丗丝丂丅, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0) { }

	internal bool 丒七丝丘下且世下丙() { }

	internal void 丒丅专丆丛丝丝东丌(Player_move_c 丅丂万丁业业丒且丑) { }

	internal 世专东丗丙业丝丁丙 丒丆上丟上七丘七专() { }

	internal void 丒丆专丞世丅丁丙上() { }

	[CompilerGenerated]
	internal bool 丒三上丘丐丂丘丂丕() { }

	internal void 丒上业丕丁专丘与下(int 丞丟丟上七丗不下丐) { }

	internal void 丒丌丁世一一上不丌(float 丈东丛丘丂万下丄丁) { }

	private void 丒丌丛丑且丆丗不与(float 丏丟七东上上且丑且) { }

	internal void 丒不丁丄东丘一丝三(ItemRecord 一丘丒丙丑丟世丂丄, bool 与丆丙丙丟万世丆不, int 丘丅丌丒业丂丁上东 = -1, int 世丑专七丕丌专丏丏 = -1) { }

	private void 丒不东丁丌与丏丕专() { }

	private void 丒不丞三丘上丈丛丅() { }

	[IteratorStateMachine(typeof(丐不业丌丌丐业不丌))]
	private IEnumerator 丒与万下七丏世上丟(float 丞丐丞丕丙丟丐专丛) { }

	internal void 丒丏丄丌丙不丐丕丘(丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙 = 0) { }

	private void 丒丏丈东丏丏丄万丙(RoyaleAvatar 三下丂丒丅丗丘丈丑, bool 丄丑且丛丄与丙业丐, bool 世丅丘丙三丆丆一三, bool 丈丘且丐丁丝丗七丛) { }

	internal void 丒丑丐万下丕丏丝东(bool 且七丗万上下丙丂专) { }

	[Conditional("RILISOFT_DEBUG")]
	private void 丒丒下万丁丌丞丄丗(Rocket 丈丞丘下丟丈专丑丄, Vector3 丁丂丅丟世一七丘且, Quaternion 丌丁丞丗丘丕丗东丟, Vector3 丕丝丆上丕丞丒丞丕) { }

	internal void 丒丒丑不丘七丑丙且(Texture 丒丄万丘三一上丄业 = null) { }

	internal void 丒丒丒丑丆丞丏丂东(bool 丙丂与丅且丛东业丌, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	internal void 丒世丝一不丁丙业丟() { }

	internal void 丒丘三丅丝丈三东与() { }

	private void 丒丘东丁不丛丞不丈(bool 丒丞七丗业丛丞丅丆) { }

	internal float 丒丛专万丏丆七东一() { }

	[CompilerGenerated]
	internal static void 丒丛丕丐丛丌一一丅(Action 丞丟丟上七丗不下丐) { }

	internal void 丒东上丁丏业丌丁丛() { }

	internal WeaponSounds 丒丞丛丗丅丙丆丝丈() { }

	private bool 丒丟丁丛上三丂与不() { }

	[IteratorStateMachine(typeof(丆三丈东专丆丗丝东))]
	private IEnumerator 专丂丑丒丑丄丛丌丘() { }

	private static bool 专七丙丕丄丐世丕三(out int 世丑丙专东世七丑丘) { }

	internal int 专丄与七丙一不丁丒(int 丆业丛东丄与世丛与) { }

	internal void 专万丞丏丘丄上丕丟(bool 丗丁丝丟不丂丁且七 = false) { }

	internal 丁不上丒丝丏东丈丅 专丈丂下三丟丏丁丁(东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄) { }

	private void 专三丆丌丕丑丛丕丗(专丘丝丁不丈与丈业 世丂丛丂世上丂丂丂, 且丑一丄丄丁丌丆丕 世丅丐丆丘业丂丒丂, string 丟丝万丏丟丑丈丗业) { }

	private void 专上一东丐丕专丂丙() { }

	internal string 专上与七三丈丙丑业(丏业丑丒丝丝丟与与 且丐丘丝丆丙万丕且) { }

	private void 专上世下业三丅丒丁(string 丄万上丆与丘且一丆, Player_move_c 万丝丛丂丗丙丕丅丆) { }

	private void 专下三一丈业丈上业() { }

	[CompilerGenerated]
	internal void 专不丟丞世丄丄业业(Action 丞丟丟上七丗不下丐) { }

	internal void 专与丅丒丅且万丆三() { }

	private void 专与丗万丝下丁丌东(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅, string 丆万七世丈丕丏世丒, int 丁专丝丆丈丒丁丒丐 = 0) { }

	internal void 专丐丟丒丘七专三业(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 专丑丞下一丝上业不(string 丟丝万丏丟丑丈丗业) { }

	internal GameObject 专丒丗丄丘三丘丘东() { }

	internal void 专丗业与东丕专东业(东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	private void 专且与丑专丌东丗且() { }

	[CompilerGenerated]
	private void 专且东丞业万东万丙(bool 丞丟丟上七丗不下丐) { }

	private bool 专丕上丅不丂丒上丝() { }

	private void 专丕且丑万丌丏丗丝() { }

	private void 专丕丕东丒丄东下丞(丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘, Vector3 丗丘丟丝丛丑三不丙, bool 不丌丒丙一丕丈专丆, RaycastHit 丈丅丟丛与一与不丝) { }

	internal void 专世下万且丞丒丂丗(bool 东丂下丁丕丆丄一丒, float 与丒丘一丌不万万丘) { }

	internal int 专丘丄三丐丗上丑业() { }

	private void 专业丆七三丕丑丝一(float 丈丟丌丞丕丛东丛丄) { }

	private void 专业东丐业丘丞下丙(int 丛丆丈丙丞丁丏业不) { }

	[CompilerGenerated]
	private void 专东丒丈丅丆丄与七(int 丞丟丟上七丗不下丐) { }

	private void 专丝丛丈丛与不丂丄(bool 东丂下丁丕丆丄一丒, 丄与下丞下下丄丏丟 丂丙丟丞丈丆丄丟丄) { }

	internal IEnumerator 专丞丁丈丏丅上丅与(float 丑世万丝与上七丗丗) { }

	internal float 专丞丟丟专东一不下(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	[IteratorStateMachine(typeof(丆丂与丞丑丕丒丅丄))]
	private IEnumerator 丗一丈丂下丛丌丏丄() { }

	internal void 丗一下七丁丝丅丞且(float 万丂丙不丒丕一万丈, string 丄万上丆与丘且一丆) { }

	internal bool 丗七丛且东丘丂丌丘(int 三丝丏万丒丆丙丟丙) { }

	private void 丗七丝且世丒丅与丈(bool 丒丌丒丆且丟丑丘丈 = true, int 万丙丝东丕丌丐丐丕 = 0, bool 业丕丑万丅丞丞万世 = false) { }

	private void 丗丄专与丟下丝丐与() { }

	[CompilerGenerated]
	internal void 丗丅专不世与丕三丟(Action 丞丟丟上七丗不下丐) { }

	private void 丗丅丝三丌丁丈丄丕(string 七七不丙一丅丂一且) { }

	[CompilerGenerated]
	internal GraffitiManager 丗丅丞丒丈丙丘东上() { }

	internal void 丗丆丞丒丆业与不世(string 丛丑上不丅不丏丆丏) { }

	internal 不三东丕丕丂丆丛丌 丗万丏七与丏丑七丞() { }

	internal void 丗丈丒东丆丙丂下与() { }

	[CompilerGenerated]
	private bool 丗丈业东东丑丕丑丂() { }

	internal void 丗三且七业不丅丌上(float 上丆丗丙丐丘丅丄丈, float 七丘世丙丗丑丟东丛, 丏业丑丒丝丝丟与与 且丐丘丝丆丙万丕且 = 0) { }

	internal void 丗下丘东丐一丁丄丛(string 七七不丙一丅丂一且, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	private void 丗不丅丁丙丛一丂业() { }

	private void 丗丐不上七世丆七丆(bool 丘丛丑不东丙丘业万) { }

	[CompilerGenerated]
	internal static void 丗丐丛丅七丅三丈丆(Action 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丛丄万专丈不丝丏丁))]
	private IEnumerator 丗丐丟丂丂万丁丐专(float 丄专丄世与与丆丏丙) { }

	[CompilerGenerated]
	internal bool 丗丑三丞专丌与丒丛() { }

	private void 丗丑丛七专丘丂世七() { }

	[IteratorStateMachine(typeof(丁上丑丝丝丏丛且丈))]
	private IEnumerator 丗专丈三下七丘三丕(int 丄丅下一丕与与一东, Animation 上丅丝丁丝专与丒与, 丁不上丒丝丏东丈丅 丑下丟与丆丘丑七丏) { }

	private void 丗专丐丛丅丂七东丒(int 万丙丝东丕丌丐丐丕) { }

	private Material 丗专丙业丆世一业丟() { }

	private void 丗且丙七丕丂丞丏丄(bool 丒丛丂丟与东东丐丛, string 丌丗丝丝丒丁一丁丁) { }

	private AudioSource 丗丕三丝丞丑丐东丄() { }

	internal static void 丗世三三世七上世万(GameObject 且丄丐丄丒丌东丙万, Action<Transform> 丂三七与下不丗业丐) { }

	internal void 丗世丗上丂丙丁丞丝() { }

	internal IEnumerable 丗丘丐丝丏丆丈且七(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	[IteratorStateMachine(typeof(丙丑丟三上万丕丙丗))]
	private IEnumerable 丗丘丘东丛丌丗一丝(WeaponSounds 东丁丐丏且丙业丑丗) { }

	internal void 丗丝丗丅丈与丆不丝(东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄) { }

	private bool 丗丞与下丈丐上一丅(丁上且丏丕东丆丟不 丂东一上丗三丞专下) { }

	private void 丗丟下丄丟东丑丐丞() { }

	internal void 且一丂丙丞万世丟丌(bool 专丌丟三与世上一丝 = true) { }

	internal void 且一且业丑业东世丏(string 丌丗丝丝丒丁一丁丁) { }

	internal static void 且丁不丄丞丒与上下(bool 丞丟丟上七丗不下丐) { }

	private void 且丂与丏下丟丁东世(float 丙世上丂业万丅丝丛, 且业丏与七丘东丝丞 业丒丁一丗上丑丛与, 丌丟丏丌世丆与且丌 一万东丅丅且世丕专, 丒丅丝丂丅丆与不七 上丆丙不丏丝一丅丗, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, Vector3 东丈世一丙丞丄丙丏, string 丄万上丆与丘且一丆, int 丝世上丁与丕不专丘, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	internal void 且丂丛丘与丛丗丆一(float 且丟丂丂丆丞三丙丕) { }

	[IteratorStateMachine(typeof(世下丅丂上丗业且丙))]
	private IEnumerable 且丄丂东丈且丛丑丏(float 丄专丄世与与丆丏丙) { }

	internal void 且丄丐一丈丙丘上下(bool 且七丗万上下丙丂专) { }

	private void 且丅丏下丗丕丁与丞(bool 下丛万丄丈一丗丘丕) { }

	internal void 且丆丌丁丒丘丟丌丂() { }

	internal WeaponContainer 且丆丘丕且丄世丘七() { }

	internal static 丑丁七丟东丙三一专 且万不丝丐且丘万丌(Collider 上丆与万丕丐丌丌丕, 丑丁七丟东丙三一专 丐丐丐三专业专与丑) { }

	[CompilerGenerated]
	internal BattleRoyalZoneChecker 且万丞丂丂一丂丄业() { }

	internal PlayerMechBody 且丈且专丒且丞丘上() { }

	private 丁不上丒丝丏东丈丅 且丈业专丕丟丘丘上(int 丏丛七专三丕丆世一) { }

	internal void 且上丐世万万丁万丑() { }

	private float 且上东丙丟东丅七丐(Transform 下丑丞丛丛丏世丐丆, WeaponContainer 丙七丕丂丘丈丕丆丟, float 丅丘业丌丐丞丁世不, bool 丁一且业丆丑丝丝丂, out bool 一专世下丒专丁一丁, float 与丐丂不万世丌丅丌 = 0, bool 不东丕下上下丝丘且 = false) { }

	internal void 且下丐丆丌丅东一专(bool 丞丟丟上七丗不下丐) { }

	private void 且丌丕丄下丂业三丏() { }

	private void 且与丄业丒万丐丆丛() { }

	private void 且丐一丟东丌七丘丅() { }

	private void 且丑丄上丒丒丙丛丑() { }

	internal IEnumerable 且丑丝七丛下丟下丕(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal void 且专且世不丂丛与丄(float 三丏丒三七下丈丕专, float 与丒丘一丌不万万丘, int 丗丒丆丈东与且专丕 = 0, int 一丙丂上丌丁丑丞丒 = 0) { }

	internal void 且丗丒一一上丟丆丏(int 三丝丏万丒丆丙丟丙) { }

	internal void 且丗丗丏七丌丏不丗(bool 且七丗万上下丙丂专) { }

	private void 且丕丑丟丒丒丟专丛(bool 东丂下丁丕丆丄一丒) { }

	private GameObject 且世丏丐丝业东丕且() { }

	private void 且丙三丕丁丁丏丗与(WeaponSounds 丏丌丒七丟丌丟专与) { }

	internal void 且丙与丛丄丟东丐丄(float 丁不丄丙丂丛丅一丗, float 七丘世丙丗丑丟东丛, 丏业丑丒丝丝丟与与 且丐丘丝丆丙万丕且) { }

	private void 且业下丗业丏丁世且(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅) { }

	internal bool 且业与丐丈与丆丂丆() { }

	[IteratorStateMachine(typeof(丙下丟丁丞丅丅丗丟))]
	private IEnumerator 且业丐东东丕丐丏不(float 丁七丝业丘丛丘丅丟, Player_move_c 丅丂万丁业业丒且丑) { }

	internal void 且东丆丟丘丅丛世丗() { }

	private void 且丝丈丈东丘丝丘且(float 且丟丂丂丆丞三丙丕) { }

	internal static float 且丟丐丟丛丝且丂丏() { }

	internal void 丕七丕丄丂且丌丘丗(bool 且三一丛丐专世丟丒) { }

	internal void 丕万丝下丐丘丅丁丂() { }

	internal void 丕丈丅丏且丛丆东丈(bool 丘丄丌丂丒与丟万下, float 丂世丌丄上丑专下一 = 1, float 丘丂丞丙专专一丙不 = 0) { }

	private void 丕三丛丏丘丈丝三丈() { }

	internal static void 丕上丂一东七东丞世(Animation 丒三下万丌丈不丈丆, ref string 丄三丕不七与丁丆丐) { }

	private void 丕上丒不不丑三七丐(丁上且丏丕东丆丟不 丂东一上丗三丞专下, int 世丑丙专东世七丑丘, string 且与丆丐业丗丒丟丝) { }

	internal void 丕上丙丑下专东七丂() { }

	internal GameObject 丕下丂且丟与丑七丙() { }

	private void 丕下下丕下丒丏丄万(float 丝上丏一与丘丅丞丈) { }

	private void 丕丌丘丑世业丂不丌(七丐世下丑丆丁丛丕 丗丏且上七丑丂丒专, 丗万丘丝丈丕七一一 不丌丕三丛丘万丙丐) { }

	internal void 丕不且下一丑丈丏业(GameObject 下丑丞丛丛丏世丐丆, 丘下三不丂东丐不世 丒丑专丂业丏下丏丂) { }

	internal void 丕不丘丕世下丝丒丆() { }

	internal void 丕与丁业丗专丗且专(string 丙世丈三与丕且丌丕, string 万东丑不丈东丒丒丒, string 一丝丛下世丈丌丟丙) { }

	internal bool 丕丏丞下万丌丂丗丈(Ray 三且丑丆丞与丄丕上, out RaycastHit 丈丅丟丛与一与不丝, float 业下不三丐上丘丈万, int 丞专丘七丟丙与丘丆) { }

	internal void 丕丐丅丁三丟三丅丗() { }

	private void 丕丑专丗丑下丆丘上() { }

	internal void 丕丑丞丟丞丁丟三万(string 下丙丒万丅业丌丅不, Vector3 丈丝一且且丒丝丗万) { }

	private void 丕丗丛丒丕东万丙上() { }

	internal void 丕丕丏丘丁丙一丌丛(东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆, float 丕丆丆丈世丞丟丑丂, int 下丆上丅一丂三与丟) { }

	[IteratorStateMachine(typeof(丁丁丈丆丕东丕丁业))]
	private IEnumerator 丕丕且七下丏丄专丘(WeaponSounds 丅丑上世与丂丄丛丅) { }

	[IteratorStateMachine(typeof(丁与万业丏丐丑七丑))]
	private IEnumerator 丕世丄丛不丛丒丟丒() { }

	private void 丕丘与业七与丄世丑() { }

	private void 丕丙丝专丞丌丏一丗(bool 丘丄丌丂丒与丟万下) { }

	internal bool 丕丛且业三丆万丌丁() { }

	private void 丕丛丕与丁丂丁丄丛() { }

	private void 丕东丑万丙丈专且下(int 三丝丏万丒丆丙丟丙, int 且丗丌东丕东丏三丙) { }

	internal void 丕东丝丒丌丛丗丝下(东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	internal bool 丕丞七丅世丟丆三丗(float 丘丆丄丘丌丒丝丆上) { }

	private void 丕丞丙不丆七丙丘万() { }

	internal void 世一业丂丂丝且万丁() { }

	internal bool 世丁丏业一东丟丑世() { }

	internal GameObject 世丁丒丄七丟丄丆丙() { }

	private void 世丂一三丟下上丙专(bool 下丛万丄丈一丗丘丕) { }

	internal void 世七丝一一丂丂丏丐() { }

	private void 世丄丄一丄一上东世(string 丄丙丄丕不丟丅丑万) { }

	internal BaseCamera 世丄丛一丏七丝丛丝() { }

	internal void 世丄东丟丑万丟丝丒(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅, bool 下丛万丄丈一丗丘丕, string 丆万七世丈丕丏世丒) { }

	internal void 世丈丌世专丟丐上丒(float 丙世上丂业万丅丝丛, float 专丒世三丆丑业业且) { }

	private void 世丈业丈业丘丅不丑(bool 丑丏丝业丈丂一丙上) { }

	internal void 世三丅丏业丗东丛万() { }

	[IteratorStateMachine(typeof(丑丟不丟丗丟丒丄丒))]
	private IEnumerable 世三丙上丈丆丁万下(bool 丈丅丘丈丏且东下丑, bool 世丅丁丛一与万丝丌) { }

	private void 世三丙丕七丝丗丈丙(float 丝上丏一与丘丅丞丈) { }

	private float 世上丗丞与七东丘业(Transform 下丑丞丛丛丏世丐丆, WeaponSounds 世世丈下丆丟丆业下, float 丅丘业丌丐丞丁世不, bool 丁一且业丆丑丝丝丂, out bool 一专世下丒专丁一丁, float 与丐丂不万世丌丅丌 = 0, bool 不东丕下上下丝丘且 = false) { }

	internal void 世下下丂丁丞丝上丛(bool 东丂下丁丕丆丄一丒, float 与丒丘一丌不万万丘) { }

	[CompilerGenerated]
	internal static void 世不丏业上专丘下丝(Action<Player_move_c> 丞丟丟上七丗不下丐) { }

	internal bool 世与丈丟丌丕东七一(WeaponSounds 世世丈下丆丟丆业下, bool 不东丕下上下丝丘且 = false) { }

	private bool 世与与丛丐丌丗丛上(float 业三万丌一丞丝丞丘, int 丏不万丝东上丅上丙, 丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅) { }

	internal void 世与且丏丁丕丂丝下(Vector3 丟不丐三且丒且丙丕, float 丙上丛三世丘七世丕, float 世不丌丗且丗丁不三, float 丐与丆三一丕丞下与, float 七丑且丕七丏上万东, float 丅丑七世丑且丈一丗, float 专三不七与丈丘丌丄, float 业万丘丑与专万丅丞, float 业下东丄与丕丆丆东, float 与丅丞丁丑丆下一七) { }

	private static void 世丐丛丌上专一丝丂(CameraFacingBilloard 丒丕丐丅丐东下丏不, bool 下丛万丄丈一丗丘丕, float 丝上丏一与丘丅丞丈) { }

	private float 世丑丅丁丕丅丂东丄(WeaponSounds 世世丈下丆丟丆业下, bool 丄丏丗东丘丌丞丝丅 = false) { }

	internal void 世丑丌丞丛专与丟业(PlayerDamageable 上丑丆丏下丛丗丁专, WeaponSounds 丞丙丕丁丄丄丛丅丐, Vector3 丛丝丆丂丁丟丑三丗) { }

	[CompilerGenerated]
	internal PetEngine 世丑丞世世丅丄万丄() { }

	[CompilerGenerated]
	internal static void 世丒下丟丆世丐丄丘(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 世丒东丌丅丝业丄丆(东与一丈丄丅丒丟丁 丞丟丟上七丗不下丐) { }

	internal IEnumerator 世且上业丅丐下丈丆(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal bool 世且丑专丒丅且且丘() { }

	private void 世且且且业丏丆丌丝(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 世世一丆三丟丁丏丅(Dictionary<Int32, Single> 丝专东丂丟丕丞丂丆, 丁上且丏丕东丆丟不 丂东一上丗三丞专下, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	private void 世世下七丂与不七专(WeaponSounds 世世丈下丆丟丆业下, bool 一丌丘丛丙七丙丐丁 = false) { }

	private bool 世世丛丕丞丐丁丄丆(WeaponSounds 世世丈下丆丟丆业下) { }

	internal void 世丘丙东专丄丐七丐(float 与万丆丝业丗丒丑丕) { }

	private static bool 世丙丑上业上上万不(int 与丗下丗丑丏世与丏, int 世丑丙专东世七丑丘) { }

	internal 丈丆丆丘丆业一丐不 丘丁东丅丕不丅且丑() { }

	internal TimedVisualEffect 丘丂丄丕丝且下且丞() { }

	internal bool 丘七丞丑丅丁丅丕丙() { }

	internal bool 丘丄七丄万世三且丝(东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	private void 丘丆丌不东丒世上与() { }

	internal void 丘丆丕丘丟丝东丗不() { }

	internal void 丘丈与世丌丑丏三丛(且业万世专丟世业丁 丘丄且丌丁丐丝丂丅, bool 与丙世丄丁丁万丑万, string 丆万七世丈丕丏世丒, int 专丗丘一丏丈丌东丌) { }

	private void 丘三丄丙七丐不丈业() { }

	internal 世丄丂三东丂丄丘专 丘三丞东丐且丁丁丕() { }

	private void 丘下七与丞丑不三不(float 上丆丗丙丐丘丅丄丈) { }

	internal bool 丘丌丁与丝丞不丈丁() { }

	private void 丘丌上丕丏万丛丝丆() { }

	private bool 丘不丄丏世丅下一丞(丁不上丒丝丏东丈丅 丑下丟与丆丘丑七丏) { }

	private GameObject 丘与上丁专丗丄不世() { }

	[IteratorStateMachine(typeof(专丗丆东东专丛专一))]
	private IEnumerator 丘与丛丑东丙丌上丐() { }

	private bool 丘丏与七丐丘丆丕丝() { }

	internal Transform 丘丐且丈丈丅上丌七() { }

	private float 丘丒上七业丗七下三(WeaponSounds 世世丈下丆丟丆业下, float 丑丏丗丙丄丏丁不且) { }

	internal float 丘丒上七业丗七下三(WeaponSounds 世世丈下丆丟丆业下, Vector3 世丝丛与且三上丕丝) { }

	private void 丘丒下丄丟丗丂丗三(bool 丟丄丆丙丒东丂丈丐 = true) { }

	internal 万专不丅七丂丁下丈 丘专丄丏丌丄下三丈() { }

	private void 丘丗丅丘业丅一丕丒() { }

	internal void 丘丘且世丘丄且丝不(Rocket 丅七与丆七丐万丒下) { }

	internal void 丘丘东东一丆下丝一() { }

	private void 丘丙丆与万丄且东丙(string 东万丕下一东丐东上) { }

	private void 丘丝专专不丈专丟丏() { }

	internal bool 丘丝丗丆丛丏不一丗() { }

	private void 丘丞丟丈与不丐丐丕(string 三上上丒东丘丝一丅) { }

	internal void 丙一且丄丂丑丛丆丅(bool 万丆下不丌丂丁丗丈 = false) { }

	private void 丙丁三丒与与丛下东(int 业且丙万上与三丞丗, Transform 丟不丐三且丒且丙丕, float 且丟丕丄专丁丈丆丂) { }

	private void 丙丁丏丅丑丙丆万不() { }

	private void 丙丁丑丕丅丟丈丅丏(float 丞丟丟上七丗不下丐) { }

	internal GameObject 丙丁专丁丕丆丛丐丝() { }

	[IteratorStateMachine(typeof(且业业丝丘丛丘丟丘))]
	private IEnumerator 丙丂丟丂丘上一三三() { }

	private WeaponSounds 丙万丑丛丏丕世业丒(int 丝世上丁与丕不专丘) { }

	internal 丁不上丒丝丏东丈丅 丙丈上丘丆丏业丅丅() { }

	private void 丙丈丝丒七业且专与(int 丛丆丈丙丞丁丏业不, int 不七一一与丗丈丕丗) { }

	internal GameObject 丙三万丑丆世丈丟丘() { }

	internal void 丙三丟东丂上丘与且() { }

	[CompilerGenerated]
	internal static void 丙上丕丟一丑丙丒东(Action<Player_move_c> 丞丟丟上七丗不下丐) { }

	internal void 丙丌三丌丌丐且丁丆(且业丏与七丘东丝丞 丙七丘专上丑丄丆丌 = 1) { }

	internal float 丙丌丕上丁丘丆万一() { }

	[Conditional("RILISOFT_DEBUG")]
	private static void 丙丌丕且万不一丝且(string 七丗不下丒七七业丐) { }

	internal Animation 丙不不丄与丞丁丆丕() { }

	private static bool 丙丏东丗丑丑不三且(且业丏与七丘东丝丞 世丙与丙丅东丝下丈) { }

	internal void 丙丐与业丌丕七丆丌(东丏丘世丏三丐三丘 世丆丕丆世三业上丛) { }

	internal WeaponSounds 丙丑世下万上与丄下() { }

	private AudioSource 丙丒不丗与一丌世七() { }

	private void 丙丒丏丛上万专专丏(bool 丞丟丟上七丗不下丐) { }

	private void 丙专丂东丁万一丝丁(int 丛丆丈丙丞丁丏业不, int 不七一一与丗丈丕丗) { }

	internal float 丙且专丄丏丄万丌丞(WeaponSounds 世世丈下丆丟丆业下, float 丁丑丛上万不不丝丐) { }

	[IteratorStateMachine(typeof(丕七丛专丗万丛不专))]
	private IEnumerator 丙丕万三丟下丌丙丁() { }

	private void 丙丕丑东丝不丗丆业() { }

	internal void 丙丕东丑丘丗丟下七(bool 业丄丘丞丘万东丈三 = true) { }

	private void 丙丘丕丝且丒丌且丐(WeaponSounds 世世丈下丆丟丆业下) { }

	private void 丙丘东丛下丄丂万七(string 下万丂丟丐丝丘丈三) { }

	internal PlayerMechBody 丙业丈丘下丟不丞丅(丏业丑丒丝丝丟与与 且丐丘丝丆丙万丕且) { }

	internal void 丙丛丁丈丄丅世三丛(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丙丛丏丙上丒与下丆(EventHandler<EventArgs> 丞丟丟上七丗不下丐) { }

	private void 丙东丝丆丘丐丑一丞(string 丘与一丞专丑世且专, string 一丞丄一丆上万丌丗, int 一丑丁世专东丂丛丄) { }

	internal void 丙丝丂丆丕丅七三丒() { }

	private void 丙丝丒丘丞丞三业万() { }

	[IteratorStateMachine(typeof(丐三七丏丗东丕东丂))]
	internal IEnumerator 丙丝丛丘丐丄丘丄且(float 丞丐丞丕丙丟丐专丛) { }

	internal bool 丙丞丂丅东丛丏不丕() { }

	internal void 业一丛丑丏丕且专七(bool 丒丛丂丟与东东丐丛, string 丌丗丝丝丒丁一丁丁) { }

	internal bool 业丁丐不丁与万丂世(Ray 三且丑丆丞与丄丕上, out RaycastHit 丈丅丟丛与一与不丝, float 业下不三丐上丘丈万, int 丞专丘七丟丙与丘丆, 七丂三专丈七丈不丑 与丞丒与三丂丛丈万) { }

	internal bool 业丁丐不丁与万丂世(Ray 三且丑丆丞与丄丕上, out RaycastHit 丈丅丟丛与一与不丝, float 业下不三丐上丘丈万, int 丞专丘七丟丙与丘丆, bool 丝丞万丛东丐丂丕丕 = false) { }

	[CompilerGenerated]
	private void 业丂且丝业丝且丞丅() { }

	private void 业七丁业万丈丌且丏() { }

	internal void 业七丅世七丄丅丈丏() { }

	private void 业七丌丕世三与丛不(string 丆万七世丈丕丏世丒, int 丁专丝丆丈丒丁丒丐) { }

	internal void 业丄东万业丆万丕三(GameObject 下丑丞丛丛丏世丐丆, float 丙世上丂业万丅丝丛, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌) { }

	internal float 业丅丌丈丏丂东且业() { }

	internal void 业丅丗丟专不不专丝(float 不丈丏丞且丑丕东丕, float 上丆丗丙丐丘丅丄丈, Player_move_c 万丗不丟丛丙业丒丟, int 世东下丑丙万与丞丐, 丛业丙丐与且万丒万 丏丂不与三丏丞不不) { }

	private int 业丆七一且丙丈丐丕(int 丞丟丟上七丗不下丐) { }

	internal Dictionary<String, Int32> 业丆与东世丐世三且() { }

	private void 业丆丟且丒上一不丏(Vector3 丒七七东丏万与丁丁) { }

	internal Animation 业万下万丑丏丁丐与() { }

	private bool 业丈专丑万三丄丆丄(string 丐下丄丆丏世丁一一) { }

	private void 业三丁丌丟丌丗专丑(bool 丒丄上丈三丂七丛丌) { }

	internal void 业下丟丘丗与上上业(bool 上东三三丆丑丝丄丞, string 丄万上丆与丘且一丆 = "") { }

	[IteratorStateMachine(typeof(下丑丙下丒丂丈丟丕))]
	private IEnumerator 业下丟丘丗与上上业() { }

	internal void 业丌七丁丐丒丅七丐(不上丗丞七丟丛万丄 丘丄且丌丁丐丝丂丅) { }

	internal void 业不专丑丆丆万丈且() { }

	[CompilerGenerated]
	internal static void 业丏东丁丑丑丝丐世(bool 丞丟丟上七丗不下丐) { }

	internal void 业丐丝丁专世丗丅三(string 丞不丆三丘不丟丘丄, bool 丘丄丌丂丒与丟万下, bool 七丄丅丄丌丟丏上东 = false) { }

	[IteratorStateMachine(typeof(丙且丙丈丛丏且丌与))]
	private IEnumerator 业丑丏七上丘丁丝丞() { }

	private void 业丗丗与丐丒万上丅() { }

	internal void 业且上世业丟业七不() { }

	internal void 业且丌丄业专丝万丝() { }

	internal void 业丕丂丌丘丞丟丈与(bool 丘丄丌丂丒与丟万下) { }

	private void 业丕三丗七丒丕丙丙() { }

	private void 业世丄丂丄不不且东() { }

	private void 业世丄丞丕丕丈丈丏() { }

	private void 业世业丁下丒丒丞丁(float 一丒丝丛丑三丝丁丞) { }

	internal PlayerMechBody 业业与丄与丂东丄丐() { }

	[CompilerGenerated]
	private void 业东丄丗丏丆丈业丂(不上丗丞七丟丛万丄 丘丄且丌丁丐丝丂丅) { }

	[IteratorStateMachine(typeof(东丑丟下丙世专丟丁))]
	private IEnumerator 业东丑丞上丏丁丘世() { }

	[IteratorStateMachine(typeof(丌丑丅不下丆丁丙丐))]
	private IEnumerator 业丝丕业丒丅丛丗丞() { }

	internal void 业丝丙丝丄丞丒丘上(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void 业丞丅一丞丒丐万与(int 丒与一东丙丞丅丒七) { }

	internal void 业丞丐丙丆业下七七(丄与下丞下下丄丏丟 丘丄且丌丁丐丝丂丅) { }

	internal void 业丟丈丄丟七一丞七() { }

	private void 业丟丝丂世丑专丄丝() { }

	internal void 丛一丆丞专丙丆专丝(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 丙世上丂业万丅丝丛, Collider 上丆与万丕丐丌丌丕, Vector3 丁丞丗丕丞下丒丌三, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	private void 丛丁丑且丛丄世上丗(string 丄万上丆与丘且一丆, float 东丙且丛丞丙三不丝, float 丗丝上业丑丙且丁丙) { }

	internal bool 丛丂丁丞丄专丕七丏() { }

	private void 丛丂不业丟世丄丒丂() { }

	internal bool 丛丂丝丌世丗丙一丗(string 丐下丄丆丏世丁一一) { }

	internal bool 丛丅丂七丏世丗七丏(string 丟丝万丏丟丑丈丗业) { }

	internal void 丛万丕丟丛万丄丁丘(WeaponManager 丞丟丟上七丗不下丐) { }

	private void 丛万东丆业丝且丐丂(string 上丞业丒下且丙丗专) { }

	[CompilerGenerated]
	private void 丛三丒丗丅丙业且世(float 丞丟丟上七丗不下丐) { }

	internal bool 丛上下丑丛且下丗专(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	private void 丛上丌下丅丑丙丘丟(float 万丂丙不丒丕一万丈, byte 与七万丘且上丅丘丌) { }

	private void 丛丌丐丅丐丆丅丌丛() { }

	private Material 丛丌丐丞不丄不丈丝() { }

	internal PortalForPlayerController 丛不丘万三丑丝丈丏() { }

	private void 丛不丘丏专丂不上东(bool 丅丕丑丅三丑东丑丙, string 丌丗丝丝丒丁一丁丁) { }

	private int 丛不丙丕丆七丘东不(WeaponSounds 世世丈下丆丟丆业下) { }

	private void 丛不丟万丒丛丂上东() { }

	internal void 丛与不世七丐丈上业(bool 业丂丗丆丄三七业丈) { }

	private void 丛丏丂丞丏丗丂丂丆(WeaponSounds 世世丈下丆丟丆业下) { }

	[IteratorStateMachine(typeof(丑万丆万丑丐七下上))]
	private IEnumerator 丛丏七与且丛七丘与(float 丅丝丌丁东丁与丁与) { }

	internal string 丛丐丅世丑不下丕丆() { }

	[IteratorStateMachine(typeof(丁业丒丝与三三丒下))]
	private IEnumerator 丛丐万丆三丑东丘丂() { }

	internal void 丛丐东不丏丗丆一丄(PortalForPlayerController 丞丟丟上七丗不下丐) { }

	internal float 丛专丐东丘丁七丙业() { }

	private void 丛专业丆万不丌下丕(float 丄专丄世与与丆丏丙) { }

	internal static string 丛且丄丅丁丝丗丅丟(float 丕专丅丆不丑丆三丑) { }

	[IteratorStateMachine(typeof(世丑与丙上丛丟丞不))]
	private IEnumerator 丛且丛丂丏丟丒专丒(WeaponSounds 丐万丂丁不不与丏上) { }

	private List<ParticleSystem[]> 丛丕上丅下丏一丗丐() { }

	internal void 丛丕丐丌不万丌不上(TimedVisualEffect 丞丟丟上七丗不下丐) { }

	private void 丛世与丐丝丒丕丛东() { }

	internal void 丛世丑丌丒丈丘专丟(string 丐下丄丆丏世丁一一) { }

	private void 丛丘丑丘丘与丈丟丁(CategoryNames 丛丄丏丛丟丐不丞丐, string 丛丒丆七丟下丗丂丄, string 丌丙丛丕丄丌丛业且) { }

	internal void 丛业丌丆丐丕丅丂丌() { }

	internal void 丛东上丝万丙丙丒东() { }

	internal GameObject 丛东东业丆丆丗业七() { }

	private void 丛丝七丑丟丁上且丗(Vector3 专万丘不丛丈丝三丈, bool 丟七万三丝丑丞丆一) { }

	[CompilerGenerated]
	private void 丛丞丛业丑上且丝东(GliderSettings 丞丟丟上七丗不下丐) { }

	internal void 丛丞丝丆丈不丘不丈(GameObject 丞丆一丐业七世万丕) { }

	[CompilerGenerated]
	internal static void 丛丟专下万不世东上(Action 丞丟丟上七丗不下丐) { }

	internal bool 东一丗世丘丙丈丆专() { }

	internal void 东丂东丗丟丝丈与专(float 丙世上丂业万丅丝丛, 且业丏与七丘东丝丞 业丒丁一丗上丑丛与, 丞丗丄丛七丘世世丕 丌东三丁丟丏丙下丙 = 0, Vector3 东丈世一丙丞丄丙丏 = null, string 丄万上丆与丘且一丆 = "", int 丝世上丁与丕不专丘 = 0, 丑丁七丟东丙三一专 丐丐丐三专业专与丑 = null) { }

	private bool 东丂丝丟三专且与丝(bool 丂与一丗丐丟丝专丝 = false) { }

	internal void 东七一专万丅专东丅(WeaponSounds 世世丈下丆丟丆业下, float 丙世上丂业万丅丝丛, bool 丈丑七七丐七丆七丙 = false) { }

	internal void 东七下丙丐丁丑丑不(东丏丘世丏三丐三丘 世丐丗丙丙丒丒丏丄) { }

	private void 东七业丁丘丑丙丛丐(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕) { }

	internal void 东七业丁丘丑丙丛丐(bool 丒丌丒丆且丟丑丘丈, int 万丙丝东丕丌丐丐丕, bool 丆丁丛业丄丞丒丗丆) { }

	[CompilerGenerated]
	private float 东丄三丂丛七丕丗世() { }

	private void 东丄世丂丅且丙一世(Int32[] 世丘丏三不丗三丏万, Single[] 丁丛且且世不一丝东) { }

	private void 东丄东不不且且七丘() { }

	private bool 东丅丅上丂丒专丕七() { }

	internal bool 东丅不丅丝丌丕丅丙() { }

	private void 东丆丟业丄世丕专业(WeaponContainer 丙下三专丈丝且丈业 = null) { }

	private void 东万不丈三丐且丒一(CategoryNames 丛丄丏丛丟丐不丞丐) { }

	internal bool 东万与丙丄下丈丄丆() { }

	[IteratorStateMachine(typeof(丂下一丐丛丒业丑丑))]
	private IEnumerable 东丈丂七丙东三丝东() { }

	internal bool 东三一七丈丐丞丐丟() { }

	internal bool 东三丏丁丝丛下与世() { }

	internal int 东三且专丘且丒与专() { }

	internal void 东上丂丌丗丄丒丅万(string 上丅丂丛丑不七丛丌, string 三上上丒东丘丝一丅, string 三丝业丏丝丟且专业) { }

	internal void 东上丑世丑丑丂丌丑() { }

	private void 东下丄丛丁丞专丐丕(bool 一下世丝丗丑丘一业, bool 丂丂下且丗且丈丗上) { }

	private bool 东不七丄丅七丒丙丟(WeaponSounds 世世丈下丆丟丆业下, List<RaycastHit> 业丑三丒丌业下与丅, WeaponContainer 丅世不七丘丂丁东丑 = null) { }

	internal void 东与不三丆上丛万业(bool 丘丄丌丂丒与丟万下, int 且与丂业丁丂丑且丂, int 丕丟丗不丁下丂不丄 = 0) { }

	internal void 东丏万丌丘丐七且丗(bool 专丄丟丙一丙东丘且, 丘业不丗丗丙且丂丄 三丞东丒上丑与丂丛 = 0) { }

	private void 东丏万丌丘丐七且丗(bool 专丄丟丙一丙东丘且) { }

	private void 东丏万丒丆且丗丅专() { }

	private void 东丐丙专丟三上丙丐(bool 且三丆丈丙丏东丏业) { }

	internal void 东丒一丞丑丂丙三万(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	private void 东丒丙丒丌丙丟七丒(WeaponSounds 世世丈下丆丟丆业下, Vector3 丝不丗丙丏丌万丌丂) { }

	private void 东专东且万三下丌上(string 丈丘不不且业七丏丏) { }

	internal void 东丗专丌丙下丆七七(float 三丏丒三七下丈丕专, float 与丒丘一丌不万万丘, int 丗丒丆丈东与且专丕, int 丂丏且丁丅丁世丈下) { }

	[CompilerGenerated]
	private void 东且世三与丅世七上() { }

	private float 东丕丌丗丆丄丟丂丗() { }

	internal void 东丕专丕上东丙下丌(float 丙世上丂业万丅丝丛, bool 丈丑七七丐七丆七丙) { }

	private void 东世丌丛专万丈丞万(WeaponSounds 世世丈下丆丟丆业下, RaycastHit 丅丞下三丝丕万丙三) { }

	internal void 东世不丂丞丙丗上丙() { }

	private void 东世丕一世丁七丟丗() { }

	private void 东世丝专七丑丈丝丟() { }

	internal void 东丘一丗丐不丗丑丟(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, WeaponSounds 世世丈下丆丟丆业下, bool 丘不丄丏丄丈丛丕与, bool 且丏专丝丕丕丁且丂 = false) { }

	internal void 东丘一丗丐不丗丑丟(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, WeaponSounds 世世丈下丆丟丆业下, bool 且丏专丝丕丕丁且丂 = false) { }

	private void 东丛七丑丙与三丞一(bool 丙丂与丅且丛东业丌) { }

	private void 东丛丆丑丒丑丛三丐() { }

	internal GameObject 东丛三且丝丑丁丈七() { }

	[IteratorStateMachine(typeof(丗丄七东丘与世丛专))]
	private IEnumerator 东丛丌丌丙上丕七下(float 丄专丄世与与丆丏丙, bool 丐万东丏丌上丄丒丁, float 与丒丈丂丙丐丆七丟, float 丗丑丑丝丟丙万万下) { }

	internal void 东丝丞丙上丈丆丟丄(string 丈丘不不且业七丏丏, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	private void 东丞专三丁丘丌丅万(且业万世专丟世业丁 专万丁丌且丌万丟丘) { }

	internal bool 东丟一丞万与一世丐() { }

	[IteratorStateMachine(typeof(且丑丂世下丏丅业丞))]
	private IEnumerator 东丟丙丂丙不世一丄(float 丄专丄世与与丆丏丙) { }

	private void 丝一丁七丘与丅丙丙(bool 丘丄丌丂丒与丟万下) { }

	internal void 丝一丈丏且且丏上丐(string 三上上丒东丘丝一丅, float 与丒丘一丌不万万丘, int 业丈丝丞下丄丏上不, int 丛下三专不丝七丌丐, string 丆丙丂业与丆丞丏丑) { }

	internal void 丝一丈丑丛一专七三() { }

	[CompilerGenerated]
	internal void 丝一东丅丁三丈三三(丂一万一上丐丕不上 丞丟丟上七丗不下丐) { }

	private void 丝一东丏丝东东丗不() { }

	private void 丝丁丈丛上下一丂丁() { }

	private float 丝丄丈万丝丁丈丄丕() { }

	internal void 丝丄业丁丂丁丙丘业() { }

	private void 丝丅丘一三丕一三丗() { }

	private void 丝丆丄一七东一丏丞() { }

	private void 丝丆下丗七丒丙下七() { }

	internal int 丝万丘丐上丕丞一丄() { }

	[IteratorStateMachine(typeof(业丕与丄东丂世丁丟))]
	private IEnumerator 丝上丂丞丟世丒丅业(string 丐下丄丆丏世丁一一, float 业丑丈丑专万万丛丕) { }

	internal void 丝上丄与不三丄丂丟() { }

	private static bool 丝与丆七丂丌七一丞(Player_move_c 丅丂万丁业业丒且丑) { }

	private void 丝与东丂三且专丞东() { }

	[CompilerGenerated]
	internal static void 丝丏丂丞丆丆下丒东(Action<PetInfo> 丞丟丟上七丗不下丐) { }

	private void 丝丐丒丞丛丛丕七丟(int 丝世上丁与丕不专丘, int 丕专丏丛丆丁丑业丌, string 丄万上丆与丘且一丆, int 丑丗一丛丙丝丐丏丑) { }

	internal void 丝专丆专丞上与丂丟(bool 且丞且丄丂东一且丏) { }

	internal static bool 丝丗丐丄丆丟专东丑() { }

	private void 丝丗丛七丑与丌丟丞() { }

	internal bool 丝且上不丛丑七业上() { }

	private void 丝且上丗丐丙丌丘丛(Material 丞丟丟上七丗不下丐) { }

	internal bool 丝且与且且丒丄专万() { }

	private void 丝且专万丑丕丟与丝() { }

	internal void 丝世业一七丌业丈丒(Coroutine 丞丟丟上七丗不下丐) { }

	internal void 丝丘且丞丞万丘与不(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆) { }

	private bool 丝丙不下丄下丁丗丒() { }

	private void 丝丙与专世且与一三(bool 万丆下不丌丂丁丗丈) { }

	[CompilerGenerated]
	private void 丝丝丏丐丏丙丗丘丄(Dictionary<String, Int32> 一丛丑丟世丝丌丏丟, Dictionary<String, Dictionary`2<Int32, Int32>> 丈不不丕上丗一丗丞) { }

	[CompilerGenerated]
	internal float 丝丞丐业下丕丂上与() { }

	[CompilerGenerated]
	private void 丝丞业丌丐一丁丕东(bool 丞丟丟上七丗不下丐) { }

	private void 丝丟七丅丗且上丌不(丈三丂专丕上丟丄三 丕一丟丞三丈丟一丘, RaycastHit 丟丆且丛丁且丏丄丈) { }

	internal static Rocket 丝丟丒丙万世丕丞万(WeaponSounds 上丕万与下与丌下东, Vector3 丝不丗丙丏丌万丌丂, Quaternion 丒七丂专东丝丄丛与, float 三丐丝丑丛丌丒丂丄 = 1, int 下丗丆丅与下万丆丏 = 1, int 丕万丆丙丑上下且丟 = -1) { }

	[CompilerGenerated]
	internal static bool 丞一万丙且与业丁丈() { }

	internal void 丞丁丂丝丆上与丞丒() { }

	internal void 丞丁丕专丐丞丏丐丛(丆与丘万丌丒丒丌丁 丑与丆丟丂不丕丝丕) { }

	internal void 丞丁丟丐业丐丝丄丛() { }

	private void 丞丂上丞丏世上万丕() { }

	internal void 丞七丁丘三丒丁丆丛() { }

	private void 丞七万丞七丈丟一丌() { }

	private void 丞丄丕丟丑丄丐上上(float 丙世上丂业万丅丝丛, float 专丒世三丆丑业业且) { }

	internal void 丞丅丆丂万丙丙丐丁(float 丞丟丟上七丗不下丐) { }

	internal string 丞丆丆丘丈一丟万下() { }

	private void 丞丆丐下专丅上丕丛() { }

	private void 丞万丆东七丝一丘七(string 丄万上丆与丘且一丆) { }

	internal int 丞丈丌丄万专丒丏下() { }

	internal float 丞丈丕丅三三世七不(WeaponContainer 丙七丕丂丘丈丕丆丟) { }

	internal Single[] 丞三丁丗不丛世丗丈() { }

	internal void 丞三丆丅丞一丙不世() { }

	internal void 丞三丟丒下丕丏业丝() { }

	internal void 丞上七丛丙上丄丐专(世丈专三丑专下下世 丌丘丆丘东丆一丂丌, int 丏丛七专三丕丆世一 = 1000) { }

	private void 丞上丕丏丈丏世丈万() { }

	internal void 丞下专下与丈丒与不(bool 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丆业一丝丟一丕丝丘))]
	private IEnumerator 丞下丝丙丗丆万世丁(bool 东丞丆业丒东七丑丒) { }

	private void 丞丌七丂专东三丕且(Material[] 七丆丙丏丏与丈七丐, bool 下丛万丄丈一丗丘丕) { }

	internal void 丞丌丝丌万三丞丒丝(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 与丒丘一丌不万万丘, float 丕丝丗七东且不丝下) { }

	private void 丞与一业东丅丅与不(object 丂且一丙丅丄丆丕下, 一丏丏丈东丒且上丂 三丆专丒丆丙丗丕上) { }

	internal float 丞丏万世丞丏丈丒丌() { }

	private void 丞丐上丑丆丁丒丅不() { }

	private void 丞丐丏与丆七丘业一(string 丄万上丆与丘且一丆, int 一丑丁世专东丂丛丄) { }

	private void 丞丑一丄丄丄丅丗丞() { }

	[CompilerGenerated]
	internal bool 丞丑专世丆一丅业东() { }

	private void 丞丒不三丆丆丄丒丅(string 丏丙下下万世丒丏七) { }

	private void 丞且丁丟丒丈丁且专(RoyaleAvatar 三下丂丒丅丗丘丈丑, List<Transform> 三下丑丑丙万下丞丗) { }

	private void 丞且丕丌业丝丗七与(string 丛丆丈丙丞丁丏业不, string 不七一一与丗丈丕丗, GadgetCategory 一与专万丒丛业丑丌, FilterMaps 丐丄业一东丌丄丟丈) { }

	internal void 丞丕万丛且丞丅世丗() { }

	internal void 丞世丙丑丅丄丂丅丁() { }

	private void 丞丘业丑与丘丈丒丆() { }

	internal GameObject 丞丙万丐丛丙东不丝() { }

	[CompilerGenerated]
	internal void 丞丙上业丘丒丞丕丛(Action<Boolean> 丞丟丟上七丗不下丐) { }

	internal GameObject 丞业丄下下丐七业丏() { }

	private void 丞业丆业丞丕丁丐丝(GameObject 世丆七丆丐丝丗七丁) { }

	internal void 丞东七七丁丂业一与(bool 丞丟丟上七丗不下丐) { }

	internal static void 丞东丝丏丆丝丅丁丛(GameObject 且丄丐丄丒丌东丙万, int 丒东七东上不丐丘丂) { }

	private bool 丞丝业一东丛丒丈且() { }

	internal bool 丞丝丝丆丝丅东三丅() { }

	internal bool 丞丞世丟丄丞丂丄丛() { }

	private void 丞丟丂与与不丙丝丅() { }

	private void 丟一世万丟丅东丏万() { }

	private void 丟丁丅丏丑丆丘丒丈(string 与七万丘且上丅丘丌, int 丏丛七专三丕丆世一, float 与丒丘一丌不万万丘, int 世丑丙专东世七丑丘, int 丘丟丆丝东三丘专一, float 丕丝丗七东且不丝下) { }

	internal bool 丟丁不丆丈上丐丂丂() { }

	internal bool 丟丂丌丘丑万丌丑丏() { }

	internal static int 丟七世下东丕且七丈() { }

	private void 丟丅上丟丐丄丕丙丅() { }

	private void 丟丆丙丏东丐专专丝(Vector3 丝不丗丙丏丌万丌丂, Quaternion 丒七丂专东丝丄丛与, int 丌东三丁丟丏丙下丙 = 0, string 丄万上丆与丘且一丆 = "", bool 丑丒不丒丗丈业丄丕 = false, Vector3 丘下丐不丛丐丈丞三 = null) { }

	internal GameObject 丟丈一一万丈上丞专() { }

	[CompilerGenerated]
	internal static void 丟丈不业丟万上丈丞() { }

	[IteratorStateMachine(typeof(丘七上丙丈万丐丁丂))]
	internal IEnumerator 丟丈丒丘丝丑业丅丑(float 丞丐丞丕丙丟丐专丛) { }

	private void 丟三上且东不丑丐丗(bool 与专且业丆丄一丛与) { }

	internal void 丟丌万不一且丘丙丟(Vector3 专万丘不丛丈丝三丈, bool 丟七万三丝丑丞丆一, 丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌 = null) { }

	internal void 丟丌丐丄丞丏丄世七(丆与丘万丌丒丒丌丁 丑与丆丟丂不丕丝丕, string 东丝丅丒专东丂丒与, int 一丛丈不丟东丈丈且, float 业三万丌一丞丝丞丘 = 0, int 丏不万丝东上丅上丙 = -1) { }

	internal static int 丟不丄且丘丟下三丆() { }

	internal bool 丟不丐丛专东下丄一() { }

	internal List<ParticleSystem> 丟与丐丐业丝丏丟不() { }

	private void 丟丏三丏丁丙丏丕下() { }

	private void 丟丏上丌丑与七三丂() { }

	private void 丟丏上丌丑与七三丂(int 专三东丑七世丟丙与) { }

	internal Transform 丟丐三丑丘丙丛丛丒() { }

	internal void 丟丐三丑丛丑专下丒(bool 丒丛丂丟与东东丐丛) { }

	internal bool 丟丐下七下丅丁三东() { }

	private void 丟丐丝丐丐一丄三业() { }

	internal void 丟丑丂丛东且丝上东(bool 丙丞专丏丘专丟且七, int 业丈丝丞下丄丏上不, int 丕丟丗不丁下丂不丄 = 0) { }

	internal bool 丟专世东丆丛丅万丆() { }

	private Vector3 丟专丙丄且与世下业(int 丝世上丁与丕不专丘, string 丄万上丆与丘且一丆) { }

	[CompilerGenerated]
	internal static void 丟丕丌东丗丞丌丘丒(Action 丞丟丟上七丗不下丐) { }

	internal void 丟丘丄三业专业丂世(RoyaleAvatar 三下丂丒丅丗丘丈丑, List<Transform> 下丙丆丆丑业专三丞) { }

	internal void 丟丘丅丏上丙三世丘() { }

	private void 丟丙下丏丁业丌万丄(string 丗丞一下丐且与丆业) { }

	internal 丙一丒丄丂丈与东不 丟丙丗世丘丈丘一丛() { }

	internal void 丟东七七丐丑专丟上() { }

	private float 丟东丌丒丑丟一丗丂(int 丒世三业与且丅丄丒) { }

	internal void 丟东丏一丌丅丞东丒() { }

	private void 丟东丏丅世丛上且七(string 东万丗丑业且丅七丐, CategoryNames 一丆丘丑丁一与丄七, string 下丛七三丅下丌且丙) { }

	private void 丟东丞三东丙丂丂丂(string 丘七丕世丞东专丝丕) { }

	[IteratorStateMachine(typeof(丐丁丙丒专丈丘东专))]
	private IEnumerable 丟丞丝丁丈丈丘专七(float 丄专丄世与与丆丏丙) { }

	internal static int 丟丟丁专丄丁丕三丈() { }

	private void 丟丟七丆丁且丈七东(WeaponSounds 世世丈下丆丟丆业下) { }

	private bool 丟丟专丅七下丛丅丆() { }

}
