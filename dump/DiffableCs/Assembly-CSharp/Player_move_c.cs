//Type is in global namespace

internal sealed class Player_move_c : VTableHolder, 丌三业丗丞与丕下丅, 丄丈上丞丑丅丘与东, 七业丅业丅丞丘丂丈, 丕丏丞与三丝丟三丙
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

		internal void 七七丟丘万丘三丞丛(Transform t) { }

		internal void 七且丛下丛不丂上业(Transform t) { }

		internal void 丈东丈丏丑丏丛丌业(Transform t) { }

		internal void 上业且世丛业丙丕上(Transform t) { }

		internal bool 丌丕上三丑丑世丕一(业与七丁丙丄丁丒丌 maker) { }

		internal int 丌丕丐丒东丂下不丌(RaycastHit a, RaycastHit b) { }

		internal void 丌丞丒丏下七上丝万(bool success) { }

		internal void 丑业与上丝丛上丗丄(Material m) { }

		internal int 世丌不丑丄丗丑丗专(RaycastHit a, RaycastHit b) { }

		internal int 世业丑与丑丘丂且与(RaycastHit a, RaycastHit b) { }

		internal void 丙丄丑丝丟丐专丁业(Transform t) { }

		internal void 东丙丈万下不丑万上(Transform t) { }

	}

	public class BonusAttackAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusAttackAdditionalOptions(float 丙丐丂丙专上下丈丆, float 丏一丒上丛丝丏三丌) { }

	}

	public class BonusSpeedAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusSpeedAdditionalOptions(float 丙丐丂丙专上下丈丆, float 丏一丒上丛丝丏三丌) { }

	}

	public class EffectAdditionalOptions
	{
		[SerializeField]
		internal int SenderPixelID; //Field offset: 0x10
		[SerializeField]
		internal float Time; //Field offset: 0x14

		public EffectAdditionalOptions() { }

		internal string 丒丟下丌丕三丈丈业() { }

	}

	public class ElectricShockAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal ElectricShockAdditionalOptions(float 丙丐丂丙专上下丈丆, float 丏一丒上丛丝丏三丌) { }

	}

	public class MultiplierEffectAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float multiplier; //Field offset: 0x18

		internal MultiplierEffectAdditionalOptions(float 丏丆丟一丅东丕东上, float 丏一丒上丛丝丏三丌, int 丅丕不且丙业丏丄丛) { }

	}

	[CompilerGenerated]
	private sealed class 一七一丁丅东三丝丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一七一丁丅东三丝丞(int <>1__state) { }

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
	private sealed class 一七丟丁丝与丂业丅 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一七丟丁丝与丂业丅(int <>1__state) { }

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
	private sealed class 一丆三丝丕丟万专丁
	{
		public bool survivalDeathInMutation; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 一丆三丝丕丟万专丁() { }

		internal void 丝丆丒业万下丂丏丝() { }

	}

	[CompilerGenerated]
	private sealed class 一业丄下丞丐丌专丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一业丄下丞丐丌专丑(int <>1__state) { }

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
	private sealed class 丁丅下不业三丛世业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 丌不丒东且丌丅丞丗 <request>5__2; //Field offset: 0x28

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
		public 丁丅下不业三丛世业(int <>1__state) { }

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
	private sealed class 丁丌上丄丈丄七丟东 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丌上丄丈丄七丟东(int <>1__state) { }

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

	internal enum 丁丏丒丞丗丈丘丑世 : int
	{
		Default = 0,
		Red = 1,
		MarineOps = 2,
		Green = 3,
	}

	[CompilerGenerated]
	private sealed class 丁且丕丒丞丏下丁丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁且丕丒丞丏下丁丆(int <>1__state) { }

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
	private sealed class 丂七三丁专丒丂三丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂七三丁专丒丂三丝(int <>1__state) { }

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
	private sealed class 丂与丟丑万丗丙丐下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂与丟丑万丗丙丐下(int <>1__state) { }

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

	public struct 丂丗丆专业丅东且丛
	{
		internal Vector3 上丁丄东专丅丂丏下; //Field offset: 0x0
		internal string 一丐丅世丑丑丙丞且; //Field offset: 0x10

	}

	[CompilerGenerated]
	private sealed class 丂东下万专七东上上 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂东下万专七东上上(int <>1__state) { }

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
	private sealed class 丂东丟丐一丑与丈丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂东丟丐一丑与丈丆(int <>1__state) { }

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
	private sealed class 丂丞丕世丛专三丆万 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丂丞丕世丛专三丆万(int <>1__state) { }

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
	private sealed class 七一丘丌丞东万丘丛 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七一丘丌丞东万丘丛(int <>1__state) { }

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
	private sealed class 七不七万下丆丛丞三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 七不七万下丆丛丞三(int <>1__state) { }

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
	private sealed class 丄不丑丁上丙丐上丌
	{
		public int weaponIndex; //Field offset: 0x10

		public 丄不丑丁上丙丐上丌() { }

		internal bool 三万上东丅业丌丑不(三东不丁丟丛专一丝 ww) { }

	}

	[CompilerGenerated]
	private sealed class 丄丏专丙丗丕世一三 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丄丏专丙丗丕世一三(int <>1__state) { }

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
	private sealed class 丄世丙丁丕上丈丙丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丄世丙丁丕上丈丙丗(int <>1__state) { }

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

	public struct 丅丙丑丁上丐与丅丗
	{
		internal string 丘业丑丕丕丅丙与不; //Field offset: 0x0
		internal float 丏一丒上丛丝丏三丌; //Field offset: 0x8
		internal int 丂丒丂丅丐丐东一丟; //Field offset: 0xC
		internal int 丐丑丛丙丛万丁丑不; //Field offset: 0x10
		internal bool 丁丂丒一丗丈七丟与; //Field offset: 0x14
		internal Texture 丁丆丏丏丕世上丅丕; //Field offset: 0x18
		internal string 一丛丛丑七丛丒丙丝; //Field offset: 0x20
		internal string 丛丒且丌丛丂七丌丄; //Field offset: 0x28
		internal string 与丒丛丝丗世不不万; //Field offset: 0x30

	}

	[CompilerGenerated]
	private sealed class 丅东丈丁与三下东不 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丅东丈丁与三下东不(int <>1__state) { }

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
	private sealed class 丅东专丘与七丝丁丛 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丅东专丘与七丝丁丛(int <>1__state) { }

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
	private sealed class 丆丁一丒丗丗上丆一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丞丄丁丏下丒丕一一 activeEffectType; //Field offset: 0x20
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
		public 丆丁一丒丗丗上丆一(int <>1__state) { }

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

	public enum 丆七丂不万万丆与下 : int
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
	private sealed class 丆丄丘丑丌专丘丂一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆丄丘丑丌专丘丂一(int <>1__state) { }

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
	private sealed class 丆丅不丄丞世丒丞丑 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		private 七丌丆一丒上一丏丕 <skin>5__3; //Field offset: 0x60
		private string <prefabPath>5__4; //Field offset: 0x68
		private 丌不丒东且丌丅丞丗 <weaponRequest>5__5; //Field offset: 0x70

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
		public 丆丅不丄丞世丒丞丑(int <>1__state) { }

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
	private sealed class 丆丅丏专丒三七且丈 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆丅丏专丒三七且丈(int <>1__state) { }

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
	private sealed class 丆与与丝不丌上世丅 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆与与丝不丌上世丅(int <>1__state) { }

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

	public struct 万七丝丝丏东丁丒上
	{
		internal 丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅; //Field offset: 0x0
		internal float 丑丘一东丟丗丒丐不; //Field offset: 0x4
		internal float 七与丌丟丏丌下专丛; //Field offset: 0x8
		internal int 丒一东丈丏丆下丏且; //Field offset: 0xC
		internal string 一丐丅世丑丑丙丞且; //Field offset: 0x10
		internal 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐; //Field offset: 0x18
		internal bool 丏不丕丗丕世丗丗与; //Field offset: 0x1C

		internal 万七丝丝丏东丁丒上(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, float 丞上丁七且丂业七丅, float 不丞丈丌东丁丁丂丞, float 七与丌丟丏丌下专丛, int 丒一东丈丏丆下丏且, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, bool 丏不丕丗丕世丗丗与) { }

		internal 万七丝丝丏东丁丒上(float 不丞丈丌东丁丁丂丞, WeaponContainer 丌丝丗三与丕丈丐丄) { }

		internal 万七丝丝丏东丁丒上(float 不丞丈丌东丁丁丂丞, WeaponSounds 丙一下丒丗万一三丐) { }

		internal 万七丝丝丏东丁丒上(float 不丞丈丌东丁丁丂丞, WeaponInfoForPoison 丙一下丒丗万一三丐) { }

	}

	public enum 万丈上丙专丞丕三丅 : int
	{
		Equip = 0,
		Regeneration = 1,
		Bonus = 2,
		InjuryHeal = 3,
		Weapon = 4,
	}

	public struct 万世丐丒丝丐丏丅万
	{
		internal 万世丞与万下丅丆下 七不与丅丛丌下东三; //Field offset: 0x0
		internal string 丕业丈丟丈与丛上丁; //Field offset: 0x8
		internal int 丂不丞七丌丞丄丂世; //Field offset: 0x10

		internal 万世丐丒丝丐丏丅万(万世丞与万下丅丆下 七不与丅丛丌下东三, string 丕业丈丟丈与丛上丁, int 丂不丞七丌丞丄丂世) { }

	}

	[CompilerGenerated]
	private sealed class 万世丗且世且丛丂丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万世丗且世且丛丂丟(int <>1__state) { }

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

	public enum 万世丞与万下丅丆下 : int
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

	public enum 丈丆上丟三丘上丁不 : int
	{
		Ammo = 0,
		Health = 1,
		Armor = 2,
		Grenade = 3,
	}

	[CompilerGenerated]
	private sealed class 丈不丂丛不丟丟万丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丈不丂丛不丟丟万丌(int <>1__state) { }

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
	private sealed class 丈丐万丂丛丈下丒丕 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丈丐万丂丛丈下丒丕(int <>1__state) { }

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
	private struct 丈丕丕丑三丂丘与丅
	{
		public 三东不丁丟丛专一丝 weapon; //Field offset: 0x0
		public ItemRecord itemRecord; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丈世丗丒丆丄且丘丘 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丈世丗丒丆丄且丘丘(int <>1__state) { }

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
	private sealed class 丈丙万七丝丆丒丟丘
	{
		public ItemRecord rec; //Field offset: 0x10

		public 丈丙万七丝丆丒丟丘() { }

		internal bool 万专下丄丅丙丝且丄(三东不丁丟丛专一丝 w) { }

	}

	[CompilerGenerated]
	private sealed class 三一丏东丐丆丁丛丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 三一丏东丐丆丁丛丆(int <>1__state) { }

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
	private sealed class 三丈下上且上丕丞丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 三丈下上且上丕丞丛(int <>1__state) { }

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

	private enum 上丆三丞七丂丝丄业 : int
	{
		None = -1,
		NotActivated = 0,
		WaitingForAttack = 1,
		Attacking = 2,
	}

	[CompilerGenerated]
	private sealed class 上丏丏丑世业丙且丌
	{
		public 丑不七丐万三业七丟 effect; //Field offset: 0x10

		public 上丏丏丑世业丙且丌() { }

		internal bool 业丟东丂丄东丛丝一(EffectSound x) { }

	}

	public enum 上丗丗丏丌丟丘丝丗 : int
	{
		Health = 0,
		Armor = 1,
	}

	[CompilerGenerated]
	private sealed class 下丆丂丏丌丁丏丄丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 下丆丂丏丌丁丏丄丝(int <>1__state) { }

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
	private sealed class 下丏丁丗专丄丐七丙 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string avatarName; //Field offset: 0x28
		public string <>3__avatarName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<丙丛七丙丛丒且丁且> <request>5__2; //Field offset: 0x40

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
		public 下丏丁丗专丄丐七丙(int <>1__state) { }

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
	private sealed class 下且不丒丝上丟丟丞
	{
		public string weaponName; //Field offset: 0x10

		public 下且不丒丝上丟丟丞() { }

		internal bool 三且丙万丂三丕上不(三东不丁丟丛专一丝 x) { }

	}

	[CompilerGenerated]
	private sealed class 丌丂丗丗专丕丈世丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌丂丗丗专丕丈世丆(int <>1__state) { }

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
	private sealed class 丌丄丘世且三丞丏丝 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌丄丘世且三丞丏丝(int <>1__state) { }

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
	private sealed class 丌与上不七不丏世丅 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌与上不七不丏世丅(int <>1__state) { }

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

	public struct 丌业三丘丝专业且丄
	{
		internal List<RaycastHit> 专丗丂七丗丕丏丒丈; //Field offset: 0x0
		internal bool 丄一三丕丑业丅一丕; //Field offset: 0x8
		internal float 丝丝世万丗丂丙东丄; //Field offset: 0xC
		internal Ray 七丝一丆专丐丕丘丂; //Field offset: 0x10
		internal Vector3 丛丈丗业一丁丝丞丆; //Field offset: 0x28

	}

	public enum 不丂三丙七上丞丘丘 : int
	{
		None = 0,
		Health = 1,
		Injured = 2,
		Mech = 3,
	}

	[CompilerGenerated]
	private sealed class 不丘丌世专丝东专丅 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不丘丌世专丝东专丅(int <>1__state) { }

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
	private sealed class 与七不三与丆丅丟丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与七不三与丆丅丟丛(int <>1__state) { }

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
	private sealed class 与下丗丟丒丞且丕万
	{
		public float stencil; //Field offset: 0x10

		public 与下丗丟丒丞且丕万() { }

		internal void 丂丙丞丛三下丏上七(Material m) { }

		internal void 丌丐丘丑上丌上丂与(Material m) { }

		internal void 世丌丘上世丗丐丂丟(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 丏上丗丟上丟丐丄丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏上丗丟上丟丐丄丝(int <>1__state) { }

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
	private sealed class 丏丑三丐丙七丗万丕 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丑三丐丙七丗万丕(int <>1__state) { }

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
	private sealed class 丏丞万丆业丛七上丂 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丞万丆业丛七上丂(int <>1__state) { }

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
	private sealed class 丐丆丕七丁丅丐丛丗 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐丆丕七丁丅丐丛丗(int <>1__state) { }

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

	public struct 丐丘一丝丄东丅丛万
	{
		internal string 丘东丁丆丒丂专丑东; //Field offset: 0x0
		internal string 丟丐丕东丘丐专丗丗; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丐业丞丛世丟丗不与 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐业丞丛世丟丗不与(int <>1__state) { }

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

	public struct 丐东下万世丏上且丞
	{
		internal 丙不丄丗丐丗东与三 七不与丅丛丌下东三; //Field offset: 0x0
		internal float 丘丕丏丂丂丝业三丕; //Field offset: 0x4
		internal Player_move_c 丑丝东不且丂七且丞; //Field offset: 0x8
		internal EffectAdditionalOptions 丅丒丘万丘下丗丕一; //Field offset: 0x10

		internal 丐东下万世丏上且丞(丙不丄丗丐丗东与三 七不与丅丛丌下东三, float 丏一丒上丛丝丏三丌, int 丑丝东不且丂七且丞 = -1, EffectAdditionalOptions 丏专一丆丛丝丈一下 = null) { }

		internal 丐东下万世丏上且丞 专丏东上丗业万丏丗(float 丏一丒上丛丝丏三丌) { }

		internal 丐东下万世丏上且丞 专丏东上丗业万丏丗(float 丏一丒上丛丝丏三丌, int 丑丝东不且丂七且丞) { }

	}

	[CompilerGenerated]
	private sealed class 丑一三下丟丄丆三一 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑一三下丟丄丆三一(int <>1__state) { }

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

	public enum 丑丐丅丒丑丁下东丑 : int
	{
		XRay = 0,
		IRay = 1,
	}

	[CompilerGenerated]
	private sealed class 丑丕丘丈丂丑丅不丘
	{
		public ItemRecord record; //Field offset: 0x10

		public 丑丕丘丈丂丑丅不丘() { }

		internal bool 丁丌三东世上丕丛东(三东不丁丟丛专一丝 x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丘丆东世业丕一丌 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丘丆东世业丕一丌(int <>1__state) { }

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
	private sealed class 丒丅世丈丗与世丌七 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private 丑丕丘丈丂丑丅不丘 <>8__1; //Field offset: 0x30
		private float <armRaceChangeWeaponTime>5__2; //Field offset: 0x38
		private float <armRaceWaitTime>5__3; //Field offset: 0x3C
		private string <prefabPath>5__4; //Field offset: 0x40
		private 丌不丒东且丌丅丞丗 <weaponRequest>5__5; //Field offset: 0x48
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
		public 丒丅世丈丗与世丌七(int <>1__state) { }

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
	private sealed class 丒丒万一丟丘与丝东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 丌不丒东且丌丅丞丗 <request>5__2; //Field offset: 0x28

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
		public 丒丒万一丟丘与丝东(int <>1__state) { }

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
	private sealed class 丒业丂丕东丙丑丒丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丒业丂丕东丙丑丒丏(int <>1__state) { }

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
	private sealed class 专丁丙不丆丈丞丁世 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专丁丙不丆丈丞丁世(int <>1__state) { }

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

	public struct 专丂丛丈七丆丅三丘
	{
		internal string 丐丌丏七世业丞东三; //Field offset: 0x0
		internal int 丌世业东丐业上丞丝; //Field offset: 0x8
		internal string 与三一万丐丄三三下; //Field offset: 0x10
		internal string 与且世且三丄丒丙丙; //Field offset: 0x18
		internal int 不七丒丙丟世丙下丐; //Field offset: 0x20
		internal string 丟东东丟丗丛丝世丐; //Field offset: 0x28
		internal Color 丘丕丘七丅东与不丐; //Field offset: 0x30

		internal 专丂丛丈七丆丅三丘(string 丐丌丏七世业丞东三, int 一业丈丘丝上丘丘丕, string 与三一万丐丄三三下, string 与且世且三丄丒丙丙, int 世丙专丕丑丄上丘七, string 丟东东丟丗丛丝世丐, Color 丘丕丘七丅东与不丐) { }

	}

	[CompilerGenerated]
	private sealed class 专业丕丏丈丒丒上丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专业丕丏丈丒丒上丆(int <>1__state) { }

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
	private sealed class 丗丈丌东丁且业丂丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗丈丌东丁且业丂丛(int <>1__state) { }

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
	private sealed class 且七丘世丐七且丅丁 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且七丘世丐七且丅丁(int <>1__state) { }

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
	private sealed class 且丈世丑三丙三丑丑 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丈世丑三丙三丑丑(int <>1__state) { }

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
	private sealed class 且丘丏七丐丏专且丙 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丘丏七丐丏专且丙(int <>1__state) { }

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

	public enum 丕丌专丌丒与丛丆东 : int
	{
		None = 0,
		Health = 1,
		Armor = 2,
		Injured = 3,
		Mech = 4,
	}

	[CompilerGenerated]
	private sealed class 丕不丅丐丙丘东一下 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕不丅丐丙丘东一下(int <>1__state) { }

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

	public enum 丕丒丅上丗七丌业丁 : int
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
	private sealed class 丕丝丙下丞一丁丄丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕丝丙下丞一丁丄丑(int <>1__state) { }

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
	private sealed class 丕丝丛丆丝丆丄丁不 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕丝丛丆丝丆丄丁不(int <>1__state) { }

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
	private sealed class 世丁丑不丒丙丆丅不 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丁丑不丒丙丆丅不(int <>1__state) { }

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
	private sealed class 世三且不丕一丟上丙 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世三且不丕一丟上丙(int <>1__state) { }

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
	private sealed class 世下业丐丒下丝丌丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世下业丐丒下丝丌丝(int <>1__state) { }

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
	private sealed class 世丐且丐丌且丟一三 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string trailName; //Field offset: 0x28
		public string <>3__trailName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<丙丛七丙丛丒且丁且> <request>5__2; //Field offset: 0x40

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
		public 世丐且丐丌且丟一三(int <>1__state) { }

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

	private class 世丘下丏丏七世三业
	{
		internal 世一世丝三丅丗东丏 上世业且丁丝且丆丘; //Field offset: 0x10
		private int 丆一丁丌世专上丙丙; //Field offset: 0x18
		internal float 丑一七丕且与七且丂; //Field offset: 0x1C
		internal 万七丝丝丏东丁丒上 七丒不世万三与丙丌; //Field offset: 0x20
		internal bool 丆丕下不丂且丒丐不; //Field offset: 0x40

		internal int 丁丟且三丄不丆世万
		{
			internal get { } //Length: 4
			internal set { } //Length: 11
		}

		internal 世丘下丏丏七世三业(世一世丝三丅丗东丏 上世业且丁丝且丆丘, 万七丝丝丏东丁丒上 丄丆一丗且丕丟丟下) { }

		internal int 丂丝东世上丙七丈七() { }

		internal void 且专万专丌上丑丈业(万七丝丝丏东丁丒上 丄丆一丗且丕丟丟下) { }

		internal void 丛东丈一丘与丅丞丛(int 丞丟丙丅下万丒丙七) { }

	}

	[CompilerGenerated]
	private sealed class 丘丏丁万与丆丆丘丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public 三东不丁丟丛专一丝 currentWeapon; //Field offset: 0x28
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
		public 丘丏丁万与丆丆丘丕(int <>1__state) { }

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
	private sealed class 丙丈一丒世丐丝丄东 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙丈一丒世丐丝丄东(int <>1__state) { }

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

	public enum 丙不丄丗丐丗东与三 : int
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
	private sealed class 丙专下丅丁七业世一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙专下丅丁七业世一(int <>1__state) { }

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
	private sealed class 业三丐丂且丗下上丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业三丐丂且丗下上丟(int <>1__state) { }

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
	private sealed class 业不丘三上七丕丄下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业不丘三上七丕丄下(int <>1__state) { }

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
	private sealed class 业丏丞东世丕不丗丂 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丏丞东世丕不丗丂(int <>1__state) { }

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
	private sealed class 业丐丄丝与丐丕三上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丐丄丝与丐丕三上(int <>1__state) { }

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
	private sealed class 业且丁丑丒丐丅上丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业且丁丑丒丐丅上丟(int <>1__state) { }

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
	private sealed class 业丙专丈一不丟丗与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丙专丈一不丟丗与(int <>1__state) { }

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
	private sealed class 业丟丛业丂丏与丘丆 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丟丛业丂丏与丘丆(int <>1__state) { }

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
	private sealed class 丛丅丕丄丁丌上丙世 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛丅丕丄丁丌上丙世(int <>1__state) { }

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
	private sealed class 丛丆一丁东丑丈七丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛丆一丁东丑丈七丑(int <>1__state) { }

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

	public sealed class 丛丆丙丞丌丑丙丈丞 : MulticastDelegate
	{

		public 丛丆丙丞丌丑丙丈丞(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 丛且东万丝丑世东一
	{
		public bool active; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18
		public Color xrayColor; //Field offset: 0x20

		public 丛且东万丝丑世东一() { }

		internal void 丄丘丛且丒下丅丕丘(Material m) { }

		internal void 丅三上丙丕且丑丆丑(Material m) { }

		internal void 丏丕丘丝丛丙丌丄三(Material m) { }

		internal void 丒丏世上与七丏不下(Material m) { }

		internal void 丗丌一一三丂万丄丗(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 丛丘世丙丝与下丟万
	{
		public Texture damageTexture; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 丛丘世丙丝与下丟万() { }

		internal void 下丈丌万七丐与上丕(Material m) { }

		internal void 丒丄丁丂一丐三下丟(Material m) { }

		internal void 丒丌丗世丆三丅丑丁(Material m) { }

		internal void 丛丟上丟业下丗丌丂(Material m) { }

		internal void 丝上丗万一三丆丘丒(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 丛丞丟丂丌业丂丛丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛丞丟丂丌业丂丛丟(int <>1__state) { }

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
	private sealed class 东三三丈一丝丌丝丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 东三三丈一丝丌丝丌(int <>1__state) { }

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
	private sealed class 东不丈丛业丞不丟万 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string gliderName; //Field offset: 0x28
		public string <>3__gliderName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<丙丛七丙丛丒且丁且> <request>5__2; //Field offset: 0x40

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
		public 东不丈丛业丞不丟万(int <>1__state) { }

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
	private sealed class 东丏丌与丝丗丑丛丐 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 东丏丌与丝丗丑丛丐(int <>1__state) { }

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
	private sealed class 丝丅东丁丕丁与丌业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝丅东丁丕丁与丌业(int <>1__state) { }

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
	private sealed class 丝丕丗不且丘丟丘丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝丕丗不且丘丟丘丏(int <>1__state) { }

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
	private sealed class 丞丌且世业下不万丕 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞丌且世业下不万丕(int <>1__state) { }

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

	public enum 丞丑且丞丝丘专上丞 : int
	{
		None = 0,
		DefaultType = 1,
		AltType = 2,
	}

	[CompilerGenerated]
	private sealed class 丞丘丏丅丞世上丂丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞丘丏丅丞世上丂丗(int <>1__state) { }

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
	private sealed class 丞丝丙丁丝丌丟丐丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞丝丙丁丝丌丟丐丗(int <>1__state) { }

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
	private sealed class 丟丌不七丈丂上不丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟丌不七丈丂上不丄(int <>1__state) { }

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

	private const float 丐丏专万丝丕丄丌丏; //Field offset: 0x0
	private const float 三丘丙丄业东与丒丅; //Field offset: 0x0
	private const float 三丝丑世丂丅丘下丞; //Field offset: 0x0
	private const float 丁丒丑丏丐丁丏七不; //Field offset: 0x0
	internal const int 不丂丌业丙且丂丕业; //Field offset: 0x0
	private const string 丝下七七且丂丛丂且; //Field offset: 0x0
	private static int 丅下七丟丆丛与丐丈; //Field offset: 0x0
	private const string 三丁丟世丏专下丁丟; //Field offset: 0x0
	private const string 不丟丏上丁一丏丞丒; //Field offset: 0x0
	private const string 丄七丂丈丐丑丟丝万; //Field offset: 0x0
	private const float 丘丒丐丄丕丄丒三丞; //Field offset: 0x0
	private const float 丕丞丄万丛丙丞丂下; //Field offset: 0x0
	internal const int 丆专专一东不丏丙丐; //Field offset: 0x0
	private const float 上丒丗丁丒万业且丆; //Field offset: 0x0
	private const string 业丁丘丗丐业万丆丈; //Field offset: 0x0
	private const float 丙丄丏万丅丞丕丄丄; //Field offset: 0x0
	private const string 丌上上东丄丒丄丅东; //Field offset: 0x0
	private const float 三丒上与三且七三上; //Field offset: 0x0
	internal const int 丏丅丁业丅业丝丑且; //Field offset: 0x0
	private const byte 三七一丈丙且丕不丌; //Field offset: 0x0
	private static int 不三丂丝丁世且丟丞; //Field offset: 0x4
	[CompilerGenerated]
	private static Action<PetInfo> 一三丐七下丛丑业上; //Field offset: 0x8
	internal static float 一世丆一且丑丄业丅; //Field offset: 0x10
	private static readonly string 上丞不丝且不丝丝丐; //Field offset: 0x18
	private static readonly string 与业且世上与万丑丌; //Field offset: 0x20
	private static readonly string 丛不丒且下业与丌业; //Field offset: 0x28
	private static readonly string 丑一丕丝丙世业丏三; //Field offset: 0x30
	private static readonly string 专丅丅且丈三丁下丛; //Field offset: 0x38
	private static readonly string 丂丁不丑丕丛丆丂东; //Field offset: 0x40
	private static readonly string 七下下丟丘丁丘上七; //Field offset: 0x48
	private static readonly string 丒丝丟丝丅丅丞丒万; //Field offset: 0x50
	private static readonly string 丁丞丅与且一东丝专; //Field offset: 0x58
	private static readonly string 丗丏丐下丄丅三丙丈; //Field offset: 0x60
	private static readonly string 万丈丝上丛丟丛丈丁; //Field offset: 0x68
	private static readonly string 三丘丕上丌丏丑与业; //Field offset: 0x70
	private static readonly string 丐丏万三万七万万专; //Field offset: 0x78
	private static readonly string 且丅世丂丕丅丑专一; //Field offset: 0x80
	private static readonly string 且丁丕且丞丈丙丆丅; //Field offset: 0x88
	private static readonly string 丙东丘丒丆且东业丘; //Field offset: 0x90
	private static readonly string 丅丅上丙且丘不七丅; //Field offset: 0x98
	private static readonly string 一丅丕丑丗与七三丐; //Field offset: 0xA0
	private static readonly string 丂丂丅丕丌且业丟丗; //Field offset: 0xA8
	private static readonly string 不丂上与丘与专且丄; //Field offset: 0xB0
	private static readonly string 丐丛丐七三丐世丟丁; //Field offset: 0xB8
	private static readonly string 三丞丄丁丈丞一丏业; //Field offset: 0xC0
	private static readonly string 丒丕丈一丛世且丘且; //Field offset: 0xC8
	private static readonly string 丑丑丑丕丏专东且不; //Field offset: 0xD0
	private static readonly string 丗七丒且三丑与业丅; //Field offset: 0xD8
	private static readonly string 丆丑丕业丂丛不丝丅; //Field offset: 0xE0
	private static readonly string 丞丝丆与七丘丈丝丑; //Field offset: 0xE8
	private static readonly string 上世丗丅一上丐丝丅; //Field offset: 0xF0
	private static readonly string 丟丑丛下东三丗丟丆; //Field offset: 0xF8
	private static readonly string 丐丆万业世下丁丈上; //Field offset: 0x100
	private static readonly string 与丛丑丒丐业丟丈丕; //Field offset: 0x108
	private static KeyValuePair<Int32, String> 丘丘与七丒且丛丂与; //Field offset: 0x110
	private static readonly StringBuilder 七世丄七丄业丞丟丘; //Field offset: 0x120
	private static bool 丁丑专与上且一专三; //Field offset: 0x128
	private static string 丘东且丛且丏万上丐; //Field offset: 0x130
	private static string 专丐专丟丈七丅丕丛; //Field offset: 0x138
	private static string 丑上丌丈丑与丛丆丘; //Field offset: 0x140
	private static Shader 且丌且且丌世丏东丏; //Field offset: 0x148
	internal static readonly Vector3 下丂丌世丒万丁丘丌; //Field offset: 0x150
	internal static readonly Vector3 业丑下丕丄丄业丆世; //Field offset: 0x15C
	[CompilerGenerated]
	private static bool <东下下万丟丘丅丌丌>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private static bool <丞丘丄丈丂丂一丂丅>k__BackingField; //Field offset: 0x169
	[CompilerGenerated]
	private static Action 专下丗丑丟丂不不丒; //Field offset: 0x170
	[CompilerGenerated]
	private static Action<Single> 专东万下上东三业七; //Field offset: 0x178
	[CompilerGenerated]
	private static Action<Player_move_c> 一丁丙丘丝一三一东; //Field offset: 0x180
	[CompilerGenerated]
	private static Action 业丘丐三丅业丂不丝; //Field offset: 0x188
	internal static string 丌丛下业三丟丗丌三; //Field offset: 0x190
	private static readonly int 上一丙丗丝丛业一丂; //Field offset: 0x198
	[CompilerGenerated]
	private static Action<Player_move_c> 丆丄丄丘丁丗七丁丞; //Field offset: 0x1A0
	private static readonly Predicate<业与七丁丙丄丁丒丌> 丟上与一七丌丄丆丆; //Field offset: 0x1A8
	private static readonly ProfilerMarker 丙丆专世一上丑三一; //Field offset: 0x1B0
	private static bool 丗丅业丂丞丒专三且; //Field offset: 0x1B8
	[CompilerGenerated]
	private static Action<丐丘一丝丄东丅丛万> 丅丗下业丂丗丑丈丕; //Field offset: 0x1C0
	internal static float 丟且丐且与丑丅一东; //Field offset: 0x1C8
	internal static float 不丂与丒与东丟万丅; //Field offset: 0x1CC
	[CompilerGenerated]
	private static Action 丈丙丛丏丗且丙丕七; //Field offset: 0x1D0
	internal static 丑丑丗丂丝丗丕三专 三七与丌丗且丝丑与; //Field offset: 0x1D8
	internal static 丑丑丗丂丝丗丕三专 丌丝上丗三丞且丌丟; //Field offset: 0x1E0
	internal static 丑丑丗丂丝丗丕三专 上丆东丐万丅丄上丙; //Field offset: 0x1E8
	[CompilerGenerated]
	private static Action 丒七丂不不丒上万东; //Field offset: 0x1F0
	[CompilerGenerated]
	private static Action<Int32> 一业丅丟丙三不丄七; //Field offset: 0x1F8
	internal static Dictionary<String, Single> 丏东丌丄丛丏丟专丆; //Field offset: 0x200
	internal static Dictionary<String, Single> 丞丒丐上一丑万与丞; //Field offset: 0x208
	[CompilerGenerated]
	private static Action<Boolean> 丛一丘丌不丐丆上丗; //Field offset: 0x210
	private static float 丑与丞丒丌且丟丐丆; //Field offset: 0x218
	private static float 七丈丘三下且丘不丑; //Field offset: 0x21C
	private static float 且丌七丄丁与丛东丙; //Field offset: 0x220
	private static float 丕丟丆丗丆万丆丁丐; //Field offset: 0x224
	public static float detectAimRayLength; //Field offset: 0x228
	private static List<世一世丝三丅丗东丏> 专丗不丆丏丆上丐专; //Field offset: 0x230
	private static string 专丂丄三丐专不丈丈; //Field offset: 0x238
	private static string 丅上世丄丌业不丙业; //Field offset: 0x240
	internal static string 丐一丁丛丗上万不一; //Field offset: 0x248
	internal static string 丙专丘丕专专丈丟与; //Field offset: 0x250
	internal static string 丄丘且丕一丗且丏丐; //Field offset: 0x258
	private static string 丐丟丁丂丆东丗不丅; //Field offset: 0x260
	private static string 丑丙下不不七丐丐三; //Field offset: 0x268
	private 丁丄丐丑上上丙七丙 丘丁丆丗丏丏丟丑丝; //Field offset: 0x30
	[SerializeField]
	internal bool useNewWeaponSystem; //Field offset: 0x38
	private 丆丘下丑丌世丏丐上 下七丒不与丌丕业丕; //Field offset: 0x40
	private 丅丁丙世丟与丟东东 丝丏业下丁与不丈丈; //Field offset: 0x48
	internal GameObject 下丂不不三丞且丈不; //Field offset: 0x50
	internal float 不不丞丝丒丈七丈上; //Field offset: 0x58
	internal string 丘丑七丝三东与丄且; //Field offset: 0x60
	[CompilerGenerated]
	private GliderSettings <丂丛专丙丌丘不七不>k__BackingField; //Field offset: 0x68
	internal string 丒上丅丄业丟丞东与; //Field offset: 0x70
	private string 丕丆世三丘丒丕七丅; //Field offset: 0x78
	private RoyaleAvatar 万丅丝丐东万丒丙丈; //Field offset: 0x80
	public List<GameObject> currentRoyaleAvatarBackElements; //Field offset: 0x88
	private bool 丛东世专七丙丐丅一; //Field offset: 0x90
	internal GameObject 东丛下上与上丑丅与; //Field offset: 0x98
	internal bool 丞世不七丛且专一与; //Field offset: 0xA0
	internal GameObject 丙丘专丗丗丁三七丟; //Field offset: 0xA8
	private float 丅万丗丈丑七丈且一; //Field offset: 0xB0
	private float 七一三丗丝三丁不万; //Field offset: 0xB4
	private Mesh 丕丐丙丂丟丘世丅丐; //Field offset: 0xB8
	private Mesh 丞丆丌丑丅丐丑丞丆; //Field offset: 0xC0
	private Mesh 下三丏三丑不丏上丕; //Field offset: 0xC8
	private Transform[] 丄丅专丙东丐丁丏丗; //Field offset: 0xD0
	private Transform[] 丛丏丛一丙一丏丕丏; //Field offset: 0xD8
	private Transform[] 丗丝丝丞丟丗业丆一; //Field offset: 0xE0
	[SerializeField]
	private SkinnedMeshRenderer defaultArmsMeshRenderer; //Field offset: 0xE8
	private Coroutine 东丘上丟丄丒丆丒丅; //Field offset: 0xF0
	private Coroutine 世丌丛丁一三丙万专; //Field offset: 0xF8
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x100
	private bool 且万不三万丈丈丘丒; //Field offset: 0x108
	private Coroutine 丁业七七专丕且丁专; //Field offset: 0x110
	private bool 且丆专丒世丌丐丈不; //Field offset: 0x118
	private Transform 一东丙下三丒丙丑世; //Field offset: 0x120
	private Coroutine 七丙专丑丞丆丐专丕; //Field offset: 0x128
	private KeyValuePair<Int32, String> 三丁下丁丛丛丝丟丟; //Field offset: 0x130
	private int 丅下一丘丕丐万丏丘; //Field offset: 0x140
	private readonly Dictionary<String, Int32> 丈丒丗丈丗与丛丝丛; //Field offset: 0x148
	private readonly Dictionary<String, Int32> 丒丗业七上丘且丌专; //Field offset: 0x150
	[CompilerGenerated]
	private int <东丁专丛丟丐丁不专>k__BackingField; //Field offset: 0x158
	private Dictionary<String, PlayerMechBody> 丅万丗丑丐丝丙丆丒; //Field offset: 0x160
	public EmojiChat battleEmojiHolder; //Field offset: 0x168
	private readonly Vector3 丙丄丕丌丄丝三丕丆; //Field offset: 0x170
	private readonly Vector3 且丙七七丘丐与丌丒; //Field offset: 0x17C
	public BoxCollider headCollider; //Field offset: 0x188
	public Transform headColliderPivot; //Field offset: 0x190
	public AudioClip healthUpSounds; //Field offset: 0x198
	public AudioClip ammoUpSound; //Field offset: 0x1A0
	[SerializeField]
	private GameObject[] royalePlayerBodyObjects; //Field offset: 0x1A8
	public Collider _aimCollider; //Field offset: 0x1B0
	public Collider _bodyAimCollider; //Field offset: 0x1B8
	public Collider _headAimCollider; //Field offset: 0x1C0
	internal 七业丅业丅丞丘丂丈 丙丘丝丙丟丒丛与且; //Field offset: 0x1C8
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
	private readonly List<Renderer> 与丁丑丅不丙专上丘; //Field offset: 0x218
	private readonly HashSet<Renderer> 且丟丙丐与下丘丘上; //Field offset: 0x220
	private float 下丐一世丌下一下业; //Field offset: 0x228
	private float 与丈丕丒丈丐丆丟丘; //Field offset: 0x22C
	private bool 丕丌万且且上不丑与; //Field offset: 0x230
	private bool 丒丑与世不丅下丘且; //Field offset: 0x231
	private bool 万且东丙丝丒丏丘丄; //Field offset: 0x232
	private bool 丆专丑七下丘不丛万; //Field offset: 0x233
	private Color 丗丏丒且且丏丛丈丑; //Field offset: 0x234
	private Color 专丟丌丗丛丒丞且且; //Field offset: 0x244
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
	public 世丄丑丅丆丆丞世三 WeaponShieldEffect; //Field offset: 0x3B8
	public GameObject likePrefab; //Field offset: 0x3C0
	public GameObject teammateDamageBuffParticles; //Field offset: 0x3C8
	private bool 丄一丈丝下丙三一一; //Field offset: 0x3D0
	public PlayerConsumables consumables; //Field offset: 0x3D8
	internal string 丈丂丏丆三丞丌丕世; //Field offset: 0x3E0
	private GameObject 丝与丝丈丘下丆丟一; //Field offset: 0x3E8
	[CompilerGenerated]
	private GameObject <万业丏丘丒丈专不上>k__BackingField; //Field offset: 0x3F0
	private Coroutine 且丝不丞下丌东一丄; //Field offset: 0x3F8
	public bool isHideInHideFromMonster; //Field offset: 0x400
	private TimedVisualEffect 东丕丟丁七丒专丌丏; //Field offset: 0x408
	private ParticleSystem[] 丈不丈上丕丛丄丁专; //Field offset: 0x410
	private List<ParticleSystem[]> 丂世丁上丑不丂丏丞; //Field offset: 0x418
	private Animation 丙万业丗丟丈万丂丈; //Field offset: 0x420
	public Transform wingsPonint; //Field offset: 0x428
	private GameObject 与世与丟业丏与专丒; //Field offset: 0x430
	private List<ParticleSystem> 与世与丘与七丈丕丙; //Field offset: 0x438
	public Transform jetPackPoint; //Field offset: 0x440
	private GameObject 丂丘丘不丐丗丛丘丐; //Field offset: 0x448
	internal Stopwatch 丆丏三七丒丛与丑且; //Field offset: 0x450
	private GameObject 七丂世丞业丆丂七丁; //Field offset: 0x458
	private BearMechBody 丒丗与下丝丐三丁丅; //Field offset: 0x460
	public GameObject mechBearPoint; //Field offset: 0x468
	public AudioSource mechBearExplosionSound; //Field offset: 0x470
	public Transform myCameraContainer; //Field offset: 0x478
	public PlayerSynchStream myPersonNetwork; //Field offset: 0x480
	public Transform myPlayerTransform; //Field offset: 0x488
	public Transform myWeaponTransform; //Field offset: 0x490
	public PlayerScoreController myScoreController; //Field offset: 0x498
	public GameObject nickLabelContainer; //Field offset: 0x4A0
	public TextMesh nickLabel; //Field offset: 0x4A8
	private TextMeshBounds 业下世丌与且且丏与; //Field offset: 0x4B0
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
	internal Material[] 丁丛上丂丛东丐丐丞; //Field offset: 0x588
	internal Material[] 丁三丑丙丟丗丛上世; //Field offset: 0x590
	internal Material[] 丘丈丛丑且不丅丆丒; //Field offset: 0x598
	internal Material[] 丕且丌丗丝丆丗七丘; //Field offset: 0x5A0
	internal Shader[] 丏一东丗丛一丐专世; //Field offset: 0x5A8
	internal Int32[] 丕下专万且世与下上; //Field offset: 0x5B0
	internal Material[] 丌丝丆丆丟一七丌丑; //Field offset: 0x5B8
	internal Shader[] 丆丙三丗丕世七丌丁; //Field offset: 0x5C0
	internal Int32[] 万世世丝世丝与三上; //Field offset: 0x5C8
	internal Material[] 下丟七一丙世三丌丞; //Field offset: 0x5D0
	internal Material[] 丄上一不世三丙专丐; //Field offset: 0x5D8
	internal Material[] 不世万七业丂丟丙丛; //Field offset: 0x5E0
	internal GameObject 丌丌下丟不且万丙下; //Field offset: 0x5E8
	internal float 丂丈丁丈业丞一丛丛; //Field offset: 0x5F0
	internal bool 且丏三丘丂不业丕丅; //Field offset: 0x5F4
	internal bool 丙丒东丈丂不专上丝; //Field offset: 0x5F5
	internal StoreKitEventListener 丝丅三丗丛东与万丌; //Field offset: 0x5F8
	[CompilerGenerated]
	private Action<String> 丛丆丐丘丂丒万丞丟; //Field offset: 0x600
	internal GameObject 丆丁丅丕业丄丝丆丛; //Field offset: 0x608
	internal Texture 三丙三与下丄丐丐下; //Field offset: 0x610
	internal int 丒丘业丈业丌与丄与; //Field offset: 0x618
	internal int 丂上丁业下丒不万丗; //Field offset: 0x61C
	internal int 业与丑万七丝不一万; //Field offset: 0x620
	internal int 与七世丟丑丘下丕丂; //Field offset: 0x624
	internal int 丞世丆一丌且丛世与; //Field offset: 0x628
	internal Vector3 丒丆丘丆丂丞三丛丒; //Field offset: 0x62C
	internal float 丁丆世丂丘不万一东; //Field offset: 0x638
	internal float 且丙下丈丐丏世丈丘; //Field offset: 0x63C
	internal int 丑丙丌三万且世丈丝; //Field offset: 0x640
	internal GameObject 丞丝丘业丛七丏专丟; //Field offset: 0x648
	internal int 丞与丄丆万丅丙丑下; //Field offset: 0x650
	private string 东一世三丆丌丟世与; //Field offset: 0x658
	internal int 万丕且三丑下七丙丌; //Field offset: 0x660
	internal float 丟丆且七世一业万业; //Field offset: 0x664
	internal FlagController 丕丏业丕丐丒丈丗东; //Field offset: 0x668
	internal FlagController 一丒专万丁丛一丐上; //Field offset: 0x670
	internal FlagController 丈三丄丂丟丗且不世; //Field offset: 0x678
	internal List<WeaponBonusItem> 东丁丆一七丒丁专丒; //Field offset: 0x680
	[SerializeField]
	internal List<EffectBones> effectObjects; //Field offset: 0x688
	internal List<Int32> 丟业丘丕世与丂丒且; //Field offset: 0x690
	internal HashSet<PickUpObject> 丕丗上丌丞业丟世丈; //Field offset: 0x698
	internal List<ChestBatleRoyale> 丅丗东丂丁七丛三丕; //Field offset: 0x6A0
	internal Transform 不丆丁专丙丕丈东丅; //Field offset: 0x6A8
	internal InGameGUI 下丛不不丟丌丁丙专; //Field offset: 0x6B0
	public float delayForHideChargeBar; //Field offset: 0x6B8
	internal float 丟三丁世丁世丞丛万; //Field offset: 0x6BC
	internal bool 丂丒丅丌丗丈丗丄且; //Field offset: 0x6C0
	internal bool 丐丆丟丝丟丐七业丐; //Field offset: 0x6C1
	internal bool 三丛丒丑丁且下丘丙; //Field offset: 0x6C2
	private bool 丌下丑丕下丄丆丑丄; //Field offset: 0x6C3
	internal bool 丐丒丌丑丆丑丐专专; //Field offset: 0x6C4
	internal bool 与世丆丟丏丒丑丁不; //Field offset: 0x6C5
	internal bool 不丆丂丝且丆一与丒; //Field offset: 0x6C6
	internal bool 丏上专丏丙丄下三丆; //Field offset: 0x6C7
	internal bool 万丄丁一丝丌丈丞丁; //Field offset: 0x6C8
	[CompilerGenerated]
	private float <丛与七且且下丄丛丄>k__BackingField; //Field offset: 0x6CC
	private bool 丁三丕专业丈专不且; //Field offset: 0x6D0
	internal bool 丒丛丞与丟三丟丗下; //Field offset: 0x6D1
	internal bool 与与丗专丂东丆七丟; //Field offset: 0x6D2
	internal bool 上丗丁与东丌丝丟丄; //Field offset: 0x6D3
	internal bool 丛专丆丏上丒丙丆丌; //Field offset: 0x6D4
	internal bool 与丅丞东下丐业丘丘; //Field offset: 0x6D5
	internal bool 丅丘丅丈世丙世业丌; //Field offset: 0x6D6
	private bool 不丘三丟丏丘丒丏万; //Field offset: 0x6D7
	internal bool 三丄丅丁丗三与三丄; //Field offset: 0x6D8
	private bool 与丟专业丞丑丐三丘; //Field offset: 0x6D9
	private bool 丂不丅丁丄丟一与上; //Field offset: 0x6DA
	internal bool 丑丐东且不丁上丛丛; //Field offset: 0x6DB
	internal bool 丁一丈七丒下丏丁丈; //Field offset: 0x6DC
	internal bool 万东三丆丙业丟七世; //Field offset: 0x6DD
	internal bool 丕专专丟上丕丘丆丈; //Field offset: 0x6DE
	internal bool 丁下丅丅丆东丒丕世; //Field offset: 0x6DF
	internal bool 下业丌丕一丆丙丒丂; //Field offset: 0x6E0
	internal bool 业丘丙丅丅与上丛丂; //Field offset: 0x6E1
	internal bool 丟丐业丌丌业丒东七; //Field offset: 0x6E2
	internal bool 丅下丁三丁丆世东一; //Field offset: 0x6E3
	internal bool 丌丆专业丌丂丝上丆; //Field offset: 0x6E4
	internal bool 丑世丝世丏丟丐一一; //Field offset: 0x6E5
	private bool 丈七丈万丕丘丌专业; //Field offset: 0x6E6
	internal bool 丆上丛七丅东不丝丌; //Field offset: 0x6E7
	internal 专丂丛丈七丆丅三丘[] 东丆丈丘丁七专与东; //Field offset: 0x6E8
	internal float 丏东一丒丒丗东且世; //Field offset: 0x6F0
	[HideInInspector]
	internal Vector3 丟三丛且丐丑三三丟; //Field offset: 0x6F4
	[HideInInspector]
	internal bool 且且丒万丒与丁三丈; //Field offset: 0x700
	[HideInInspector]
	internal Quaternion 丈丈丌丗丝丟一丝丘; //Field offset: 0x704
	internal float 丙丘丒一丈丒世丗丐; //Field offset: 0x714
	internal 丑丑丗丂丝丗丕三专 与丗丏丕东丑七丁且; //Field offset: 0x718
	internal List<丅丙丑丁上丐与丅丗> 专专专丂丗丈一不丏; //Field offset: 0x720
	internal int 丆丐世丑丈丛东丙丞; //Field offset: 0x728
	internal Transform 专丆且丕丗上丟丘丈; //Field offset: 0x730
	internal GameObject 与丑且与丏世丗丈丞; //Field offset: 0x738
	private bool 丐不专世万下世万丘; //Field offset: 0x740
	private WeaponContainer 丄且世丂丟丂丘业不; //Field offset: 0x748
	private WeaponSounds 专丈专丛上丘丙丁丌; //Field offset: 0x750
	internal 七且丈万世专丈丂上 且丟丌丐不专丅丌丏; //Field offset: 0x758
	internal 专丄丏业丏丁丄丙丒 七万世万上丕丙一上; //Field offset: 0x760
	internal 下七丈丑业万一丛丟 三丌丏下丟丐丕丛业; //Field offset: 0x768
	[CompilerGenerated]
	private int <丗丙专丐世丑三丕专>k__BackingField; //Field offset: 0x770
	internal PlayerDamageable 一业东丄丕丑丞丏一; //Field offset: 0x778
	internal FlagController 三三丁丒丟世下东丄; //Field offset: 0x780
	internal string 业东上业一丝丛一丞; //Field offset: 0x788
	internal NetworkStartTable 与丐丅丅丟丕万丆东; //Field offset: 0x790
	internal int 丐万专下丙丁丗一丑; //Field offset: 0x798
	[SerializeField]
	internal SkinName mySkinName; //Field offset: 0x7A0
	internal GameObject 丛丈上丅专世业丂丝; //Field offset: 0x7A8
	internal string 丆丟丌丁丏且上万丅; //Field offset: 0x7B0
	internal NetworkStartTableNGUIController 丆丒丛丛丝不丆丁丈; //Field offset: 0x7B8
	internal string 下丛丂丙专万丄专业; //Field offset: 0x7C0
	internal Player_move_c 与丝丙且不七丒三丛; //Field offset: 0x7C8
	internal Texture 丈下丕丆丘丆上专七; //Field offset: 0x7D0
	internal Player_move_c 丈丐与丈且东丕专且; //Field offset: 0x7D8
	internal GameObject 且与丆丌丈丁丌东丐; //Field offset: 0x7E0
	internal int 丙且丘上东与丈丕不; //Field offset: 0x7E8
	internal int 丄丑业丒丒丈一与下; //Field offset: 0x7EC
	internal int 丏七不丅万东丗丒东; //Field offset: 0x7F0
	internal bool 丁丑七与丙丆丙丆不; //Field offset: 0x7F4
	internal bool 不丌丆丒丁不世丝丛; //Field offset: 0x7F5
	internal bool 丝三丒丙上丌与丈下; //Field offset: 0x7F6
	internal float 丅丝丄七丕丗上不丑; //Field offset: 0x7F8
	internal bool 丞一七东三丘丒三万; //Field offset: 0x7FC
	internal bool 东东丘东丞丏丛丌万; //Field offset: 0x7FD
	internal int 上丗丈丁丁七丁丘丝; //Field offset: 0x800
	internal int 万丈丟且东丙丁丅三; //Field offset: 0x804
	internal PixelView 万与万丐丅一下丌丌; //Field offset: 0x808
	internal float 丞上且丛丄丌丏丆丁; //Field offset: 0x810
	internal float 不丁万且丝丅且业万; //Field offset: 0x814
	internal string 与丙丛丞丙丂丅万丘; //Field offset: 0x818
	internal bool 不丟丛丌丆丑丐丁业; //Field offset: 0x820
	internal Single[] 丛丈丅丝丐世丘丆下; //Field offset: 0x828
	internal float 丕业与丄业且丏丏三; //Field offset: 0x830
	internal float 丂下丈丅丝丝丑且丁; //Field offset: 0x834
	internal float 丁三上丐丈丗丟世与; //Field offset: 0x838
	internal float 丟下七丄世丟丞业与; //Field offset: 0x83C
	internal TrainingController 专丅丑丛下一丘丈专; //Field offset: 0x840
	internal string 三丞一世丂万且东丛; //Field offset: 0x848
	internal int 丌丐丒丑丑不丘丅三; //Field offset: 0x850
	internal visibleObjPhoton 丐且丞丕丅丕七丄一; //Field offset: 0x858
	internal bool 丕丂专丙丈三丅东万; //Field offset: 0x860
	internal ZombiManager 丙丙丗一三丘丐七专; //Field offset: 0x868
	internal GameObject[] 丄丛丒丐万丂丘丐丕; //Field offset: 0x870
	internal List<SetPosInArmor> 丘七不丁丕丐丁丁丒; //Field offset: 0x878
	private WeaponManager 丅三业丁丛下丄世丈; //Field offset: 0x880
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x888
	private bool 七丌丘业丕下下丐丆; //Field offset: 0x890
	private Single[] 与丛丏世丌专丄下一; //Field offset: 0x898
	private float 丘丈丛且不丈不三丁; //Field offset: 0x8A0
	private Single[] 不丈丘东丐丟丛丈丕; //Field offset: 0x8A8
	private Coroutine 丙专不丄专丙专丅不; //Field offset: 0x8B0
	private bool 丒业下丛与下上上世; //Field offset: 0x8B8
	private bool 七丟三与世丏三专东; //Field offset: 0x8B9
	private GameObject 专丄丆丁丛丂与下丈; //Field offset: 0x8C0
	private PortalForPlayerController 丝丈三丂三与丌丌丒; //Field offset: 0x8C8
	private bool 七业下丂且丄丛七与; //Field offset: 0x8D0
	private bool 三世丂丝一上万专专; //Field offset: 0x8D1
	private 丑丑丗丂丝丗丕三专 丁丕丅丈丂且丙业丁; //Field offset: 0x8D4
	private 丑丑丗丂丝丗丕三专 专一上丅丒丗丙丒专; //Field offset: 0x8DC
	private readonly 丄丌丄丁一东丅七东 丁万业丈专丐一丅与; //Field offset: 0x8E8
	private float 丂丘丄万东丈丁丗一; //Field offset: 0x8F0
	private int 丙丌丈丞丈东丛下丆; //Field offset: 0x8F4
	private int 且丘丑丗丘东万丘且; //Field offset: 0x8F8
	private bool 丒丗丝丙东丑上丂不; //Field offset: 0x8FC
	private Pauser 下万丑东丗丘丌丙丒; //Field offset: 0x900
	private List<ParticleSystem[]> 丅丙万世丅丏丒上东; //Field offset: 0x908
	private float 丝丙下丌专丌丁丅丐; //Field offset: 0x910
	private string 丒丞丞丘丕丁丕丞三; //Field offset: 0x918
	private string 世丕业万丘不丘丌丑; //Field offset: 0x920
	private float 且丄丛丞丈丟丟丆丗; //Field offset: 0x928
	private float 丅丄丏丟不一三万丛; //Field offset: 0x92C
	private float 丟丈丟且丟丂世丄丁; //Field offset: 0x930
	private GameObject 丕丄丗丙东专丑世丆; //Field offset: 0x938
	private GameObject 专七业七丄世且丟丟; //Field offset: 0x940
	private GameObject 丝丐丛丝丝丞丈丝丗; //Field offset: 0x948
	private string 东与一丕丟业丄丕丏; //Field offset: 0x950
	private string 上专丆丆丗丗丙且丕; //Field offset: 0x958
	private Vector3 丕丁丟丑丝专三丅世; //Field offset: 0x960
	private Quaternion 丁丆东丈丞丕不丟丞; //Field offset: 0x96C
	private bool 业丏且丘丄丛丛业七; //Field offset: 0x97C
	private string 丒万一世丕丕万业业; //Field offset: 0x980
	private string 丟丆丆丟丏业一丗一; //Field offset: 0x988
	private int 丈且东丏丌丛丄三东; //Field offset: 0x990
	private Int32[] 与丂丐丞丁丆专且东; //Field offset: 0x998
	public Dictionary<String, Int32> counterSerialsWeapons; //Field offset: 0x9A0
	public Dictionary<String, Int32> counterHeadshotsSerialsWeapons; //Field offset: 0x9A8
	private int 丟丅丁且丟丌丛丐丞; //Field offset: 0x9B0
	private int 丑一丄丌与丘万丘一; //Field offset: 0x9B4
	private 丒下世世丆丑丑丗丟 万业丐丄丅丈且专丙; //Field offset: 0x9B8
	private string 丑丞丁万丝一丆三万; //Field offset: 0x9C0
	private int 丟丑丕丈丕丁东且且; //Field offset: 0x9C8
	private 三东不丁丟丛专一丝 丄丁三丆丞丘世下丗; //Field offset: 0x9D0
	private GameObject 丌丐丞丐丘丏世专丗; //Field offset: 0x9D8
	private ExperienceController 专业丛丂丆且三业与; //Field offset: 0x9E0
	internal int 世上万丗丐丗丟专丞; //Field offset: 0x9E8
	private int 丏专上丗丛丛丌丁七; //Field offset: 0x9EC
	private readonly String[] 且东丏三且专丞一丈; //Field offset: 0x9F0
	private bool 丟丅一丄丌与专丟东; //Field offset: 0x9F8
	private 丑丑丗丂丝丗丕三专 丝丁丁丗丒一丟丐丄; //Field offset: 0x9FC
	[SerializeField]
	private ImpactReceiver _impactReceiver; //Field offset: 0xA08
	private float 丑世丈专上丐专丈世; //Field offset: 0xA10
	private string 丐丞丁七丂不丌丘三; //Field offset: 0xA18
	private string 丟丏与丂丅一丙且丂; //Field offset: 0xA20
	private string 丞丏丛与丄丞丗专一; //Field offset: 0xA28
	private string 丆丂丒丏丁丙丞丞丄; //Field offset: 0xA30
	private string 万七丆与丕丘丈与与; //Field offset: 0xA38
	private string 丄丈下丑丛丌不丟三; //Field offset: 0xA40
	private bool 丒丌丞丆丄丈万丄上; //Field offset: 0xA48
	private bool 上丕丌下丙上七世丈; //Field offset: 0xA49
	private bool 与下下丏业丐不丆丈; //Field offset: 0xA4A
	private bool 丙东下不与业一世丞; //Field offset: 0xA4B
	private bool 东且三丝世丟丒丛丈; //Field offset: 0xA4C
	private bool 不丗丂丏业丙世丆丁; //Field offset: 0xA4D
	private bool 上丌丒一业七丁丞丟; //Field offset: 0xA4E
	private bool 丙丟丟丁丌丄丏丑丘; //Field offset: 0xA4F
	private bool 不丌丏一与丒丝丟丁; //Field offset: 0xA50
	private bool 丌丝丐一丌与丑丁丁; //Field offset: 0xA51
	private bool 三三丕丈专丝丌丛世; //Field offset: 0xA52
	private bool 丈丅不业世丁丛丅丐; //Field offset: 0xA53
	private Vector3 世丗丟不万世上丅丏; //Field offset: 0xA54
	private float 丕丆世丂丒丗丛万丟; //Field offset: 0xA60
	private NJGMapItem 丆七丒丗丝丑丈丒丞; //Field offset: 0xA68
	private bool 丁丘丝丙不丒丑万丞; //Field offset: 0xA70
	private GameObject 专专业上丄丈丁丙不; //Field offset: 0xA78
	private float 丂丙丈且丟丁世丝丙; //Field offset: 0xA80
	private 丑丑丗丂丝丗丕三专 世丏上东专丏丐丈专; //Field offset: 0xA84
	private 丑丑丗丂丝丗丕三专 业丂丛丄一丁丅与三; //Field offset: 0xA8C
	private int 东丏丌丁下丕七万丝; //Field offset: 0xA94
	private float 不七丟一与东上丝丗; //Field offset: 0xA98
	private float 世丞业丞丒丆七且一; //Field offset: 0xA9C
	private Color[] 丁丆且不不且丌下丕; //Field offset: 0xAA0
	private int 丈丌丒丅丟丙东丆三; //Field offset: 0xAA8
	private Shader[] 丙丗丛丅丏东东丆丞; //Field offset: 0xAB0
	private Material 七丞下丒丙丂东下丂; //Field offset: 0xAB8
	private Material[][] 丏专专丁丙不业丞丁; //Field offset: 0xAC0
	private MinMaxGradient[] 丆丆与丛业丒丗丘不; //Field offset: 0xAC8
	private List<MinMaxGradient[]> 业丝东不不丞三丒丛; //Field offset: 0xAD0
	private int 三丘丝上丘丞丅丙万; //Field offset: 0xAD8
	private List<丐东下万世丏上且丞> 丄丈丏丕丞业丄万丛; //Field offset: 0xAE0
	internal List<GameObject> 丙一丈下业丝三三且; //Field offset: 0xAE8
	internal string 丁业专且丕丕丅世丏; //Field offset: 0xAF0
	private Coroutine 丐一下不且万丛丈丛; //Field offset: 0xAF8
	private Coroutine 万丗丅万丄丌丆丘下; //Field offset: 0xB00
	private int 丈丄丏丄丕丟丐丒丛; //Field offset: 0xB08
	private List<Rocket> 丞世丒丆上与东丘丞; //Field offset: 0xB10
	private int 丝丛与世丑丆丙丁上; //Field offset: 0xB18
	private bool 万丐丘丁业且丟丞丁; //Field offset: 0xB1C
	private int 与丟丒不三丙丄丂上; //Field offset: 0xB20
	private Coroutine 丝且东万一丈东丝丌; //Field offset: 0xB28
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0xB30
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0xB34
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0xB38
	private bool 业丂业丁东丈万丘与; //Field offset: 0xB3C
	private bool 下丙七丏且丂三丄丈; //Field offset: 0xB3D
	private bool 丑丅万丘丄丟七丗丏; //Field offset: 0xB3E
	private bool 丟丗丂丂东专丙丕丆; //Field offset: 0xB3F
	private bool 丘下丁丗与与业丛且; //Field offset: 0xB40
	private Shader 丞丝丐丛丏上下丅上; //Field offset: 0xB48
	private Vector3 丗万丕丕七专下万专; //Field offset: 0xB50
	internal float 丌丁一专下丑丅丟上; //Field offset: 0xB5C
	private float 丘一三不丗丝丂丈丅; //Field offset: 0xB60
	private float 专丒丞一丕丏丗三丐; //Field offset: 0xB64
	private float 丑下丒不丘丗丈一丐; //Field offset: 0xB68
	private float 丛丏丞七一丏丘七丟; //Field offset: 0xB6C
	private float 上下世七丝与东丛三; //Field offset: 0xB70
	private float 东丈丁丞丛丟丆下丑; //Field offset: 0xB74
	private Dictionary<String, Int32> 三丅丌丟丂丂丑世世; //Field offset: 0xB78
	private Color 丟专丛丁上丕丈上下; //Field offset: 0xB80
	private Color 与三丏丅丟一万业丂; //Field offset: 0xB90
	[SerializeField]
	private Vector3 sniperZoomWeaponPositionFPS; //Field offset: 0xBA0
	[CompilerGenerated]
	private bool <东丛丕上不丐丐业一>k__BackingField; //Field offset: 0xBAC
	[CompilerGenerated]
	private float <丏三且下丞丘下下万>k__BackingField; //Field offset: 0xBB0
	[CompilerGenerated]
	private int <业世与专专丐丒且七>k__BackingField; //Field offset: 0xBB4
	internal Dictionary<Int32, Single> 丛不丞万东丝丂丌世; //Field offset: 0xBB8
	internal int 不丑业丙业专丘一丅; //Field offset: 0xBC0
	private bool 丌丅上丟丐丘丛丐丆; //Field offset: 0xBC4
	private bool 丛万三丁三上丁丙且; //Field offset: 0xBC5
	internal PlayerBotController 专丈丆世丒丏丑丆三; //Field offset: 0xBC8
	private AudioSource 丝丛丕丘丆丈丅丕万; //Field offset: 0xBD0
	private AudioSource 东丈丑三不丌东世丂; //Field offset: 0xBD8
	private List<Int32> 丞丒丄丗丂世丌万丗; //Field offset: 0xBE0
	private bool 七上且东丛丛一丐丄; //Field offset: 0xBE8
	private float 业丂下丙丙丗世丗一; //Field offset: 0xBEC
	private bool 丕丗东丟业三上丅世; //Field offset: 0xBF0
	private float 万下丂业丑丒丅丏丘; //Field offset: 0xBF4
	private float 丌丌东丆丄丒丐丌丂; //Field offset: 0xBF8
	private bool 丞七丆丒丁丌不丄丈; //Field offset: 0xBFC
	private Vector3 丄丙丁丝丂丌专丘丝; //Field offset: 0xC00
	private Coroutine 丝且丝专三丘一丝丟; //Field offset: 0xC10
	[CompilerGenerated]
	private bool <丛丆丟丂丟丑丁丑丌>k__BackingField; //Field offset: 0xC18
	private bool 丟业丒丗下且丂丐不; //Field offset: 0xC19
	[CompilerGenerated]
	private bool <业丒不丐一丁丅丝丝>k__BackingField; //Field offset: 0xC1A
	[CompilerGenerated]
	private PetEngine <丁世东丗上一丌与丏>k__BackingField; //Field offset: 0xC20
	[CompilerGenerated]
	private GraffitiManager <世丞丝丁丐丏丐业一>k__BackingField; //Field offset: 0xC28
	internal int 丏丝专丟丑万丅且丕; //Field offset: 0xC30
	internal int 不丗丐且万丙丟业与; //Field offset: 0xC34
	[CompilerGenerated]
	private BattleRoyalZoneChecker <丒丟三专丁专与下与>k__BackingField; //Field offset: 0xC38
	private float 丏丛丌东七丝丑万丙; //Field offset: 0xC40
	public Dictionary<Int32, Int32> weaponsKills; //Field offset: 0xC48
	private Dictionary<String, Int32> 世一丕七丐丛且丁丒; //Field offset: 0xC50
	internal bool 一丕丝丞上丏业不下; //Field offset: 0xC58
	internal 且世丈万业丛业丈且 且丄丕七丟丄东丘万; //Field offset: 0xC60
	public 三东不丁丟丛专一丝[] charWeapon; //Field offset: 0xC68
	public 三东不丁丟丛专一丝 charWeaponCurrent; //Field offset: 0xC70
	public 三东不丁丟丛专一丝[] extractionWeapon; //Field offset: 0xC78
	public 三东不丁丟丛专一丝 extractionWeaponCurrent; //Field offset: 0xC80
	private bool 世三丄丙丒七丌丑且; //Field offset: 0xC88
	private bool 丂丆丒业丙丝且丗丒; //Field offset: 0xC89
	private bool 丐丅世丒丛丌丁与丆; //Field offset: 0xC8A
	private Coroutine 丝丙丞丏且三专与丝; //Field offset: 0xC90
	[CompilerGenerated]
	private 丛丆丙丞丌丑丙丈丞 业丘一丄与丑丄且七; //Field offset: 0xC98
	[CompilerGenerated]
	private Action<Boolean> 丏丁业万业丈七丌丆; //Field offset: 0xCA0
	private bool 丛不丑丝丑丛丙丒与; //Field offset: 0xCA8
	private Coroutine 丗东丁一七丞丝丆东; //Field offset: 0xCB0
	private Coroutine 丗下一且世丞丝一丌; //Field offset: 0xCB8
	[CompilerGenerated]
	private EventHandler<EventArgs> 下丌丏丗东丄三下丘; //Field offset: 0xCC0
	internal 丞丑且丞丝丘专上丞 一三万丟东丂丝丆与; //Field offset: 0xCC8
	private Coroutine 丑丕丅丕丗丕东丞三; //Field offset: 0xCD0
	private Coroutine 丏丙下丐丁一东丅丈; //Field offset: 0xCD8
	private bool 丝与丅丞三一三七丆; //Field offset: 0xCE0
	private bool 丙且丗七专丄丏且与; //Field offset: 0xCE1
	private Coroutine 丑上东不丗丅丁丏丙; //Field offset: 0xCE8
	private AudioSource 三上丑丐丝丝丝丁丘; //Field offset: 0xCF0
	internal bool 丏丁丐丗丝丘专与丕; //Field offset: 0xCF8
	internal float 业丂丟东丙世丛丙丁; //Field offset: 0xCFC
	internal float 丂世上东丛丙丅丞不; //Field offset: 0xD00
	internal float 丗丄丛丛丏丏一丈丆; //Field offset: 0xD04
	private Coroutine 东七丅丕上上丗三一; //Field offset: 0xD08
	private string 业丛一丈丈丅上丗不; //Field offset: 0xD10
	private 下且且丒不且丈丗丐 下丑下丌丝丕丑专丝; //Field offset: 0xD18
	private float 丝丟且七丟丏丁与丗; //Field offset: 0xD20
	private float 业丂丙丗丌世丂世丟; //Field offset: 0xD24
	private float 丙丘丑丙丄一世丁与; //Field offset: 0xD28
	private float 与丈丏东丈丑丗七丒; //Field offset: 0xD2C
	private float 万丁丞丐专丄丗丞万; //Field offset: 0xD30
	private float 丒丕世丌丌万丕丈丛; //Field offset: 0xD34
	[SerializeField]
	private AudioClip[] monsterRoar; //Field offset: 0xD38
	[SerializeField]
	private AudioClip killedByMonster; //Field offset: 0xD40
	[SerializeField]
	private List<上万丟丆丌丆丆丆丝> monsterMutations; //Field offset: 0xD48
	private Vector3 丗专丂丝一东东丅丒; //Field offset: 0xD50
	private Quaternion 丕丘丄且七丛丕丈与; //Field offset: 0xD5C
	[HideInInspector]
	public bool isMoving; //Field offset: 0xD6C
	private bool 丝万东业不且三七丅; //Field offset: 0xD6D
	private bool 一且丂丐丆丈万丈世; //Field offset: 0xD6E
	public float currentDelayTimer; //Field offset: 0xD70
	internal bool 与丙业丒丙丕东丆业; //Field offset: 0xD74
	internal bool 业丘三丘专丌与七万; //Field offset: 0xD75
	private bool 丐丙东丆丆三丑东丛; //Field offset: 0xD76
	public bool IsWeaponDelay; //Field offset: 0xD77
	public float WeaponDelayTimeForFireButton; //Field offset: 0xD78
	internal HashSet<Player_move_c> 丟上丁丟丆丅丅上丗; //Field offset: 0xD80
	internal 世一世丝三丅丗东丏 丝丟丙丁丑下专丆业; //Field offset: 0xD88
	private Coroutine 丑丑专丟丄上丏丅且; //Field offset: 0xD90
	internal bool 与世与丏且上东丂丕; //Field offset: 0xD98
	internal WorldPosIndicationItem 丒丝丅丏丕丌丑东下; //Field offset: 0xDA0
	private Color 丁丝丗一丘下业专丛; //Field offset: 0xDA8
	private Material 不万下丄不丅丛丈丗; //Field offset: 0xDB8
	private Material 丙丑且且丛与与且业; //Field offset: 0xDC0
	private Material 世上世东上丟丒丌不; //Field offset: 0xDC8
	public Material nickLabelDefaultMaterial; //Field offset: 0xDD0
	public Material nickLabelThroughWallMaterial; //Field offset: 0xDD8
	private Renderer 世丛一丐丑丅且丌丏; //Field offset: 0xDE0
	internal bool 万不东不世丈丈丌丁; //Field offset: 0xDE8
	private float 下丑丂丌下丑丞业丟; //Field offset: 0xDEC
	private 丟丗丕上丂丛下丁东 丝七一不三丙世丈丕; //Field offset: 0xDF0
	private Vector3 专丂且丆上三丕丏丅; //Field offset: 0xDF4
	internal float 东丕七丛丈东丛丈丙; //Field offset: 0xE00
	private int 丒丆下一丟丟上丛不; //Field offset: 0xE04
	private int 丝且丅丏万与万业与; //Field offset: 0xE08
	private float 七丂丈丕丏与丐丝丛; //Field offset: 0xE0C
	private readonly Dictionary<丞丄丁丏下丒丕一一, Coroutine> 丁一一丛三东上万丘; //Field offset: 0xE10
	private readonly Dictionary<丞丄丁丏下丒丕一一, PlayerEffectSettings> 丁丅万世不丁东丅丗; //Field offset: 0xE18
	private Coroutine 丏万丂东丈一业下丄; //Field offset: 0xE20
	public float gadgetReflectorCoeff; //Field offset: 0xE28
	private Coroutine 丒丄丐丙丗一世丒丈; //Field offset: 0xE30
	private InvisExcludeConfig 七丅专丐与业丕丆丗; //Field offset: 0xE38
	private List<万世丐丒丝丐丏丅万> 丁下业丄七丟业丟三; //Field offset: 0xE40
	private List<万世丐丒丝丐丏丅万> 万丞丘丏丁一丈与丄; //Field offset: 0xE48
	private Vector3[] 丁丞不丄丙丟丈丁万; //Field offset: 0xE50
	private Quaternion[] 世丄上与丗一丙丝丙; //Field offset: 0xE58
	private Quaternion[] 丑世不与且丙丛不上; //Field offset: 0xE60
	private bool 丈丝丆丕丟丗东不丘; //Field offset: 0xE68
	private int 丁丄万三丕七丌丂丈; //Field offset: 0xE6C
	private float 世丁世专丈丛丅丌丕; //Field offset: 0xE70
	private float 且与丕三三不丟东丒; //Field offset: 0xE74
	private float 业东丅上万与丟丞丂; //Field offset: 0xE78
	private float 丞丝丐专世一不丌丘; //Field offset: 0xE7C
	private int 三不万东丄丏一丁且; //Field offset: 0xE80
	private float 世丒丘专东丂丝丕业; //Field offset: 0xE84
	public AudioClip mushroomActivationSound; //Field offset: 0xE88
	public AudioClip mushroomShotSound; //Field offset: 0xE90
	private float 丆丈世丛专丌丅丕丏; //Field offset: 0xE98
	private bool 与丁一七丄七且东丆; //Field offset: 0xE9C
	private float 一丂东丆丑下丁世业; //Field offset: 0xEA0
	internal string 丏丗丛专上丙万丄三; //Field offset: 0xEA8
	internal string 丐上丑三丘丗丁三丑; //Field offset: 0xEB0
	private RayAndExplosionsStackItem 丞丂丁且丆上丄丄丈; //Field offset: 0xEB8
	private GadgetAudioComponent 下丌世丏七且丈万丙; //Field offset: 0xEC0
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
	private bool 七丏丑丌专丕丐丐不; //Field offset: 0xF20
	private GameObject 丏丒东上不丂丗三丏; //Field offset: 0xF28
	private GameObject 七丏世丙丂丒上丛业; //Field offset: 0xF30
	private GameObject 丅丟丕丘丆与上三东; //Field offset: 0xF38
	private GameObject 三丈丁不丛丁丁上专; //Field offset: 0xF40
	private GameObject 世不丝且且丘上丆下; //Field offset: 0xF48
	private GameObject 丌东丝世丙下丗丏丏; //Field offset: 0xF50
	private GameObject 世丗下七且丞万与丘; //Field offset: 0xF58
	private GameObject 丄丞一专世丈丙丟丙; //Field offset: 0xF60
	private GameObject 不业世丄专丙丙与万; //Field offset: 0xF68
	private GameObject 丟丝上与丞丝丛丛业; //Field offset: 0xF70
	private GameObject 丁下三业世东万下且; //Field offset: 0xF78
	private GameObject 不丛丄丝丘丒不丒丌; //Field offset: 0xF80
	private GameObject 丈丒与丙丆三丆专下; //Field offset: 0xF88
	internal bool 七世丗丒业丅丞丙三; //Field offset: 0xF90
	internal bool 丂丄上下业东丙丅一; //Field offset: 0xF91
	internal Vector3 世万下世丄丌丏万丘; //Field offset: 0xF94
	private PlayerMechBody 上三丁丕丆丗丕丆世; //Field offset: 0xFA0
	private PlayerMechBody 丈下与丂丕业东上三; //Field offset: 0xFA8
	private PlayerMechBody 世不上丙东丝丏丘专; //Field offset: 0xFB0
	private PlayerMechBody 丛丈东丗丑丅丏业丅; //Field offset: 0xFB8
	private PlayerMechBody 万丘丛万丑丅丄丗丌; //Field offset: 0xFC0
	private PlayerMechBody 三丁丕丟丙丁丈丒丝; //Field offset: 0xFC8
	[HideInInspector]
	internal PlayerMechBody 上丕上上丒丒一丅丞; //Field offset: 0xFD0
	private 下七丈丑业万一丛丟 丑丁丐且丂丟东三且; //Field offset: 0xFD8
	[HideInInspector]
	internal 丒下世世丆丑丑丗丟 业丕丄丙丁丅丒业丁; //Field offset: 0xFE0
	[CompilerGenerated]
	private bool <专丄丙丙七丁丐丟不>k__BackingField; //Field offset: 0xFE8
	[CompilerGenerated]
	private bool <丕上丒丏上丅丁与一>k__BackingField; //Field offset: 0xFE9
	internal bool 丌东世与一专丘丝丑; //Field offset: 0xFEA
	internal bool 专丟不东丄丂东丙丞; //Field offset: 0xFEB
	internal bool 丏丕丄世丘专下丙丙; //Field offset: 0xFEC
	[CompilerGenerated]
	private bool <与丛丙不丁专不丙与>k__BackingField; //Field offset: 0xFED
	[CompilerGenerated]
	private float <丁与且丛丅世且一万>k__BackingField; //Field offset: 0xFF0
	internal Action 丂丛丂七与丗丏与专; //Field offset: 0xFF8
	internal Action 且丕丙丗丐丛三且丟; //Field offset: 0x1000
	internal bool 丟且万与丙丞丑丁万; //Field offset: 0x1008
	private Coroutine 丌丕丅丂丐丈丟丂丅; //Field offset: 0x1010
	private bool 丂万丂丑丌三丙七丅; //Field offset: 0x1018
	internal float 下万丑且业丙丟丛丗; //Field offset: 0x101C
	private GameObject 与丞丗丁专丌丑七上; //Field offset: 0x1020
	private bool 三丅丅专丒丟丄丅三; //Field offset: 0x1028
	private long 东东与与丛与与丄丏; //Field offset: 0x1030
	private Coroutine 丈丗三丈丈不丂丟丆; //Field offset: 0x1038
	[CompilerGenerated]
	private Action<丈丞丑丕丄丟专丐丁> 丏丄丝不三三丌丁丐; //Field offset: 0x1040
	[CompilerGenerated]
	private Action<丕丏丞与三丝丟三丙> 丈丗丈丏丕丁丛与东; //Field offset: 0x1048
	[CompilerGenerated]
	private Action<丕三丈丂且丞东丛丏> 世丞丌万丌一丁丈专; //Field offset: 0x1050
	private 不世下丈一丅不丐一 万丘丐专一三丏丈丒; //Field offset: 0x1058
	private 不世下丈一丅不丐一 不丑万丞丆丞丝丆丂; //Field offset: 0x1060
	private 不世下丈一丅不丐一 丈不且东丌万七业丄; //Field offset: 0x1068
	internal bool 一丒丁与丂丌万丂丘; //Field offset: 0x1070
	internal bool 万且世丑且与下世丗; //Field offset: 0x1071
	private bool 七丈丕业丂丙丐下丁; //Field offset: 0x1072
	internal float 丝丟丘丈与一丗丛丗; //Field offset: 0x1074
	internal float 丗丏三三不丒丙丛东; //Field offset: 0x1078
	internal 万世世世丒世世丑丒 丆丛下丈丆丈业一世; //Field offset: 0x1080
	private float 专七一且丑业东丕丗; //Field offset: 0x1088
	private int 丑丏丈丆一丆七丄丑; //Field offset: 0x108C
	private int 下丏三且东一不一丌; //Field offset: 0x1090
	internal bool 丟丁万丌丒与丐东丕; //Field offset: 0x1094
	internal bool 万丕丘丏丛业丂丑丂; //Field offset: 0x1095
	private float 东丘丑丗丆丕丝世上; //Field offset: 0x1098
	private float 丘丌一丆丌丞上上不; //Field offset: 0x109C
	private float 三丈与丕三与万万业; //Field offset: 0x10A0
	private bool 万世万丅上丌专丆丈; //Field offset: 0x10A4
	private float 丘上丌丌东业丗丑丘; //Field offset: 0x10A8
	internal bool 万七丏丐丆丁丕东丈; //Field offset: 0x10AC
	internal bool 丅下丌丝丘且且丐三; //Field offset: 0x10AD
	internal bool 三且丏丏丟七丆三与; //Field offset: 0x10AE
	internal bool 丛业丄丐丕专不丆世; //Field offset: 0x10AF
	private float 丒丁丝七丈世业丗丂; //Field offset: 0x10B0
	private float 丏与且且丄丐丐丒丛; //Field offset: 0x10B4
	internal bool 东专丞丙丐一丐丘丅; //Field offset: 0x10B8
	private float 世一专不丛丈七世丅; //Field offset: 0x10BC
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
	private bool 丏万丙丒丒丞上丕丄; //Field offset: 0x10E8
	private bool 丅且下业丛七丈丗三; //Field offset: 0x10E9
	private bool 丕丏丙丕丙丗一丝丄; //Field offset: 0x10EA
	private bool 丟万丈万下丟七丛丐; //Field offset: 0x10EB
	private bool 丐三与七丕专业三丆; //Field offset: 0x10EC
	private bool 世丂丏一与丙丕丙丁; //Field offset: 0x10ED
	private float 丗与丞丁丁不丙一丟; //Field offset: 0x10F0
	private float 东上丆上丕丆丈业不; //Field offset: 0x10F4
	private float 下丅专万丞丑万丄万; //Field offset: 0x10F8
	internal Player_move_c 丄东一丝丒下丐丝丄; //Field offset: 0x1100
	[SerializeField]
	internal Player_move_c healingByPlayer; //Field offset: 0x1108
	private float 丛三丘丞丁丕丘丅丟; //Field offset: 0x1110
	public float lastDamageTime; //Field offset: 0x1114
	private float 丕丑且丆三三丒与不; //Field offset: 0x1118
	internal bool 丏丂上丆丐丅且专丑; //Field offset: 0x111C
	private bool 丞丑丐专三丕丈业一; //Field offset: 0x111D
	[CompilerGenerated]
	private Action 丐丅三三丑丂丙丟丗; //Field offset: 0x1120
	private float 一丄不丛且丐专丗丈; //Field offset: 0x1128
	private float 业万丗丅东丟且世丘; //Field offset: 0x112C
	private float 丛不丕上下三丙三丘; //Field offset: 0x1130
	private bool 丑丏世一万上丈丒丙; //Field offset: 0x1134
	private 丂丗丆专业丅东且丛 丁万丘丆上丌丕业丑; //Field offset: 0x1138
	internal Action 万丅丒丆丅东丑丟丕; //Field offset: 0x1150
	private CancellationTokenSource 万丒七一丅丕七丏丅; //Field offset: 0x1158
	private Vector3 丅丌丏且丈丆且丛丘; //Field offset: 0x1160
	private Quaternion 丞业一七东丞丆丈万; //Field offset: 0x116C
	private List<与丁东一丛丕不丄丞> 丅丏丒七东世丅丄丆; //Field offset: 0x1180
	internal Vector3 东下丑与下业丌东与; //Field offset: 0x1188
	private float 丞丞丁且与世丈丘丛; //Field offset: 0x1194
	private ProgressBarView 业专丞丗丌丏下丝世; //Field offset: 0x1198
	private bool 丁东一丑世专丏与万; //Field offset: 0x11A0
	[CompilerGenerated]
	private Action 丆丗丘丁丙下东丁下; //Field offset: 0x11A8
	private int 丐与丌上丈丟丕东丐; //Field offset: 0x11B0
	internal Vector3 丙丅与丗业丗丏且丐; //Field offset: 0x11B4
	private float 丂丗一丛丟丟且丑丅; //Field offset: 0x11C0
	internal float 丛丐丈丈丝一丘七丑; //Field offset: 0x11C4
	private Ray 下丁一丒世上丗丂丁; //Field offset: 0x11C8
	public Coroutine SeriesShootCoroutune; //Field offset: 0x11E0
	internal Dictionary<String, Rocket> 丌丛丐丅业一七丄丞; //Field offset: 0x11E8
	private Random 丄且丂不上丁丛丛上; //Field offset: 0x11F0
	[SerializeField]
	private float distanceToChangeRayRayDirection; //Field offset: 0x11F8
	internal Dictionary<String, Int32> 与丐丏三丗且丁丏下; //Field offset: 0x1200
	internal bool 丈一且丆上业不丂丌; //Field offset: 0x1208
	internal List<String> 丗丁丕且丅丗丅丁丑; //Field offset: 0x1210
	private bool 业丝丟东丁三丆丅丏; //Field offset: 0x1218
	private bool 丝且丝与专专丌下上; //Field offset: 0x1219
	private bool 与七丒一丂丞丈丐世; //Field offset: 0x121A
	private int 丐丐丝上丐万丗丗丅; //Field offset: 0x121C
	private float 三丅丗丗丘七丈万丙; //Field offset: 0x1220
	private float 上丝下丂丛丟丈丛专; //Field offset: 0x1224
	private bool 上丗丁丗与丐丛丝丆; //Field offset: 0x1228
	internal readonly string 丗世丆三丐丂丆万业; //Field offset: 0x1230
	internal readonly string 不丈下丙丅上丝七丞; //Field offset: 0x1238
	internal readonly string 丕万丅且丝丕下丂丙; //Field offset: 0x1240
	private GameObject 丈丒且丂东丛丝丏丅; //Field offset: 0x1248
	private GameObject 丑上丑丘世世上丕世; //Field offset: 0x1250
	private GameObject 丗丗丏世与丌专不丕; //Field offset: 0x1258
	internal Dictionary<String, GameObject> 丆丛丞与东丒丁七丟; //Field offset: 0x1260
	private List<世丘下丏丏七世三业> 专一丛丝丛一上丒丅; //Field offset: 0x1268
	private bool 三丌上丞东丄丌专丗; //Field offset: 0x1270
	private float 丐丏丝丙三上丌丘一; //Field offset: 0x1274
	internal bool 丞丂不丛丄丂丟丂丞; //Field offset: 0x1278
	internal float 丟丁丐专上丐七丁丌; //Field offset: 0x127C
	private float 丗丙丘丁丛丙丆上丄; //Field offset: 0x1280
	private float 丙万丙万丁丌丒且丄; //Field offset: 0x1284
	private Coroutine 一世丆上三业丙不万; //Field offset: 0x1288
	private bool 上丏丈与丅丒东丁丝; //Field offset: 0x1290
	private CancellationTokenSource 不下丞丞上七三丅丏; //Field offset: 0x1298
	private bool 三专丒丗东上丌一世; //Field offset: 0x12A0
	private Coroutine 世业上丝丏丄一丌丌; //Field offset: 0x12A8
	public bool isWantedInExtraction; //Field offset: 0x12B0
	private float 丈上丏丞丒丂世世业; //Field offset: 0x12B4
	private int 丙丕与丙业丒丆丏丁; //Field offset: 0x12B8
	private int 与丒三丈丆丂下丄上; //Field offset: 0x12BC
	private 三东不丁丟丛专一丝 丅与丕丑丒丌丕三丘; //Field offset: 0x12C0
	private 三东不丁丟丛专一丝 丟丏丆丅下且丏丙丟; //Field offset: 0x12C8
	private float 上丏业丄上丈丟下丗; //Field offset: 0x12D0
	private bool 丌上丂七丟上丘七丛; //Field offset: 0x12D4
	private bool 专丁世丗下丙丗与丆; //Field offset: 0x12D5
	private float 丏丌丘丟丑不丐与丄; //Field offset: 0x12D8
	private bool 且七一丛丑东丈丁一; //Field offset: 0x12DC
	private double 丂丟丗不丆丘一丘七; //Field offset: 0x12E0
	private 丝丈万业丘丘世世丐 丅丄丙且三丂丒七七; //Field offset: 0x12E8
	private GameObject 专丗丝丒且业且七业; //Field offset: 0x12F0
	private string 丘丝丐丞丆与丛下上; //Field offset: 0x12F8
	private 丗专丙且丁下世且世 丄丁丄丅丒丞世三业; //Field offset: 0x1300
	private Coroutine 业三与丘丅三丝世丈; //Field offset: 0x1308
	private bool 丘业三丈丛丗丑下与; //Field offset: 0x1310
	private float 万上丅上不丘丆丟丅; //Field offset: 0x1314
	private float 丛丟且丆专丌七与不; //Field offset: 0x1318
	private float 丑丐丒上丈丈世专世; //Field offset: 0x131C
	private Coroutine 不丟且世世且丙丕且; //Field offset: 0x1320
	private bool 丑不一丝丂丘丘且丌; //Field offset: 0x1328
	private float 丏万业丑不丘丄丒丗; //Field offset: 0x132C
	private List<业与七丁丙丄丁丒丌> 丘一丄丗一丕丅一丄; //Field offset: 0x1330
	[SerializeField]
	internal Transform cameraRotationBroadcast; //Field offset: 0x1338
	private RaycastHit 丗丝丞丄丒与三七丒; //Field offset: 0x1340
	private bool 下且丐业丛上丐业丂; //Field offset: 0x136C
	private bool 丟丌丑且丙与丈丘下; //Field offset: 0x136D
	private Coroutine 丂丌东丐丁丞不丝丌; //Field offset: 0x1370
	private bool 专丒下业专与丏丄专; //Field offset: 0x1378
	private HashSet<世一世丝三丅丗东丏> 丁世丕七且专丏且丁; //Field offset: 0x1380
	private float 一三东东世一丒丘丞; //Field offset: 0x1388
	internal bool 丏且丌丏丏世丅与专; //Field offset: 0x138C
	internal bool 丕丒与丐与丕与万丗; //Field offset: 0x138D
	private Coroutine 且丌丞万丘万丅丁丕; //Field offset: 0x1390
	private Coroutine 丛七丑丁丅丟一丒业; //Field offset: 0x1398
	private Coroutine 丈丄万三七且东丁下; //Field offset: 0x13A0
	private Coroutine 业丂万万东业东业一; //Field offset: 0x13A8
	internal bool 丆丞一丒丗丅丕丂丘; //Field offset: 0x13B0
	internal bool 三丟与万丒丛丁上丘; //Field offset: 0x13B1
	internal float 世万专丙一一不丈下; //Field offset: 0x13B4
	internal float 丙上七丆七东东三世; //Field offset: 0x13B8
	internal float 丈丈丘丅丄与丟丘丂; //Field offset: 0x13BC
	private Coroutine 丁三一下丘丝丄丏丂; //Field offset: 0x13C0
	private bool 丛且丟丟业七万三丞; //Field offset: 0x13C8
	private bool 丗丛丁三一丞丌丐丒; //Field offset: 0x13C9
	private float 且丗丐丗不专不丆专; //Field offset: 0x13CC
	private List<世一世丝三丅丗东丏> 下丒丝丅丟世丝与丄; //Field offset: 0x13D0
	internal bool 世业丝丐一丄丕专丅; //Field offset: 0x13D8
	private Coroutine 丟丟丈丄一丘丕业与; //Field offset: 0x13E0
	internal float 丈丞与万上三丝丙丏; //Field offset: 0x13E8
	private int 丁丘丆三业与专丞世; //Field offset: 0x13EC
	private int 丗与丕丌业丈丏丄丒; //Field offset: 0x13F0
	private Coroutine 丘三东丄丄丝七丅与; //Field offset: 0x13F8
	private bool 丄丏世丞丌丏丐丈丛; //Field offset: 0x1400
	private string 丛丗丅丂丟且三丈丈; //Field offset: 0x1408
	private Coroutine 不丒万与七丆丝丄丆; //Field offset: 0x1410
	private FreezerRay[] 下丑丛丄与万丞丞丛; //Field offset: 0x1418
	private WeaponSounds 丏世丟丁下不丈丙世; //Field offset: 0x1420
	private float 丝一丝世三丟丛不七; //Field offset: 0x1428
	public SupportAimController aimController; //Field offset: 0x1430
	private float 不业一丆丐一一丄丌; //Field offset: 0x1438
	private float 下丗丁专不丌上丌上; //Field offset: 0x143C
	private float 丂丈丘下且三丌丟万; //Field offset: 0x1440
	private bool 且七丘与世下丈专丗; //Field offset: 0x1444
	private bool 上万丟上丒与一一世; //Field offset: 0x1445
	private 丈业七丌丐丟上丈丐 丏一丌丌丟丟丑丑丐; //Field offset: 0x1448
	private float 丅业万丘丑万专下万; //Field offset: 0x1450
	private bool 丌丙一丟丙丆丁丗丕; //Field offset: 0x1454
	private bool 丌丛丝且丌丗一下丆; //Field offset: 0x1455
	private bool 与与下丘丟丝丁丆丟; //Field offset: 0x1456
	private 上丆三丞七丂丝丄业 丁下万丏万丙一丆且; //Field offset: 0x1458
	private 七业丅业丅丞丘丂丈 丙丑丕丑丈丕与一丁; //Field offset: 0x1460
	private float 丌丏且业上与万丛丂; //Field offset: 0x1468
	private bool 丌丟丌三丗万丗业丘; //Field offset: 0x146C
	public Player_move_c currentTargetMoveC; //Field offset: 0x1470
	[CompilerGenerated]
	private 世一世丝三丅丗东丏 <七丏丞丁丝丐丟东丛>k__BackingField; //Field offset: 0x1478
	private Coroutine 丁丙丗业丈世上丑丑; //Field offset: 0x1480

	internal static event Action<Player_move_c> 一丁丙丘丝一三一东
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<PetInfo> 一三丐七下丛丑业上
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<Int32> 一业丅丟丙三不丄七
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<丐丘一丝丄东丅丛万> 丅丗下业丂丗丑丈丕
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<Player_move_c> 丆丄丄丘丁丗七丁丞
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal event Action 丆丗丘丁丙下东丁下
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	public override event Action<丕丏丞与三丝丟三丙> 丈丗丈丏丕丁丛与东
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action 丈丙丛丏丗且丙丕七
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal event EventHandler<EventArgs> 下丌丏丗东丄三下丘
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event Action<Boolean> 丏丁业万业丈七丌丆
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public override event Action<丈丞丑丕丄丟专丐丁> 丏丄丝不三三丌丁丐
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event Action 丐丅三三丑丂丙丟丗
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal static event Action 丒七丂不不丒上万东
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action 专下丗丑丟丂不不丒
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action<Single> 专东万下上东三业七
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	public override event Action<丕三丈丂且丞东丛丏> 世丞丌万丌一丁丈专
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event 丛丆丙丞丌丑丙丈丞 业丘一丄与丑丄且七
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal static event Action 业丘丐三丅业丂不丝
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action<Boolean> 丛一丘丌不丐丆上丗
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal event Action<String> 丛丆丐丘丂丒万丞丟
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal bool 一丁一七一七丛丙丙
	{
		internal get { } //Length: 113
	}

	internal BattleRoyalZoneChecker 一三丅丙不七丙与下
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal GameObject 一上丁东下丗业丟丟
	{
		internal get { } //Length: 321
	}

	internal WeaponSounds 一丘下丕下丌丘丝丗
	{
		internal get { } //Length: 134
	}

	internal 丁丄丐丑上上丙七丙 丁丄丐丑上上丙七丙
	{
		internal get { } //Length: 106
	}

	internal bool 丁丅世丞丒丅丂丒丙
	{
		internal get { } //Length: 8
	}

	internal static int 丁万丑丕不丄丐上丛
	{
		internal get { } //Length: 522
	}

	public override float 丁三丏丅七三丒世东
	{
		 get { } //Length: 9
	}

	internal bool 丁丌丙三一三丛丛丕
	{
		internal get { } //Length: 8
	}

	internal Transform 丁丑且丞世不丛丟丛
	{
		internal get { } //Length: 8
	}

	public AudioClip 丁丒上丞七丏三下丑
	{
		 get { } //Length: 30
	}

	internal static int 丁丞丈下丂丏一一万
	{
		internal get { } //Length: 186
	}

	public override Transform 丁丟下丕丈丏丑丐世
	{
		 get { } //Length: 8
	}

	internal PlayerMechBody 丂丁专丕上且丁七丆
	{
		internal get { } //Length: 254
	}

	internal float 丂上丞且七且丐世丏
	{
		internal get { } //Length: 9
	}

	internal 三东不丁丟丛专一丝 七丂丘下丒一与丅丐
	{
		internal get { } //Length: 206
	}

	internal int 七丄东业丄丈丅丙丘
	{
		internal get { } //Length: 7
	}

	public Vector3 七丌丘丟丞丛业东丈
	{
		 get { } //Length: 1996
	}

	internal float 七丌丝丂丌下丑丟丂
	{
		internal get { } //Length: 9
	}

	internal GliderSettings 七丏丕丆丙丂一丞丏
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool 七专业丈丗丏丈三丘
	{
		 get { } //Length: 3
	}

	internal Animation 七丛万丂丂丆丘丛上
	{
		internal get { } //Length: 173
	}

	internal PlayerMechBody 七丟万下丞下且且且
	{
		internal get { } //Length: 257
	}

	internal float 丄丂丅丄与丅丒与丐
	{
		internal get { } //Length: 9
	}

	internal bool 丄万丞丞丐丁丗丞丄
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int 丄丈丕丞万三丒专丒
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public override Vector3 丄三丏与与丛丏丁丑
	{
		 get { } //Length: 62
	}

	internal GameObject 丄上世丄上东丟丕上
	{
		internal get { } //Length: 357
	}

	private bool 丄不丘丂专丙丈丝丒
	{
		private get { } //Length: 265
	}

	internal float 丄丞七丑七业丑丙丕
	{
		internal get { } //Length: 174
	}

	internal 丅丁丙世丟与丟东东 丅丁丙世丟与丟东东
	{
		internal get { } //Length: 106
	}

	internal bool 丅丂丕丆世丂丑专丛
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	public override Transform 丅丆丄丗一一丝三业
	{
		 get { } //Length: 8
	}

	public float 丅丏丕丄丞丗丄七丏
	{
		 get { } //Length: 904
	}

	internal bool 丅丏丟丅丆东丂世丕
	{
		internal get { } //Length: 8
	}

	internal float 丅丕一一东丏丑丒世
	{
		internal get { } //Length: 241
	}

	internal Transform 丅世世丐三万世三三
	{
		internal get { } //Length: 8
	}

	internal float 丅丙万三与业且丘不
	{
		internal get { } //Length: 9
		internal set { } //Length: 9
	}

	public Animation 丅业专下丏丝三丅七
	{
		 get { } //Length: 30
	}

	internal BaseCamera 丅丝专且丌七专丁不
	{
		internal get { } //Length: 45
	}

	internal bool 丅丞丐世丌丈三丕丏
	{
		internal get { } //Length: 185
	}

	public override Transform 丆丕丞万丁丗东且丝
	{
		 get { } //Length: 8
	}

	internal 丆丘下丑丌世丏丐上 丆丘下丑丌世丏丐上
	{
		internal get { } //Length: 106
	}

	internal static int 丆丙万东丘与世丘丑
	{
		internal get { } //Length: 102
	}

	public override bool 丆业丁一丌下且丒专
	{
		 get { } //Length: 104
	}

	internal int 万万丘万丟丂七丅业
	{
		internal get { } //Length: 14
		internal set { } //Length: 72
	}

	internal bool 万下丟丝丅业业丏三
	{
		internal get { } //Length: 89
	}

	internal PetEngine 万丌上丁三且一丙东
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 万丌丘上专且专丘丟
	{
		internal get { } //Length: 9
		internal set { } //Length: 184
	}

	internal AudioSource 万不丁世丙丗丂丗丄
	{
		internal get { } //Length: 8
	}

	internal bool 万丗丗丂丘万业丂丗
	{
		internal get { } //Length: 129
	}

	internal bool 万丕东丞三丒丞下丞
	{
		internal get { } //Length: 105
		internal set { } //Length: 124
	}

	public override float 万丞丞丂丝三丂丌丁
	{
		 get { } //Length: 46
	}

	internal bool 丈丁不丅丛丐丙业丏
	{
		internal get { } //Length: 125
		internal set { } //Length: 89
	}

	internal GameObject 丈丂丂丘丑与丕丏丅
	{
		internal get { } //Length: 357
	}

	public override Vector3 丈丄丛丌丁丟丞专与
	{
		 get { } //Length: 62
	}

	internal 丄丌丄丁一东丅七东 丈上丅丘丘丂与丌丐
	{
		internal get { } //Length: 8
	}

	public Transform 丈专丕且丟业丑丐业
	{
		 get { } //Length: 30
	}

	private bool 丈丙丛丝丝不丂丙丕
	{
		private get { } //Length: 891
	}

	internal Transform 丈丟一东丕七一丌丑
	{
		internal get { } //Length: 54
	}

	internal float 三万丈一万丏丅丘丏
	{
		internal get { } //Length: 32
		internal set { } //Length: 33
	}

	private GameObject 三与丏丁且丌丄世丌
	{
		private get { } //Length: 8
		private set { } //Length: 188
	}

	internal WeaponSounds 三且万丈丆一丞丆专
	{
		[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
		internal get { } //Length: 261
		internal set { } //Length: 382
	}

	internal bool 三丟丅不丕丞丛丁丙
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal GameObject 上一丘下三丈丌一三
	{
		internal get { } //Length: 360
	}

	internal string 上丁不上丂万丐不丟
	{
		internal get { } //Length: 8
	}

	internal GameObject 上丐丙丝丐与丝丘且
	{
		internal get { } //Length: 360
	}

	internal int 上且丆万万万不丛丙
	{
		internal get { } //Length: 14
		internal set { } //Length: 15
	}

	internal static float 上丕业东丛丂世丈丐
	{
		internal get { } //Length: 366
	}

	internal bool 上丙丑三一丕丑丒丘
	{
		internal get { } //Length: 568
	}

	public GameObject 下七与丂东万三七丛
	{
		 get { } //Length: 30
	}

	internal bool 下七丏一丌丅三丅丛
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 下丆丒丐万丌丙丁七
	{
		internal get { } //Length: 9
	}

	internal 三东不丁丟丛专一丝 下丈丗丌丑丛丗上丂
	{
		internal get { } //Length: 134
	}

	internal static bool 下三丕七丅丛丅丂丟
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal GameObject 下丐丏丏丑丅一业丂
	{
		internal get { } //Length: 360
	}

	internal 下且且丒不且丈丗丐 下且且丒不且丈丗丐
	{
		internal get { } //Length: 8
	}

	public SkinnedMeshRenderer 丌丌丑且丒下丐丁丂
	{
		 get { } //Length: 30
	}

	internal bool 丌丒万丂与丐丆丙三
	{
		internal get { } //Length: 8
		internal set { } //Length: 780
	}

	public Animation 丌且丁丈一丏万丅丑
	{
		 get { } //Length: 30
	}

	public SynhRotationWithGameObject 丌世万不丘丄与丅丑
	{
		 get { } //Length: 30
	}

	internal PlayerMechBody 丌丞东丄丄万下丐丗
	{
		internal get { } //Length: 257
	}

	internal int 丌丟丞世丌一三东东
	{
		internal get { } //Length: 14
	}

	internal GameObject 不丆丑丞丌丁丄业丒
	{
		internal get { } //Length: 345
	}

	public bool 不万不丌万不丒丘丒
	{
		 get { } //Length: 148
	}

	private GadgetAudioComponent 不不丅丒丂丒丗丕世
	{
		private get { } //Length: 390
	}

	private float 不丕丞不丂世丁东专
	{
		private get { } //Length: 64
	}

	public float 不丙三丞丐七丘下东
	{
		 get { } //Length: 108
	}

	internal PlayerMechBody 与丅丕专丅丒万丂丝
	{
		internal get { } //Length: 329
	}

	internal GameObject 与不丛丂丄且万丛万
	{
		internal get { } //Length: 357
	}

	internal bool 与丒专上一与七丁丕
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal bool 与丛且与丞专丄与丟
	{
		internal get { } //Length: 8
		internal set { } //Length: 217
	}

	internal ImpactReceiver 丏一且丞丛东与业丘
	{
		internal get { } //Length: 194
	}

	public override Vector3 丏丁丝丏丌丁丂丄不
	{
		 get { } //Length: 62
	}

	private bool 丏下丈万丐丛与丒丗
	{
		private get { } //Length: 1061
	}

	internal PortalForPlayerController 丏丌七丘丟丄丏专业
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal GameObject 丏与丒丆业丝与丒一
	{
		internal get { } //Length: 318
	}

	private AudioSource 丏丏丈丈上上丙下东
	{
		private get { } //Length: 305
	}

	internal bool 丏丐且东丟下丕丈丛
	{
		internal get { } //Length: 163
	}

	internal int 丏世七丅丂上丗七丏
	{
		internal get { } //Length: 14
		internal set { } //Length: 72
	}

	internal int 丏丙专与丛丞丘丐丘
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 丏东丞万且丐万下丂
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	internal float 丏丟上不丘丒丐与丂
	{
		internal get { } //Length: 32
		internal set { } //Length: 377
	}

	private GameObject 丏丟丙丛丁且与上上
	{
		private get { } //Length: 122
	}

	internal GraffitiManager 丐丅丘丅七丅丄万丑
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal GameObject 丐丈丈丙丘丒丑不世
	{
		internal get { } //Length: 357
	}

	internal List<ParticleSystem> 丐丏丕下丁专丝丗三
	{
		internal get { } //Length: 160
	}

	internal bool 丐专丑丒下丙上专丛
	{
		internal get { } //Length: 22
	}

	internal int 丐丙上丆丒一丅丟丟
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool 丑丂丏丈下丏丂万七
	{
		private get { } //Length: 150
	}

	internal int 丑上丗丄丂东丈丞专
	{
		internal get { } //Length: 7
		internal set { } //Length: 1697
	}

	internal GameObject 丑丐丆与丐上丙丆丌
	{
		internal get { } //Length: 360
	}

	public private GameObject 丑丒不且丌丅丅丟丝
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 丑专世业七一丆丙丁
	{
		internal get { } //Length: 32
		private set { } //Length: 265
	}

	internal bool 丒上且丄且丂丟一丁
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal static float 丒下丂丏专丑上丑丞
	{
		internal get { } //Length: 366
	}

	internal static float 丒下丏丁三下丌业不
	{
		internal get { } //Length: 388
	}

	public RoyaleAvatar 丒下业三不丈丛丂七
	{
		 get { } //Length: 8
	}

	internal TimedVisualEffect 丒与一丕不与一丄丛
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	public override 三丗丈七专丟七一丁 专丂丛丄丅世丅上业
	{
		 get { } //Length: 25
	}

	private bool 专三丞丛上上世丛上
	{
		private get { } //Length: 221
	}

	private float 专不与三丆专七丗七
	{
		private get { } //Length: 372
	}

	internal bool 专丐丈一丌丑丗万不
	{
		internal get { } //Length: 500
	}

	internal bool 专丒世世丏丟丐丌丗
	{
		internal get { } //Length: 19
	}

	internal PlayerMechBody 专丗丆丛丙东丏丆丐
	{
		internal get { } //Length: 257
	}

	internal 世一世丝三丅丗东丏 专丕丄丒丒丄丟丙七
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丂丗丆专业丅东且丛 专业丄且丆专丁丆丅
	{
		internal get { } //Length: 27
	}

	internal Coroutine 专丛与丅专不丄世丙
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	public override int 丗丅丄东丅与丘丌业
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal static bool 丗下丙丌专七丁丝丌
	{
		internal get { } //Length: 357
	}

	internal bool 丗下丛丏丏七丟东三
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal Animation 丗不丙东丘丙下上万
	{
		internal get { } //Length: 134
	}

	internal int 丗丙丘业丙丁一东丕
	{
		internal get { } //Length: 7
		internal set { } //Length: 184
	}

	internal Single[] 丗东丐丈且万丒丅一
	{
		internal get { } //Length: 8
	}

	internal bool 丗东丑丕且世世一世
	{
		internal get { } //Length: 8
		internal set { } //Length: 178
	}

	internal WeaponManager 丗丟丙东万丗丏不丞
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	private bool 且一丏丌丟丈丅业丂
	{
		private get { } //Length: 241
	}

	public float 且丂丛业且丐丟一丞
	{
		 get { } //Length: 108
	}

	internal bool 且七一丆且一丗万丘
	{
		internal get { } //Length: 8
	}

	internal Single[] 且七丑万丏业丏丝专
	{
		internal get { } //Length: 8
	}

	private bool 且下丙丟业专丐上丏
	{
		private get { } //Length: 395
	}

	internal BearMechBody 且丏丘丕业且丂丙万
	{
		internal get { } //Length: 554
	}

	internal bool 且丗丗丆东上丈一丛
	{
		internal get { } //Length: 253
	}

	private float 且且三丅丝丅丆东七
	{
		private get { } //Length: 84
	}

	public bool 丕万下下一丏丛三丙
	{
		 get { } //Length: 8
		 set { } //Length: 766
	}

	internal bool 丕与丞丆丝且丒丂丗
	{
		internal get { } //Length: 187
	}

	public SkinnedMeshRenderer 丕丏东不万丏丞丌丄
	{
		 get { } //Length: 30
	}

	internal GameObject 丕丙万丑万与东专三
	{
		internal get { } //Length: 321
	}

	public override Collider 丕丛丟丑丞七丙东丟
	{
		 get { } //Length: 8
	}

	internal bool 丕丞专万丏丞七丟丏
	{
		internal get { } //Length: 8
	}

	private bool 世丆业世丘丛不东丟
	{
		private get { } //Length: 558
		private set { } //Length: 7
	}

	internal int 世丛东且世丗下丙且
	{
		internal get { } //Length: 41
	}

	private Material 丘丅世且丆丆丆且丌
	{
		private get { } //Length: 181
	}

	internal GameObject 丘丆万丛与丏丑业丕
	{
		internal get { } //Length: 360
	}

	private bool 丘丈丕下世东丟丄丒
	{
		private get { } //Length: 18
	}

	internal bool 丘丌三丝丆丙一专丈
	{
		internal get { } //Length: 420
	}

	private short 丘丐丆与丂丕业丛不
	{
		private get { } //Length: 6
	}

	internal bool 丘丑丗丈丝下世万三
	{
		internal get { } //Length: 253
	}

	internal static bool 丘丒丙丐丟一丟丙丂
	{
		internal get { } //Length: 82
		internal set { } //Length: 437
	}

	internal int 丘东东与丑丌丞丁三
	{
		internal get { } //Length: 7
		internal set { } //Length: 184
	}

	internal float 丙丏丂且万丑丗东下
	{
		internal get { } //Length: 27
	}

	internal bool 丙丏丒丗丗下丘丁丑
	{
		internal get { } //Length: 102
	}

	private Material 丙专东丟丞万丞丆且
	{
		private get { } //Length: 181
	}

	public override Collider 丙丗丆丐丂专丐丟且
	{
		 get { } //Length: 8
	}

	public Transform 丙业丝业专丂且与一
	{
		 get { } //Length: 8
	}

	public bool 丙丟丄一业与丕专丆
	{
		 get { } //Length: 148
	}

	internal GameObject 丙丟万丂丁万下与丕
	{
		internal get { } //Length: 360
	}

	internal PlayerMechBody 业丂丂丌丅东且丐且
	{
		internal get { } //Length: 254
	}

	internal GameObject 业丂丈丅丁丕丗丈丝
	{
		internal get { } //Length: 342
	}

	internal bool 业丂不丛丈丞丛东三
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal 七业丅业丅丞丘丂丈 业七东丄万丁下世丌
	{
		internal get { } //Length: 8
		private set { } //Length: 156
	}

	public override bool 业丌东丛万丟丛丘丘
	{
		 get { } //Length: 165
	}

	internal bool 业不丝与丞与丟上丗
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	private AudioSource 业专万丛丑万丁丗丂
	{
		private get { } //Length: 191
	}

	private Material 业专东一丞丁丌专丛
	{
		private get { } //Length: 315
		private set { } //Length: 287
	}

	internal bool 业世且专丑丟丅丒丘
	{
		internal get { } //Length: 165
	}

	private int 业丝专万丐丅七三丞
	{
		private get { } //Length: 1094
	}

	internal bool 丛丂丞丏与丁一下下
	{
		internal get { } //Length: 8
	}

	internal float 丛七丒丄万丙下专不
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private GameObject 丛丅丙一丒丟丗丕下
	{
		private get { } //Length: 208
	}

	internal bool 丛丏不三丄专丌不丄
	{
		internal get { } //Length: 8
	}

	private bool 丛丒丗丗丝丒丌上丄
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	internal bool 丛丗不与丆下业与丆
	{
		internal get { } //Length: 8
	}

	internal GameObject 丛丙世丒丈丗丑丆丕
	{
		internal get { } //Length: 537
	}

	internal Coroutine 东丌丌丅万且丗不丌
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal bool 东不丞丈且丈丞丄丘
	{
		internal get { } //Length: 8
		internal set { } //Length: 218
	}

	internal static bool 东与丗丑丘丙丆丈东
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal int 东东专丙丏专业万丆
	{
		internal get { } //Length: 90
	}

	internal GameObject 丝丈不丝一上与丁丑
	{
		internal get { } //Length: 357
	}

	public float 丝不丝专且七三丂丞
	{
		 get { } //Length: 216
	}

	internal bool 丝丑且丁下丌世丕且
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丝丕三丂万丕丕业丌
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	public Transform 丝业丈丒丌丈丙丛丒
	{
		 get { } //Length: 30
	}

	internal bool 丝东万丅丑丟丗一且
	{
		internal get { } //Length: 141
	}

	internal GameObject 丞丆丅丛丁丂下丞与
	{
		internal get { } //Length: 357
	}

	internal float 丞上丁东不不丑业不
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal float 丞与三与专专丟丂丑
	{
		internal get { } //Length: 623
	}

	internal GameObject 丞丒丞丁丞丘丕三东
	{
		internal get { } //Length: 8
	}

	public GameObject 丞丕东七一丞丏丏丁
	{
		 get { } //Length: 30
	}

	internal Pauser 丞世丒丝丞且丑世丕
	{
		internal get { } //Length: 8
	}

	public float 丞丙丈丂丝丝世丙且
	{
		 get { } //Length: 216
	}

	internal GameObject 丟七七万丗丑三专丒
	{
		internal get { } //Length: 360
	}

	public override Vector3 丟丄丈不丘丙丞丏三
	{
		 get { } //Length: 179
	}

	internal WeaponContainer 丟丌丒丘丒丁下下上
	{
		internal get { } //Length: 8
	}

	internal GameObject 丟丏丄专一一丟不丕
	{
		internal get { } //Length: 321
	}

	private bool 丟丑专下丐丄丂丙丅
	{
		private get { } //Length: 492
	}

	public override Collider 丟专专丂三万丛与丏
	{
		 get { } //Length: 8
	}

	public GameObject 丟专世专上丆专丆与
	{
		 get { } //Length: 30
	}

	internal bool 丟丛丘不东七三丙业
	{
		internal get { } //Length: 8
		internal set { } //Length: 13
	}

	private static Player_move_c() { }

	internal Player_move_c() { }

	public void ActivateRedLightExplosion() { }

	public void ActivateWeaponReloadExplosion(string 丞丌丁丄丟丌不丏丝) { }

	[CompilerGenerated]
	public override void add_OnDamagedByMe(Action<丈丞丑丕丄丟专丐丁> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void add_OnHealedByMe(Action<丕三丈丂且丞东丛丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void add_OnHidedFromView(Action<丕丏丞与三丝丟三丙> 丞丟丙丅下万丒丙七) { }

	private void Awake() { }

	public void BoostKiller() { }

	public void CharGiveWeapon(int 三丄丛丛丌丂三丂丏) { }

	public void CheckDamageBoostForHeadshotKillStatic() { }

	public bool CheckPassengerInCar() { }

	public void ExtractionGiveWeapon(int 三丄丛丛丌丂三丂丏) { }

	private void FixedUpdate() { }

	public void GadgetHandsEffectStartFire(float 丘丗丙上且三丒丏丛) { }

	public override Collider get_aimCollider() { }

	public Vector3 get_bazookaPointShoot() { }

	public Transform get_bearHeadColliderPivot() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_BotTargetAimCenter() { }

	public override float get_BotTargetCurrentSpeed() { }

	public override bool get_BotTargetIsDead() { }

	public override 三丗丈七专丟七一丁 get_BotTargetMeaning() { }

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

	[IteratorStateMachine(typeof(丑一三下丟丄丆三一))]
	public IEnumerable GrenadeStartFire(float 丘丗丙上且三丒丏丛) { }

	public void HideScoresAndKillStreak() { }

	public bool IsTargetBehindThickWall(Transform 上世业且丁丝且丆丘, float 且上丏丁丈丕下与万) { }

	public void MakeInvisibleForSeconds(float 丝丟丟下七丟三且丞) { }

	public void MakeInvisibleForSecondsLocal(float 丝丟丟下七丟三且丞) { }

	public void MakeInvisibleForSecondsRPC(float 丝丟丟下七丟三且丞) { }

	public void MaxBackpackAmmo() { }

	internal void OnApplicationPause(bool 丐丂上丁丂万且且不) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	internal void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public override void RegisterTargetForBot() { }

	[CompilerGenerated]
	public override void remove_OnDamagedByMe(Action<丈丞丑丕丄丟专丐丁> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void remove_OnHealedByMe(Action<丕三丈丂且丞东丛丏> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void remove_OnHidedFromView(Action<丕丏丞与三丝丟三丙> 丞丟丙丅下万丒丙七) { }

	public void SendChat(string 丘业丑丕丕丅丙与不, bool 业丑丟丄专世上丆丝, string 与丒丛丝丗世不不万) { }

	public void SendPortalOnline(int 业专丘七丂不丝丅专, Vector3 上丁丄东专丅丂丏下, Quaternion 丆丗世世丟与一丁下, int 丕丒丆丙丕丏丒丕丌, bool 三不万与丁丆丁三丆 = false) { }

	public void SendWantedExtraction(bool 丕东丈东东丂世丝丌, 丐下丏丘三丙上三三 丘一丅丑丏丗丐万丞) { }

	public void SendWantedExtraction(bool 丕东丈东东丂世丝丌, PhotonTargets 丝丟丟下七丟三且丞) { }

	[CompilerGenerated]
	public void set_BotTargetPriority(int 丞丟丙丅下万丒丙七) { }

	public void set_isAimedByPlayer(bool 丞丟丙丅下万丒丙七) { }

	public void SetDefaultAnimatorController() { }

	public void SetPortalRPC(int 世丏丏不一丘万下丛, int 业专丘七丂不丝丅专, Vector3 上丁丄东专丅丂丏下, Quaternion 丆丗世世丟与一丁下) { }

	public void SetPortalRPC(int 世丏丏不一丘万下丛, int 业专丘七丂不丝丅专, Vector3 上丁丄东专丅丂丏下, Quaternion 丆丗世世丟与一丁下, int 丕丒丆丙丕丏丒丕丌, bool 三不万与丁丆丁三丆 = false) { }

	public void SetRoyaleAvatarToPlayerBody() { }

	public void SetThermalVisible(bool 上丈丂丒丒丆丑丝东) { }

	public void ShowChat() { }

	[IteratorStateMachine(typeof(三丈下上且上丕丞丛))]
	private IEnumerator Start() { }

	public void SuperShootEnd() { }

	public void SyncCountKillsOnWeaponRPC() { }

	public void SyncGadgetReflectorCoeff() { }

	public void SyncTeammateRegenByMe(上丗丗丏丌丟丘丝丗 丘不丒丄专丆丟丐万) { }

	public void TrySetLandingTrails() { }

	public void TryThrowCurrentGadget() { }

	public override void UnregisterTargetForBot() { }

	private void Update() { }

	public void UpdateAvatarVisuals() { }

	public void UpdateBackpackAmmo() { }

	public void UpdateRoyaleAvatarBackElementsVision() { }

	internal void 一丁丅专与世丁业丝(GameObject 上世业且丁丝且丆丘, float 万七上丐世丝丙且丒, float 丁丕丛丗万丌丌东丌) { }

	private void 一丂丅与丌且丟东丕() { }

	[CompilerGenerated]
	internal static void 一丂丈七专丌东丘东(bool 丞丟丙丅下万丒丙七) { }

	private void 一丂东上一丁丆丞世() { }

	internal GameObject 一丄丄丞丛丞丅丗丅() { }

	[IteratorStateMachine(typeof(丟丌不七丈丂上不丄))]
	private IEnumerator 一丅三丆丙丒万万丒(float 丘丗丙上且三丒丏丛) { }

	private void 一丅东丂与丗丅专上(int 丈丈丂下丏丈丒下丅) { }

	internal BaseCamera 一万丑丅丑与丄丏东() { }

	internal void 一万丘丙丄丞丕专且() { }

	private bool 一三丒丑丂万不东丅(float 丘丛七丘丗世丝万下, int 下丒专万丌不丅世与, 丙不丄丗丐丗东与三 七不与丅丛丌下东三) { }

	internal Coroutine 一上万丅一专丐不丞() { }

	internal void 一上三丑与一丟丛三(下七丈丑业万一丛丟 丏丙丏七万不丟丙世, bool 丄且丞丒丁世丏丝专) { }

	private void 一上丐丏且且丏三丁(int 丌丐丒丑丑不丘丅三) { }

	internal void 一下专丌东且丒丕三(bool 万一丞一丐丏世下丟 = false) { }

	internal void 一下丞丝东与丝业丆() { }

	private void 一不丆丄丝不且业丆(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 一不丝丙三专丐丂世(下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	private void 一丑丁专丌丛丐世七(string 一丐丅世丑丑丙丞且) { }

	private bool 一丑丘且丟丙丈丄丟() { }

	internal void 一专丆三丒丒丘专与() { }

	private void 一专丟丝上世专业万() { }

	internal void 一丗一丏东七丂万一() { }

	internal void 一且与业丐与丐世丐(PlayerDamageable 丄三丏东丏业下业东, WeaponSounds 丙丗丛丟丁万丕东世, Vector3 专丛丅不丗万丐与丛) { }

	private void 一丕七世丐一丑丑与() { }

	[Conditional("RILISOFT_DEBUG")]
	private void 一丕万丈业三丙专丐(Rocket 七业三丅丕下丛丄万, Vector3 丄七三丘丞下丘丅专, Quaternion 东丑丕三三万丄丅丂, Vector3 业丄三丗下丙不不丛) { }

	private void 一世丂丏与丐业与丗(float 丆下七丒丆丗丏下丙) { }

	private void 一丘下丏上七丝专丂() { }

	private void 一丘丑丟丁丈丄丅丁(bool 万一丞一丐丏世下丟) { }

	internal void 一业七七丅丛与丏丆() { }

	internal void 一丛丈七丐不丗专丁(string 丐上丑三丘丗丁三丑) { }

	private void 一丛上七三专上下世(string 且丙丆东三上丄丆丒) { }

	private void 一东丕一丈下万丆丘(Player_move_c 丂万上丙不丑上专丞, Player_move_c 丐一专丆丄丙且三业) { }

	private void 一东丛丈丅不丂丏丄() { }

	private void 一丟丗丑丛丌上丘业(bool 万世丈丕业丑丄丘与) { }

	internal void 丁一万丑丑丛丅一丁(bool 一丕丝且丌业丕不业, bool 丛丝丄丄丅万一不与 = false, bool 丏丞丟业下丐七丐丒 = false) { }

	internal bool 丁一丐丘丏下丆业丐(丙不丄丗丐丗东与三 七不与丅丛丌下东三, out 丐东下万世丏上且丞 不丏丞万丐丁一丄丆) { }

	internal bool 丁一丐丘丏下丆业丐(丙不丄丗丐丗东与三 七不与丅丛丌下东三, Player_move_c 丑丝东不且丂七且丞) { }

	internal bool 丁一丐丘丏下丆业丐(丙不丄丗丐丗东与三 七不与丅丛丌下东三) { }

	internal 下且且丒不且丈丗丐 丁丆丐丈业丑丙东丘() { }

	private void 丁丆丛上丟丌丕一丛() { }

	internal void 丁万丑丛丕丁且七一(bool 丞丟丙丅下万丒丙七) { }

	private void 丁三世万下丐丆丝丑(string 一丐丅世丑丑丙丞且) { }

	internal GameObject 丁上丂丄东丝与丘丞() { }

	private void 丁上丐丑三丛与东东() { }

	private void 丁上丐丑三丛与东东(丐下丏丘三丙上三三 丄下丆丏一丟不与业) { }

	internal GameObject 丁下丆丁丌丟丟且丒() { }

	internal void 丁下下丗丝丌丅且丌() { }

	internal void 丁丌七万丘丑丞世丕(GameObject 东丑业与丘丅七丒丒, int 东三丑丗丟丟丑丘与, bool 丈三与且丂丅丙丝丏 = true) { }

	internal void 丁丌七万丘丑丞世丕(int 三丞丑丆丗丑世丛丗, bool 丈三与且丂丅丙丝丏 = true) { }

	private void 丁不丝丟丟世一一丏() { }

	internal static void 丁与三丝东丅丁丛丁(WeaponSounds 丙丗丛丟丁万丕东世, int 业丝万东东不丄丏丑, MonoBehaviour 丑丘不上丘不丅下不) { }

	internal void 丁丏丅万上丝丘丆万(丐下丏丘三丙上三三 丁万丏丌东丒丝三且, string 丕万世丒专丄业不丝, int 下丒专万丌不丅世与, int 丐一业丟三丐丐世丞, int 七不与丅丛丌下东三, float 丏一丒上丛丝丏三丌, float 丏丆丟一丅东丕东上) { }

	private void 丁丐丏业丌丈丒万丂(bool 丌丈丕丅业下丛上下 = true) { }

	internal void 丁丑专下不世丟丘上() { }

	private bool 丁丒丙三东丆丑丐丕() { }

	private void 丁专三丙专与下丙丐(丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛, Vector3 三业东丕丙一丛丂丙, bool 丐丙丙丄下万上丟丕, RaycastHit 丗上一丁业丈上丞丛) { }

	[CompilerGenerated]
	internal void 丁且不万不世丙专丙(float 丞丟丙丅下万丒丙七) { }

	private void 丁且世与丌丅下上业() { }

	internal bool 丁丕一万丘丈丁上丑(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal void 丁丕三丝丛专下丛丐(bool 丘丛丁丘丗万丙丛丂, 丆七丂不万万丆与下 不东与七丑万丒丞东 = 0) { }

	private PlayerMechBody 丁丕丏且丗丄丁丕上(GameObject 丒且丅丘丈丝且万丁) { }

	internal void 丁丕丗丙世三与丘丝(bool 世丝不万丙丞万丝丞 = false, 丞丑且丞丝丘专上丞 丐丒丟丐丒丙与世丙 = 1) { }

	private bool 丁丘丐万丒丒丆丅与() { }

	internal void 丁业丗丆与万不不万(bool 不丈世丌丗万丙丝三 = true) { }

	internal void 丁丛与与丁七七且东() { }

	[CompilerGenerated]
	private void 丁东一与不丐丗丈丄() { }

	private void 丁东三上与丂丌上丐() { }

	internal void 丁丝丟丘丘东三丟丌() { }

	internal void 丁丞丄与与下丁且丙(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丘丛七丘丗世丝万下, 丙不丄丗丐丗东与三 丛丞丐不丞丌丅丏万) { }

	private void 丁丞丐丑一三丅下丌(bool 丞丟丙丅下万丒丙七) { }

	internal void 丁丞且丕丆不丛上七() { }

	[CompilerGenerated]
	internal bool 丁丞丝丆丈丝丅丗丘() { }

	internal void 丁丟丈且丒丝下东丑() { }

	[IteratorStateMachine(typeof(专业丕丏丈丒丒上丆))]
	private IEnumerator 丂一下东世丙三丗丘(float 丙世万丟丞丅上与丂) { }

	private void 丂丁与丅业丘丙丏七(string 下丕丆三丅丁丝丄丘) { }

	[CompilerGenerated]
	private void 丂丁专丕业丅丛丗丁(float 丞丟丙丅下万丒丙七) { }

	private void 丂丂世东专不丞丐丄() { }

	internal void 丂七丏万三丘与丑丐(bool 丁丈专丘丆丅丆七不, bool 丙且丐丁一一丄丌丈 = false) { }

	private void 丂丄一专业丛上丂七(string 一丐丅世丑丑丙丞且, float 不不不丁丒丑丁东一, float 丈东专丈且丐丝丅丗) { }

	private void 丂丅三上一三七丝丛(float 丗丑丝丛不丄业丁万) { }

	private void 丂丅上三不丙且丒东(bool 业不一与下不丒丕业) { }

	private void 丂丆丁万丆丑七丏专(bool 丝丙丅丂丕丂丅一丈) { }

	internal void 丂丆不东东丌不丆丛(下七丈丑业万一丛丟 丄丞专且世丞丗丘万) { }

	private void 丂丆丐上七一七下不(bool 丗丌专业丐丐丑丄丑) { }

	internal GameObject 丂丆丛上丘专丁丈丛() { }

	internal float 丂丆丟丈丞专丑丒丘() { }

	internal void 丂万丕世三丟丘下丐(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丘丘丄丄业七丝丘丒, float 丈丞与万上三丝丙丏) { }

	[CompilerGenerated]
	internal void 丂丈上丗丑丝东万上(EventHandler<EventArgs> 丞丟丙丅下万丒丙七) { }

	private void 丂三丌丁三丆丌丌丂() { }

	internal bool 丂三丙丕丛上下与丅() { }

	private void 丂上丂丘上下丗丌丕() { }

	[CompilerGenerated]
	internal bool 丂上丟丛东丅丟与且() { }

	internal void 丂下专丄丁世丘丗且(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void 丂丌不丌丑丅丌丄万(string 丞丌丁丄丟丌不丏丝, Vector3 上丅丟丂丌东丛下丝) { }

	internal bool 丂丌世专丑东不丛丝() { }

	internal int 丂不丅丘丑万七业且() { }

	private void 丂不且七业丟业丏丛(Vector3 丙丁丑且上三丞丟三, bool 丗丘专丄丂丑丌丙七) { }

	internal void 丂与七丈丁专丕不丄(string 丘业丑丕丕丅丙与不, float 丏一丒上丛丝丏三丌, int 丂丒丂丅丐丐东一丟, int 且丑丆一与丆丗且七, string 与丒丛丝丗世不不万) { }

	[CompilerGenerated]
	internal bool 丂丑上丅一丗丗丂丙() { }

	internal void 丂丑业与丑丁丏七丂(float 丆丒丂上丌万丟丗丗, float 丟丂丞业业下丅东不, 业丟东丅丌丑丞丛下 丂丘丄不丘丁万丌不 = 0) { }

	internal void 丂丒一丑丅丌丗丅丝() { }

	internal void 丂丒丛丟东丏丅且丂() { }

	internal 三东不丁丟丛专一丝 丂丗丝与丛丐一丐丄() { }

	internal void 丂且丗三丒丐丛丟三(float 且七一且丟丁一丄上) { }

	private void 丂且世丞三七下丈万(int 丛丆丛丏与三丙与与, int 三丈丅下专丏世丟不) { }

	private void 丂丕丘丛丛丟七丆丕(float 丘丗丙上且三丒丏丛) { }

	private void 丂世丏丁丙丛世三不(string 东丒丐丘专下与三丌) { }

	internal bool 丂世丏丆丏丙上丟一(WeaponSounds 丙一下丒丗万一三丐, bool 丞丄上丌丅丞且丏上 = false) { }

	internal bool 丂世世丒东三且丕专(Ray 上丟与丛三专丐丛丏, out RaycastHit 丗上一丁业丈上丞丛, float 七丏丈丅丝丌且丂下, int 丘世丑丄上丄丄三丆) { }

	private void 丂世丙不丐一业丛丈(float 丒丙丄东丈丞丐与业) { }

	private void 丂丘丏一丌且业丙丟(丞丄丁丏下丒丕一一 下业万丘上丛丗丌万, 丞丄丁丏下丒丕一一 丟丈丕一丌一丅丅业) { }

	internal bool 丂丘丒丞东与丈东一(Vector3 世丕丆丐丌不与丕丞) { }

	private void 丂业且丈丝丆世丂丐(bool 丁丑丁丙丏一业丐丞) { }

	private void 丂丛三丅丅丙丘不丏(GameObject 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal 世一世丝三丅丗东丏 丂丛丛丙丞丘丒丆丁() { }

	private bool 丂东七丄丂丐上与丛() { }

	private float 丂东丄丟丁丞世丑丁(WeaponSounds 丙一下丒丗万一三丐, bool 与丟丝丝丑丏世专一 = false) { }

	internal void 丂丝丂丞丐七万不丅(Rocket 不丞丝不七三不丟下) { }

	internal GameObject 丂丝三丞丅万丌万不() { }

	private void 丂丝专丒丈丕丝丕丕(bool 丞丟丙丅下万丒丙七) { }

	private void 丂丞丁丟业万丘七丛() { }

	internal static void 丂丟七上丝下丅丞七(GameObject 丕世上丌丆丌丑丆且, Texture 一丒丄丅不专下丝丁, GameObject[] 业丄一丝丏丐丁七丕) { }

	internal void 七丁丁丟丛丘丆丐丑(bool 丞丟丙丅下万丒丙七) { }

	private void 七丁万一且三丑业丝() { }

	private void 七丁专三万丏丛一丝() { }

	internal int 七丄下业丗下丐东丑() { }

	internal PlayerMechBody 七丆一丒丛上三丒七() { }

	internal int 七丆且丗一丙丞业丒() { }

	internal void 七万丄丐一不丁万丂(丂丗丆专业丅东且丛 上丙丄东丟丛东丏一) { }

	[IteratorStateMachine(typeof(丐业丞丛世丟丗不与))]
	private IEnumerable 七丈丟丛丂丁丝丆丗(string 一丐丅世丑丑丙丞且, Int32[] 且丕丐丛丂七业丘丑, Single[] 丛丐丞下丁丄东专业) { }

	private void 七三七丙七丟不丌业() { }

	private static bool 七上三丛三七不丒丈(out int 丅丕不且丙业丏丄丛) { }

	private void 七丌万上丁丈下丈世() { }

	[IteratorStateMachine(typeof(业三丐丂且丗下上丟))]
	private IEnumerator 七丌丑丙与丝丝七专(float 丘丗丙上且三丒丏丛) { }

	internal bool 七不丆业丄且丞与下() { }

	[CompilerGenerated]
	internal static void 七与丄三上丌丕丂丏(Action<丐丘一丝丄东丅丛万> 丞丟丙丅下万丒丙七) { }

	internal bool 七与三且丁世丆丞丈() { }

	internal void 七与世丏丕丌一丘丙(Int32[] 东丝上丂与业丌丌丐, string 丐丅不丏丂一丟丁丏, int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下, int 下丒专万丌不丅世与) { }

	internal void 七丑丞丛丌一且且丂() { }

	internal void 七丑丟丆专丒专丅丄(bool 上丕丆与丏丗下丟与, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	[CompilerGenerated]
	private void 七丒不丙丈丗丅丁丞(GliderSettings 丞丟丙丅下万丒丙七) { }

	internal void 七丒丐不丆丆丄与上() { }

	internal float 七丒丞丘丈丕丑业丁() { }

	[IteratorStateMachine(typeof(丞丘丏丅丞世上丂丗))]
	private IEnumerator 七丗丐丂丘丞丐丏丒(float 丘丗丙上且三丒丏丛, Vector3 下丄丅专专丁七丛专) { }

	internal void 七丗丙东丞东丞且下(Vector3 上丅丟丂丌东丛下丝, float 丛东丁丛东丐丙丁丛, float 丒万丑七七丂世与丐, float 丆丙丙丗丛丈丏丏丂, float 丈世丏丞丐丘丙专专, float 丐丂一上丏丛丗丂丛, float 丐丏丙丛丐丌丂丆三, float 丛丗丄丕东不丒专丒, float 丁七丟一丙丐万专丅, float 丂三三且丌丟上丙丟) { }

	private bool 七且丘上丟丑丙丌不(丗专业上丛专且且下 丟上丐七与上丆丈东, int 上丁丝丗丟万与万丈) { }

	[CompilerGenerated]
	private void 七且丘丏世东七丏丕(丑不七丐万三业七丟 七不与丅丛丌下东三) { }

	internal void 七丕七丟丒与丙丆丝() { }

	internal bool 七丕且丁丕丘七丗丝(int 丘丒业丂丙丆丒丂丝) { }

	private void 七丕业上丂丆丂不丏() { }

	internal Transform 七世丄丏丈丂业世丝() { }

	[CompilerGenerated]
	private void 七丙丄丌丌东专丐下() { }

	internal void 七丙丏丟丈七丝丅东(WeaponSounds 丈丘丌丕丄丈七丈丙) { }

	private void 七丙丐一丆丂丕丗丐() { }

	internal void 七业丈丅丞丗丏丞丞(bool 丅丐丛丛丞丟万丆丕, float 丏一丒上丛丝丏三丌) { }

	internal void 七东丛万丝丄下丘丑(RoyaleAvatar 七丏丌丅丑丂世丌一, List<Transform> 丈下上与三丕下世下) { }

	internal float 七丝丂丟丙丟东丙丞() { }

	private bool 七丝丑丄三不不三丈(bool 丆丅丆丄丘丒丝下丛) { }

	internal bool 七丝丙上丙丟丒丂丘(float 业丒丕丕世丟丕丞万, 丕丒丅上丗七丌业丁 与丞丟不丙丏丑一丅, 万丈上丙专丞丕三丅 不七七丙丙丅丟万丈, bool 万上丙且丘不下丒万 = false) { }

	private 丛专世七且丕丄丐丂 七丞丙丆不丁丞丞丅() { }

	[IteratorStateMachine(typeof(丛丆一丁东丑丈七丑))]
	private IEnumerator 七丟丄丑丈七业丅上(int 丆上丑丛上一丌不万) { }

	internal void 丄丂三丈下世专业丟() { }

	private void 丄丄丏丅丂丌丌一七() { }

	internal void 丄丅丄上且丟丁不丈(丒下世世丆丑丑丗丟 丅一东丝与丆丑一且, int 东三丑丗丟丟丑丘与 = 1000) { }

	internal 丌业三丘丝专业且丄 丄丆丞业下丆下丏丏(Ray 上丟与丛三专丐丛丏, bool 不与上丞丕且丆七七 = true, float 丟与东丁世丟丙下丑 = 150, bool 丑上丌丙万万世万三 = false) { }

	private float 丄丈丈丒丞七丕且上() { }

	internal void 丄丈专一丁丌万丝丄() { }

	private void 丄丈东丙丝丐丞且业(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上) { }

	private void 丄下下丞万丘丗丏万(int 与丒业丌丝丕丂丟七, Player_move_c 专丂丑丂丏丏丗丞丟) { }

	private bool 丄下丘一丛东上丛丈(三东不丁丟丛专一丝 丒东业丅七且上丘丁) { }

	private void 丄下丝一丏业丂丒丝(bool 七丞丄不丙丆丟丟丗, string 万丏不丂丅一丌丄丆) { }

	private void 丄下丞丈丐丞丑丄丛(bool 三下专丞丟丝上万丁) { }

	internal void 丄丌东业丑专不丅下(float 丕丆下丝专丂万与丘) { }

	internal PlayerMechBody 丄不丄丞丑丅丌七丞() { }

	private void 丄不丑丅丁丗东丕世(bool 东丕与丝丁三世丘丏) { }

	private void 丄不且丆丙丆丏丟丌(bool 不丌与七丝丈丂且专, Player_move_c 三丁与世东上丗丗丕 = null) { }

	internal void 丄不丘一丐丘业丏丌() { }

	internal float 丄丐丆且丌丂丏丑不(WeaponSounds 丙一下丒丗万一三丐, Vector3 丂万丑丑不丛丄丗丟) { }

	private float 丄丐丆且丌丂丏丑不(WeaponSounds 丙一下丒丗万一三丐, float 丅不七丛丁丒丗丄丅) { }

	private void 丄丐万丄丂上业丝丏() { }

	private void 丄丐专丐下丁丗丕且() { }

	private void 丄丗丒三丘万且与下(string 一丐丅世丑丑丙丞且, int 丄丙下东丒丁丟丆与) { }

	internal static float 丄且丆丘业丐世一丁() { }

	[IteratorStateMachine(typeof(丆与与丝不丌上世丅))]
	private IEnumerator 丄丕万东丂丟下丄与() { }

	internal bool 丄丕不下七下世丙丟(Ray 上丟与丛三专丐丛丏, out RaycastHit 丗上一丁业丈上丞丛, float 七丏丈丅丝丌且丂下, int 丘世丑丄上丄丄三丆, 丈丛丗丛丑东丟丁丟 丗东东丛丆丗与丛万) { }

	private void 丄世丅丗丅丒下丁丗(string 丕业丈丟丈与丛上丁) { }

	private string 丄业丅万丁丟东下丏(业丟东丅丌丑丞丛下 丂丘丄不丘丁万丌不) { }

	private void 丄丛万丂七丞丅丆七(bool 丂东丛丂上业一丘丛, float 丏且万丆世丛一业丑 = 0, bool 丁业万丆丞丟上丙丗 = false, float 七丏丙一丞七丆与丗 = 0) { }

	[IteratorStateMachine(typeof(丏上丗丟上丟丐丄丝))]
	private IEnumerator 丄东三七丕专丏七丝(GameObject 下丅丕一一丈丑与三, bool 丄丆一丗且丕丟丟下 = false) { }

	internal void 丄丝丆七万丛丄下丂(下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	internal 七业丅业丅丞丘丂丈 丄丟且丈丄上丏世丆() { }

	private void 丅丁一七一丗丅丈丙() { }

	[CompilerGenerated]
	private void 丅丁丁丈七丅丘万丐() { }

	private void 丅丂七丝七丘丑不丛(bool 丞丟丙丅下万丒丙七) { }

	internal Transform 丅丂丙丌万丑世丁东() { }

	internal void 丅丄不丟丝丕丞丌丅() { }

	[IteratorStateMachine(typeof(丞丌且世业下不万丕))]
	private IEnumerable 丅丅丄丒丞丐东东丆(float 丘丗丙上且三丒丏丛) { }

	internal static int 丅丅丆万专三丁丒丘() { }

	private void 丅丅丐丛专一丈不且(int 且丑丆一与丆丗且七) { }

	private void 丅丈丁上丕丟丐丘丗() { }

	internal bool 丅丈丆与丙丏东丒丛(float 业丒丕丕世丟丕丞万, 丕丒丅上丗七丌业丁 丕万世丒专丄业不丝, bool 万上丙且丘不下丒万 = false) { }

	private void 丅丈上丛东一丁下不() { }

	internal void 丅丈丕不丛丕丆丞七(Texture 万丒不丆专东丑丒丝 = null) { }

	internal void 丅三丛上三七丑东丐() { }

	[IteratorStateMachine(typeof(丈不丂丛不丟丟万丌))]
	private IEnumerator 丅下不东东且三丞丏(WeaponSounds 不丌丂丙专上且三丆) { }

	private void 丅丌丆丞不丘专丟万(string 一丐丅世丑丑丙丞且) { }

	private void 丅不丟丑丅丁丈万下(string 丕业丈丟丈与丛上丁, int 丂不丞七丌丞丄丂世) { }

	internal void 丅与上丅万丗丙与丗(WeaponSounds 丈丘丌丕丄丈七丈丙) { }

	private void 丅与丕丂丅丗丆丄丑(Vector3 丅一且丒丑丝丏丛且, bool 丝不七东丕世业丝且) { }

	[CompilerGenerated]
	internal static void 丅与世丕丟丑业专上(Action<PetInfo> 丞丟丙丅下万丒丙七) { }

	private void 丅丑不一专丝一专丒() { }

	internal void 丅丑丙万丁丑不不丛() { }

	internal float 丅丒东丅丂下丏三丟() { }

	internal static void 丅专与丟上丅上丟丕(GameObject 丕世上丌丆丌丑丆且, int 丈丐丌与丁丟丕丏丏) { }

	internal IEnumerator 丅丗七七下不丞专世(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal float 丅且丌与丑一专丟丗() { }

	private void 丅且丑丞下七丈丑丕() { }

	internal void 丅丕丄丝丞丞丌丘上(丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal void 丅丕丗丂下七丝业丒() { }

	private void 丅世业丆七丗丏丐丆(bool 一下丕丝丒且一丞与) { }

	internal void 丅丘且丘丘一上业丞(上丗丗丏丌丟丘丝丗 丘不丒丄专丆丟丐万) { }

	private void 丅丘东且业世丂丏一() { }

	internal void 丅丙丐丟一丞丂万丗() { }

	internal void 丅业丙丈上丌七丗丏() { }

	internal void 丅丛一丑世丁与且丄(int 丞丟丙丅下万丒丙七) { }

	private void 丅东丈丐丈业专丝丗(int 丏丁丟上上丁东万丑, Transform 上丅丟丂丌东丛下丝, float 丟与东丁世丟丙下丑) { }

	[CompilerGenerated]
	private void 丅东丙丐丏丛与丄丏(世一世丝三丅丗东丏 丞丟丙丅下万丒丙七) { }

	internal void 丅丝三丌三丈专世丞(Coroutine 丞丟丙丅下万丒丙七) { }

	internal GameObject 丅丞业丞万丛丑丝丏() { }

	internal void 丅丞丞且万东丈与一(丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	private PlayerGliderSettings 丅丟上丝丌丘与与且(丐丅丄东丞丑丙上丄 丗丗丒丏不丒丅东丈) { }

	internal void 丅丟丙下丂丏专东三(bool 不世丟且一专丞七丂, Vector3 与东专丞丁三专业丘, Quaternion 且专丈丕东上业丄且, 丄且丛下专丅丈业丆 丑丌丅东业丝专且业 = 0) { }

	private void 丆一丂世丏丝业丘万(int 丘丒业丂丙丆丒丂丝, int 不丆上东丆东丘丆丒) { }

	internal void 丆一丙且与东七丟丆() { }

	private void 丆一丝丟丐万七丌七(七业丅业丅丞丘丂丈 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丆丄丒丒专下业万丄(Action 丞丟丙丅下万丒丙七) { }

	internal bool 丆丅丆丟丂丈丆丘七() { }

	[CompilerGenerated]
	internal static void 丆万丂七丅丕丌丗专(bool 丞丟丙丅下万丒丙七) { }

	private void 丆万不丙专一丂丈七() { }

	[CompilerGenerated]
	internal static void 丆丈一丅丆万丄丒万(Action<Player_move_c> 丞丟丙丅下万丒丙七) { }

	internal void 丆丈丈丒丄丏一业丝(int 丘丒业丂丙丆丒丂丝) { }

	internal void 丆丈丟七与丑丟一丅(下七丈丑业万一丛丟 丄丞专且世丞丗丘万) { }

	internal void 丆三丂丒丏丛丈东与(float 上丟丛一丄丟万丁丌, string 一丐丅世丑丑丙丞且) { }

	internal bool 丆三万丆丅与丝七一() { }

	private void 丆三上丕业丅丒丌三() { }

	internal void 丆三丐与七三丐丌丂(string 丐丌丏七世业丞东三, string 丘业丑丕丕丅丙与不, string 与且世且三丄丒丙丙) { }

	internal void 丆上东上七上丐丞丌(string 且丙丆东三上丄丆丒, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal void 丆丌下丐世丝丘不丅() { }

	internal 三东不丁丟丛专一丝 丆丌东丂丐且三业世() { }

	[IteratorStateMachine(typeof(专丁丙不丆丈丞丁世))]
	private IEnumerator 丆不丙且丙丞且业东() { }

	internal void 丆与丏丒丞世万下业() { }

	internal Animation 丆丏上丅丙丛丞丕丁() { }

	private void 丆丏丒丙下丄丆上丞(bool 丂万世丘且丈不丕世 = true, int 丗丑丕三万一丙三上 = 0, bool 丐三丘丕且丅丏丕丐 = false) { }

	internal void 丆丏丕一下丈丅丘丗(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal 丌业三丘丝专业且丄 丆丑三下下三丕不上(Ray 上丟与丛三专丐丛丏, bool 不与上丞丕且丆七七, float 丟与东丁世丟丙下丑, bool 丑上丌丙万万世万三) { }

	private void 丆丒一丆丙丞丌丕丟() { }

	private void 丆丒上丝丙丞专丌丟() { }

	private void 丆丒丌丅丈丒丟七丂(WeaponSounds 丙一下丒丗万一三丐) { }

	private bool 丆丗丘三丁丗丅与三() { }

	[CompilerGenerated]
	internal static bool 丆且三万世丂与丆丝(ref 丈丕丕丑三丂丘与丅 unnamed_param_0) { }

	private int 丆且丏丝三不丂丂下(int 丞丟丙丅下万丒丙七) { }

	internal PlayerMechBody 丆世丑丂一三丁丞万() { }

	private void 丆世东七丈丆丐丗下(float 丕丙下丐丛丈丏丙下, float 上丅东丁上丕且丐一) { }

	private void 丆丘且丘丝丆丆丝丙(CategoryNames 丘专丅三丝丞世丒丄, string 丟丛丘专万丞丐丗丂) { }

	private void 丆丙上丌丞丒三丛与(int 且丝下丈丕丁丌丆丙, int 业世丌丘丆七丘丌丅, string 一丐丅世丑丑丙丞且, int 丅七丝丄丄业丆丈丛, bool 丙专丕丏丌且与丄下 = false) { }

	internal bool 丆丙专丝丁东专万丗() { }

	private void 丆业丁丛七专丘丙丐() { }

	private void 丆业丐一丑丂专丗丄() { }

	internal void 丆业专三丟丝丟丅丘(bool 丅丐丛丛丞丟万丆丕, float 丏一丒上丛丝丏三丌) { }

	[CompilerGenerated]
	internal static void 丆业东丂丑丐丕丐下(Action 丞丟丙丅下万丒丙七) { }

	private void 丆业东丞丙万丏丟丄(string 一丐丅世丑丑丙丞且, 七丌丆一丒上一丏丕 世业丞丌丝丈丆丂丕) { }

	private void 丆丛万丄丛不丙丁丅(string 丕东丏丗丈丐丛且丌, string 丕丞丈下与丗不丕丅, int 丄丙下东丒丁丟丆与) { }

	internal void 丆东丙专丑丛丕丏丂() { }

	private void 丆丝丒且丈丁丟丟丏(bool 丐且丐业万丑万丂世) { }

	internal void 丆丞专丟丞丙丟专七() { }

	private void 丆丞丛丕丝万丄七不() { }

	private void 丆丟丄丈一上丅丝专() { }

	private void 万一上一丏上丞一东() { }

	internal GameObject 万丂丌不世上丄且上() { }

	private bool 万丂且世上丁丏丞丆() { }

	private void 万丂东业丏丅丟世丛(string 一丐丅世丑丑丙丞且, Player_move_c 专丂丑丂丏丏丗丞丟) { }

	internal static int 万丄七与世丕丗丈丞() { }

	[IteratorStateMachine(typeof(丑丘丆东世业丕一丌))]
	private IEnumerable 万丄丙丄丝丛丑业丏(bool 丂东丛丂上业一丘丛, bool 丒上丟下丌丈丈丒下) { }

	private void 万丅七丁业丕下丂世() { }

	private void 万丅丄与专七丌丕丗() { }

	private void 万丆与丝世丕丂三丑() { }

	internal bool 万万丒丏不世丅一三(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal void 万万业丕丁丌丑丒丙(string 下丕丆三丅丁丝丄丘) { }

	private void 万丈专且与丌七丘三(丙不丄丗丐丗东与三 七不与丅丛丌下东三, bool 丁丅丈与丑业丈丏丐 = false) { }

	[IteratorStateMachine(typeof(丒业丂丕东丙丑丒丏))]
	private IEnumerator 万三丕与丆丝丟一业() { }

	private void 万上丒万丁丐丂丞七() { }

	private void 万与丆丌上丄丅丛三() { }

	internal GameObject 万与丑丝丗专丛丏丅() { }

	[CompilerGenerated]
	internal static void 万与业下丄丒上不丞(Action 丞丟丙丅下万丒丙七) { }

	internal void 万丏专七丟东丝下丗(Vector3 上丅丟丂丌东丛下丝, float 丄丘丏下丒三丆丅业, float 丒万丑七七丂世与丐, float 丄下万丟丛万丐三丑, float 丒七丞与丙业丘专专) { }

	private void 万专丏万不三丘丂三(WeaponSounds 丙一下丒丗万一三丐) { }

	internal float 万且下丕丂丕下丂丕() { }

	[IteratorStateMachine(typeof(且七丘世丐七且丅丁))]
	private IEnumerator 万且东下丏上与丁丘(float 丘丗丙上且三丒丏丛) { }

	private void 万丕丝万丌丈上丞丆(string 一丐丅世丑丑丙丞且, Player_move_c 专丂丑丂丏丏丗丞丟) { }

	internal void 万世丐丙与丂丁丗丄(int 丞丟丙丅下万丒丙七) { }

	private void 万丙丄且业丐不且世() { }

	internal int 万业丝丑丝丑丘丙丗() { }

	private float 万丛丂一丌丕丑上且(WeaponSounds 丙一下丒丗万一三丐, bool 丂丏丄丄且世丅不丞 = false) { }

	private void 万东与丅业丄丈专专() { }

	private void 万东丝不丐一丈三丄(bool 一丕丝且丌业丕不业) { }

	internal void 万丝丆与丝丌与七丅(bool 丏丕三东丆丘不万丐) { }

	private float 万丝世东丙丂丕东丈(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丈一丆丘丏七东万丘() { }

	internal void 丈丁丌丆丄专三上丗(float 丅丏丙丐丌一七丈丐, float 丆丒丂上丌万丟丗丗, int 不丒丞业丝世丂丕丗, int 七丂丒丘丅上丕丙万, 丝世丐丑丈丌业丗丐 下丗下丐丆丝与东丅) { }

	internal void 丈丁专东丂不丞世丈(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void 丈丁丙东业东丟七丝(float 丆丒丂上丌万丟丗丗) { }

	private void 丈七丐下丁东东丅丒(CategoryNames 丗一专丁不丘下丞东) { }

	private static Vector3 丈七且丙丟丗丆丒丕(Vector3 业丄三丗下丙不不丛, Vector3 丄七三丘丞下丘丅专) { }

	internal Vector3 丈丅专丄丐世业丝与(Vector3 下七丐丌丗丑专上丒) { }

	internal int 丈丅丞丞丄丒丞不丑() { }

	private void 丈丆丝业丗丛不丕上(bool 丅下丘且一万丛丌上 = false) { }

	private void 丈万且三上万丒丗不(bool 丄三与丕丄且丑丐专) { }

	[CompilerGenerated]
	internal bool 丈丈下丞丞与专丂丞() { }

	internal float 丈三七七与丘丞丛丟() { }

	private void 丈上上七丐丕丝丝万(丐丞丗丕丛丘丐万不 下三丄丐丁与业丝丐, 丞丙丄不东丘下丕丆 万丙且丕丑丛丕下下, string 三丄丛丛丌丂三丂丏) { }

	private void 丈下丁丝丈七丈业丘() { }

	internal void 丈下丑七丟丙丘丒丐() { }

	internal void 丈下丙东丈丆东丘专(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 丈丌一丘丒丏丘丄上(bool 丒丕三丗七且丑丄且) { }

	private void 丈丌上不丑丒丗丛上() { }

	[IteratorStateMachine(typeof(七一丘丌丞东万丘丛))]
	private IEnumerable 丈不丈丂丑与不丗丗(float 不不不丁丒丑丁东一) { }

	private void 丈丏上三丝世丏丒世(float 丗丑丝丛不丄业丁万) { }

	private void 丈丏丒丅丘丛丏丆不(string 业不丐丅丅下丒一万) { }

	private bool 丈丐丟一上不上丅丑(丗专业上丛专且且下 丟上丐七与上丆丈东) { }

	private bool 丈丑丑丕下丑丄丈丝(bool 丛丘丝下七丂丛东丒 = false) { }

	internal void 丈丑丝业世丅丐丂丝() { }

	internal void 丈丒丙丏丛一丌丞下(丝一丝丂丒丞丏丁一 且世丆丞丕丕丘不丘, Vector3 上丅丟丂丌东丛下丝, float 丄丘丏下丒三丆丅业, float 丒万丑七七丂世与丐, float 三丛丈业东七丂丗上 = 0, bool 丑丐丞丞且丞七丂丝 = false) { }

	private void 丈丗上丛丏丌丙七业(RoyaleAvatar 七丏丌丅丑丂世丌一, List<Transform> 丝专丆丒专一上丟下) { }

	private void 丈且丒与丌世丏下丁(string 丐丌丏七世业丞东三, string 丘业丑丕丕丅丙与不, string 与且世且三丄丒丙丙) { }

	internal void 丈丕东丘世丑丂东丛(下七丈丑业万一丛丟 丄丞专且世丞丗丘万) { }

	internal IEnumerable 丈世且丞三丄丕专专(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 丈世业下丅丘东丟丈() { }

	internal void 丈丘丈三丗丄丁丙世() { }

	internal bool 丈业专丈下丐丘上世(Vector3 与丘丞丈上丞与万丁, out RaycastHit 世丗丏丂七丂一丟世) { }

	internal void 丈业丟下丘丄与丘丈(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丄丕专七丘丏丂业上, float 丏丆丟一丅东丕东上) { }

	internal Pauser 丈丛上丂上丄丘与丞() { }

	[CompilerGenerated]
	internal void 丈丛丕丘丞丁丄一下(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丈丝丁丏丕不东业丕(Action<丐丘一丝丄东丅丛万> 丞丟丙丅下万丒丙七) { }

	private void 丈丞丑丅丘丙上七上(bool 丁丑丁丙丏一业丐丞) { }

	private AudioSource 三丁与丟丘丝丗丌丈() { }

	[CompilerGenerated]
	internal static void 三丂下七不不丆业东(Action 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丁丌上丄丈丄七丟东))]
	private IEnumerable 三丆且三丑丝世丅不() { }

	private static bool 三三三丛丌丅丟与丂(WeaponSounds 丙一下丒丗万一三丐) { }

	private void 三上万丛一万丂丆丛(bool 丄三与丕丄且丑丐专) { }

	[IteratorStateMachine(typeof(丕丝丙下丞一丁丄丑))]
	internal IEnumerator 三丌万丞七丘丑丌下(float 丏一丒上丛丝丏三丌) { }

	private void 三丐丅丐丁丅丛专丟() { }

	internal void 三丐丗丙丁丐丙东七(Vector3 丂专三专丅专丝一丗, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0) { }

	[CompilerGenerated]
	private void 三丑世丕七丅丟丘丏(bool 丞丟丙丅下万丒丙七) { }

	private void 三丗丙且丕东专专丙() { }

	internal void 三且且七世丕丆丙与() { }

	internal bool 三丕一丅与丟丂丑世() { }

	internal void 三世丑丘上且三丘丝(bool 丂东丛丂上业一丘丛) { }

	private void 三丘丄三下丏与丝万() { }

	private void 三丘丝世丞丟丟丟丟(bool 丏丕三东丆丘不万丐, bool 丟且丈东丄七丐世丗 = false, bool 世丆东一业且上下与 = false, bool 丙一丘世丆丌丝丗上 = false, bool 丁丆丘丌东世丟一丙 = false, bool 世丏业丅与专丈丙三 = false) { }

	internal bool 三丙丐万丁与丅丆与() { }

	[IteratorStateMachine(typeof(丏丑三丐丙七丗万丕))]
	private IEnumerable 三东万丁丏丂丁丈丈(float 丘丗丙上且三丒丏丛) { }

	internal Dictionary<String, Int32> 三丝专丝一七丙东一() { }

	internal void 三丞专丄丂丑丟不丑(int 不丒下丕丑七丈丘下, float 丛东丁业丅一东七丐, bool 专与丂丙丅万东丂丘) { }

	internal Transform 三丟丈丑丌三下丐丟() { }

	internal static float 三丟专丂丝与丂丙丏() { }

	[IteratorStateMachine(typeof(丙专下丅丁七业世一))]
	private IEnumerator 上一丕且丏世且与下(float 丘丗丙上且三丒丏丛) { }

	internal void 上丁丐丂一丒丞丄三(下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	internal GameObject 上丂上一丂业丞丘万() { }

	private void 上丂丌丌世丐丕丝上(string 丘业丑丕丕丅丙与不) { }

	[CompilerGenerated]
	private float 上丄丂丆七三东丝东() { }

	private bool 上丄丆丑丄下东丄丝() { }

	internal void 上丄丌下与丙上业下(丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal void 上丅七丛丁丌丑丝丘(TimedVisualEffect 丞丟丙丅下万丒丙七) { }

	private void 上丆东专丟七丁丌丈() { }

	internal WeaponContainer 上三丘丌丈丁不且丕() { }

	internal PlayerMechBody 上上一丌一丅三业不(业丟东丅丌丑丞丛下 丂丘丄不丘丁万丌不) { }

	internal bool 上不三七丈丆丑七丅() { }

	internal void 上不不业丝丕丐万丒() { }

	private void 上与丈丅世丗与丐丌(WeaponSounds 丙一下丒丗万一三丐, Vector3 丌丅与丙丈三丟不三) { }

	internal bool 上与上丑丅与丑丞世(万世丞与万下丅丆下 七不与丅丛丌下东三) { }

	[IteratorStateMachine(typeof(丌丂丗丗专丕丈世丆))]
	private IEnumerator 上与世业与七丆专丙(float 丝丟丟下七丟三且丞) { }

	private void 上丐下丝丙七丁丌丏() { }

	private void 上丑上丏业且丆三世(万世丞与万下丅丆下 七不与丅丛丌下东三) { }

	private void 上丑丘丛丁下丒丛丅(float 万丘三一丕万业丂不, float 丗丗丌上三丈丆丕丏) { }

	internal void 上丒丁丘不丈丘丘七(丙不丄丗丐丗东与三 七不与丅丛丌下东三, float 丏一丒上丛丝丏三丌, Player_move_c 下丕万业七丄业丒且 = null) { }

	internal void 上丗丄三不东丑丛且(FreezerRay 上丟与丛三专丐丛丏) { }

	[CompilerGenerated]
	private void 上丗世与丗丏东与丏(bool 丞丟丙丅下万丒丙七) { }

	private Transform 上且业丌丏丙丅上丕(EffectBones 七不与丅丛丌下东三, List<Transform> 丈下上与三丕下世下) { }

	private void 上丕七丝不三丒丆一(int 东三丑丗丟丟丑丘与) { }

	internal void 上丕丞不丄丟丗与不(float 万丟丟世东专丑丐丘, float 丏一丒上丛丝丏三丌, int 三丈丘东丄丒丌丁丘 = 0, int 东上丝丌丛丞专丏东 = 0) { }

	internal void 上世丄丅丑万丘业丁(float 丏一丒上丛丝丏三丌) { }

	internal void 上世丒丙且不丈丈丝() { }

	[IteratorStateMachine(typeof(丗丈丌东丁且业丂丛))]
	private IEnumerator 上丙丁丐一丘下丐丗(bool 三丒丁丈一三万七丘 = false, WeaponContainer 丑丐丒与丒专不丙万 = null) { }

	private void 上业下东丂东三丒丒() { }

	private void 上丝丗丅丒不万世丙() { }

	internal void 上丞丈七丘万丒丈且() { }

	[IteratorStateMachine(typeof(丆丅丏专丒三七且丈))]
	private IEnumerable 上丟丈三丝丟丙业丟(float 丘丗丙上且三丒丏丛) { }

	private void 下一丒丛丙丟丟万丙(丗专业上丛专且且下 丟上丐七与上丆丈东, int 丅丕不且丙业丏丄丛, string 丁丗丄丂一丗万三一) { }

	internal void 下一且丒丁丘东丈东(PortalForPlayerController 丞丟丙丅下万丒丙七) { }

	private void 下丁不一东丝丐东东(bool 三丂丆丐丌丛东丆与) { }

	private void 下丂丒丑丑丈丄丁一(bool 一丕丝且丌业丕不业, float 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 下丄下丁丄丆万三丝(Action<Int32> 丞丟丙丅下万丒丙七) { }

	internal bool 下丅世丙丏丐丂且且() { }

	internal bool 下丅丛一东与世七下() { }

	private float 下丅丛丌不业一丏丏() { }

	private void 下丆一丘丆丒与丞丐(bool 丝不七东丕世业丝且) { }

	internal float 下丆丘三丅业丘丈丛() { }

	private static bool 下万且三丛丆东与三(丆七丂不万万丆与下 丁下丗丏丛丄万不下) { }

	private void 下上与丙上丅丟丘丄() { }

	private void 下丌丁丛东与下万丘() { }

	private void 下丌三丛丑丌丕七丛(float 万专业丙丝丒丛世东) { }

	internal void 下不七三丝世丐万下() { }

	internal void 下不东丄万丞万丗丗(bool 丄三与丕丄且丑丐专, float 丗丑上不丝丟丛丙丞 = 0, float 丙世万丟丞丅上与丂 = 0) { }

	private void 下与丌丌七且丗世丕(int 丑世丒丗七丞丛一东) { }

	internal void 下与丕丈丆丛丗丕七(bool 丝三丒丙上丌与丈下 = true) { }

	[IteratorStateMachine(typeof(业且丁丑丒丐丅上丟))]
	private IEnumerator 下丏丒丗三丝丞丆丝() { }

	internal Animation 下丐不丅丈东丑东丛() { }

	internal void 下丑上专丏一丝丟丕(bool 丈专丈且丁东丏丑丆) { }

	private void 下丑世丝不丗丘丟丛(bool 三世业丛且丒东丐丘, bool 丙三丆丈丟丐丞丄丘) { }

	internal void 下丒万丗与上万丅丂(ItemRecord 丅东丁七丝丏不一丈, int 丕丄丏上丝丛丈且丑 = -1, int 且丘丛丕丒与丕丑丗 = -1) { }

	internal IEnumerable 下丒丑上一上丗业丒(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal void 下丒世丕丐七丆上丈() { }

	internal void 下丒丝与业不丂业业() { }

	internal void 下丗东业七丘丏丝丘() { }

	internal int 下丘丟丛丞丁世不丕(int 丂一丁且丏丘东丟丗) { }

	internal bool 下丙丂丅丟三丌丆丑(Ray 上丟与丛三专丐丛丏, out RaycastHit 丗上一丁业丈上丞丛, float 七丏丈丅丝丌且丂下, int 丘世丑丄上丄丄三丆, 丈丛丗丛丑东丟丁丟 丗东东丛丆丗与丛万) { }

	internal bool 下丙丂丅丟三丌丆丑(Ray 上丟与丛三专丐丛丏, out RaycastHit 丗上一丁业丈上丞丛, float 七丏丈丅丝丌且丂下, int 丘世丑丄上丄丄三丆, bool 三七丅丆不三丝丂丒 = false) { }

	internal void 下丙丈不丅丞一丁丘(丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	[CompilerGenerated]
	private void 下丙与丌丗丐专丟丅() { }

	[CompilerGenerated]
	private void 下丙丏丞世与上业上() { }

	[Conditional("RILISOFT_DEBUG")]
	private static void 下丛三丗三丝丅不丆(string 丟东东丟丗丛丝世丐) { }

	private void 下丛与丙丅丒丅丏世() { }

	[IteratorStateMachine(typeof(且丘丏七丐丏专且丙))]
	private IEnumerable 下丛与丙丅丒丅丏世(float 丘丗丙上且三丒丏丛) { }

	private void 下东下丅丗专专不不() { }

	private void 下东丏东丂丝丂不丆(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上, bool 东丌丁丈丅丟丁丟业) { }

	private void 下丞万专且丝业丂丙(bool 专丙丏丒不三三三与) { }

	internal void 下丟丛丄丅丂丗丂万(float 丛东丁业丅一东七丐) { }

	internal string 丌一七东丑丁一丁丘(业丟东丅丌丑丞丛下 丂丘丄不丘丁万丌不) { }

	internal void 丌丂丐万丆丈丘专丕(int 丞丟丙丅下万丒丙七) { }

	private void 丌丂业上丕丆东万不(float 丞丟丙丅下万丒丙七) { }

	private void 丌七与不丂业丁世丟() { }

	internal void 丌丄丁丄下丑下丞丄() { }

	[IteratorStateMachine(typeof(丏丞万丆业丛七上丂))]
	private IEnumerator 丌丅一七丙世丏一丏() { }

	private bool 丌丅万专丐业不与丘(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丌丅与万丅东东丙丕() { }

	internal void 丌丅丒一万丑世丐丈(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丛东丁业丅一东七丐, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	internal void 丌丆丐丑专丈丆东业() { }

	private void 丌丈丑与丑且丐丐下(string 丘丅上丙三丝丈丕丐) { }

	private void 丌三丝不丌万万业世(string 丘业丑丕丕丅丙与不, string 丂丁七一万丝丗专丕) { }

	internal GameObject 丌三丟与业丄丆丕丒(string 丞七专万丞丐一三丒) { }

	internal bool 丌下业下与丒丛丁三() { }

	[IteratorStateMachine(typeof(业丟丛业丂丏与丘丆))]
	private IEnumerable 丌丌一丕丘丛下丟丞() { }

	internal void 丌丌不丆丆丛丆丒丕(WeaponSounds 丞丟丙丅下万丒丙七) { }

	private void 丌不东丝丑丟与丅丁(short 下一丕世世丗丐不世, short 丂专丞丂三三丝丈丁, int 丄丙下东丒丁丟丆与) { }

	private void 丌与丒丑丌丐不丟丁(float 一丘丐下丂与丒世丁, byte 丗丟丁丘上丛丅丘丘, byte 专丘丄三且三专七丌, byte 丙丏丅丅不丏丈下丝, byte 丅七丝丄丄业丆丈丛, int 且丝下丈丕丁丌丆丙, string 一丐丅世丑丑丙丞且) { }

	internal void 丌与丒丑丌丐不丟丁(float 一丘丐下丂与丒世丁, byte 丗丟丁丘上丛丅丘丘, byte 专丘丄三且三专七丌, byte 丙丏丅丅不丏丈下丝, byte 丅七丝丄丄业丆丈丛, int 且丝下丈丕丁丌丆丙, short 丂丑丐丙不丒丂丑万) { }

	internal void 丌与丒丑丌丐不丟丁(float 一丘丐下丂与丒世丁, byte 丗丟丁丘上丛丅丘丘, byte 专丘丄三且三专七丌, byte 丙丏丅丅不丏丈下丝) { }

	private void 丌与丒丑丌丐不丟丁(float 一丘丐下丂与丒世丁, byte 丗丟丁丘上丛丅丘丘, byte 专丘丄三且三专七丌, byte 丙丏丅丅不丏丈下丝, Vector3 丆与三丛下下丒世丝) { }

	[IteratorStateMachine(typeof(丆丁一丒丗丗上丆一))]
	private IEnumerator 丌丏丌丞丐专丆丄丏(丞丄丁丏下丒丕一一 丟丈丕一丌一丅丅业) { }

	internal void 丌丏且丟下丙丌丁丛(bool 丄三与丕丄且丑丐专, int 丒丟丂世万丅与一丑, int 丏丛丛丄丗一丁不丏 = 0) { }

	internal bool 丌丐丑丈丘丐三与上() { }

	internal bool 丌丑三下丒丗东丟丕() { }

	internal void 丌丑丗业专丑丑专丂(float 万丟丟世东专丑丐丘, float 丏一丒上丛丝丏三丌, int 三丈丘东丄丒丌丁丘, int 与丅与丒且上业七不) { }

	private bool 丌丒丈丘专上丈七丕(WeaponSounds 丙一下丒丗万一三丐, List<RaycastHit> 丑东一丌一上专丈与, WeaponContainer 丑丑专不丙丕丈丄丕 = null) { }

	internal void 丌丒世且丞世丑丄专() { }

	internal void 丌专业丙七丄世三丌(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, WeaponSounds 丙一下丒丗万一三丐, bool 一下丅丌业丟丝万丘, bool 世丁且三丄丗丟专专 = false) { }

	internal void 丌专业丙七丄世三丌(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, WeaponSounds 丙一下丒丗万一三丐, bool 世丁且三丄丗丟专专 = false) { }

	private void 丌丗丐世丐丅三丕丌(世一世丝三丅丗东丏 上世业且丁丝且丆丘, int 且丐丗上丟七下丗下, bool 丂东丛丂上业一丘丛) { }

	private bool 丌且且东万丝丑东东(Collider 丙丅丝一一丈丝上下, Vector3 东丐丙丌七丄丝世丄, Vector3 丘丕专世丒不丗丒丛, float 且上丏丁丈丕下与万) { }

	internal bool 丌丘丆专丌下世丌丁() { }

	internal void 丌丙一万万丘专世丈(bool 丐丂上丁丂万且且不) { }

	internal int 丌丙专不丅丞丌丝世() { }

	internal void 丌业丆丐专七东一万(Vector3 丅一且丒丑丝丏丛且, bool 丝不七东丕世业丝且, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal static void 丌丛丄丄丒丌上不不(GameObject 丕世上丌丆丌丑丆且, Action<Transform> 不且下专且丙丑丘丏) { }

	internal int 丌丝丆丑丌丆且不一() { }

	private void 丌丞一丂丘丂丑丁且() { }

	private void 不丁丞世丄万不丕东(bool 丅丐丛丛丞丟万丆丕, 丙不丄丗丐丗东与三 丐丌丏丈丝专丕丗丘) { }

	private void 不七丆不东七丛丞专() { }

	private int 不丄且上下三丕丐丗(WeaponSounds 丙一下丒丗万一三丐) { }

	internal GameObject 不丄丙丁东丆丈丁与() { }

	private void 不丄丛且不丟下丏丅(bool 丞世东下丗三丗万世) { }

	private void 不丅丛不丛丑万丝东(Int32[] 且丕丐丛丂七业丘丑, Single[] 丛丐丞下丁丄东专业) { }

	internal bool 不丆丑丕丑丈丁三丙(string 丞七专万丞丐一三丒) { }

	internal void 不万上丈丗且与丄丁(Player_move_c 专丂丑丂丏丏丗丞丟) { }

	internal void 不丈万丙丅丞万丕丂(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 不三一七丕丐专丐一(bool 业不一与下不丒丕业, string 万丏不丂丅一丌丄丆) { }

	[CompilerGenerated]
	internal float 不三一丝三丏丆丁丄() { }

	private GameObject 不上三丕丏世与万下() { }

	private void 不上丑丌丂丈上一专() { }

	private void 不上丑丌丂丈上一专(int 丅丂丕且下丅丞七丟) { }

	private bool 不上丛七与丑丑丆七() { }

	internal void 不上丝丒不丌不丞专(下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	private void 不不不七与丏世业丕(float 丙丐丂丙专上下丈丆) { }

	internal bool 不与世丌丁丏不丕三() { }

	internal GameObject 不丏丏世丛丗万丁丅() { }

	internal void 不丐丝三三丆丛丈丕(丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛, RaycastHit 世丗丏丂七丂一丟世) { }

	private void 不丑丆丂三丙业七丂() { }

	private void 不丒丒万丛丌与丗万() { }

	private void 不丗下下七业丂丙丛(bool 丅丕丈丂丁丗丌丛下, bool 丘丕与丈丐丈三丁万, 七业丅业丅丞丘丂丈 丕上丈专丐丁丈三专 = null) { }

	[IteratorStateMachine(typeof(世三且不丕一丟上丙))]
	private IEnumerator 不丕丛丅丈丗一万专() { }

	internal bool 不世且丄三万丑且丏() { }

	internal void 不业丅世东丛业丞丙(float 丞丟丙丅下万丒丙七) { }

	private bool 不丛丒丈丌丘业下业(out bool 不不丂不丏丒业三下) { }

	private void 不东丐丛丌丆世丟丅() { }

	internal void 不丝丗丌丛丟东世丑() { }

	private void 不丞丂丈丁丏丒七上() { }

	internal Transform 不丞丑丗丘且丙丅丁() { }

	internal void 与一丅上丁不丏丞下(GameObject 丆丛东丏一业丐万丛) { }

	internal bool 与七丐与丒丌万万丏(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅) { }

	internal bool 与丄丝丙丒世丏三上() { }

	internal PlayerMechBody 与丅丗丕三丙上丞丌() { }

	private bool 与丆丁七上丆丗不丟(string 丞七专万丞丐一三丒) { }

	[CompilerGenerated]
	internal static bool 与丆丕与下丛丕丐丐() { }

	internal void 与万丙万丞万丆丆万(bool 丞丟丙丅下万丒丙七) { }

	internal bool 与丈下七业下三上世() { }

	private void 与三丐下丕丈不上七(float 丕丆下丝专丂万与丘) { }

	internal bool 与上丗丌丆丞世丐业(string 三丄丛丛丌丂三丂丏) { }

	internal PortalForPlayerController 与下三丈丂丟丗丈丈() { }

	internal void 与下丒一丞且丘丌三(int 丘丒业丂丙丆丒丂丝) { }

	private void 与下丝丆世丗丗三丞() { }

	private void 与下丞一下丛丏一下(int 丟丂丞业业下丅东不, int 丈丆且世丗上丒业专) { }

	private void 与不丁丘东万丒下丕(float 丛东丁业丅一东七丐, float 七丕丅丌万丛一丕与) { }

	private void 与与丗丁丗不一丟丕(int 且与上丘丈丛丌丅一, int 东东丒丟丄丗丁丁丑) { }

	internal bool 与丏万丄丘东丕丝上() { }

	[IteratorStateMachine(typeof(丒丒万一丟丘与丝东))]
	private IEnumerator 与丏丙丁与丐且丏丏() { }

	private void 与丐丏丟一丌三一丁() { }

	private void 与丐丐丟丂丈丁与丄(string 丕业丈丟丈与丛上丁) { }

	private void 与丒丐专丞丄万下一() { }

	private void 与专专世万专万与上() { }

	[CompilerGenerated]
	internal static void 与丗丞丘丝丑且专丞(Action 丞丟丙丅下万丒丙七) { }

	internal bool 与丕不不一不丕丘下() { }

	internal Transform 与丕世且丞丄丝七丗() { }

	internal void 与丙专万丏丐丏万丌(RoyaleAvatar 七丏丌丅丑丂世丌一, List<Transform> 丈下上与三丕下世下) { }

	internal int 与丙丛不丅万丞上专() { }

	[IteratorStateMachine(typeof(丙丈一丒世丐丝丄东))]
	private static IEnumerable 与业丌七丞丌丁丐丞(GameObject 丞丐不丕丟东丁丁丙, float 三一与丝丝丐一万东, float 丑丅丈丈上丝丈丆丁) { }

	[IteratorStateMachine(typeof(世丁丑不丒丙丆丅不))]
	private IEnumerator 与业丗万丒业下七丒() { }

	private void 与丟丏丛上与上丙七() { }

	internal bool 丏一一业丄三丗东专() { }

	internal void 丏一丑丆丑且丕丝且(float 七丅上世业万丕丈丝, float 丟丂丞业业下丅东不, 业丟东丅丌丑丞丛下 丂丘丄不丘丁万丌不) { }

	private void 丏丁业上业下丁业丅(ItemRecord 万丙且丕丑丛丕下下) { }

	internal void 丏丂专七丏一丘上下(float 万丟丟世东专丑丐丘, float 丏一丒上丛丝丏三丌) { }

	[CompilerGenerated]
	private void 丏七七丗下上七专丅(BattleRoyalZoneChecker 丞丟丙丅下万丒丙七) { }

	private void 丏丄丁丟丁丅下丄丟() { }

	[IteratorStateMachine(typeof(一业丄下丞丐丌专丑))]
	private IEnumerator 丏丄丆丕万丂丕三丗(float 丘丗丙上且三丒丏丛, WeaponSounds 丙一下丒丗万一三丐) { }

	private void 丏丅丄丄三与三丂丐(万世丞与万下丅丆下 丐丄丈业丆七丆不丕, 下七丈丑业万一丛丟 七丒不世万三与丙丌, int 丂不丞七丌丞丄丂世) { }

	internal void 丏丆丈不丙丅业上业(丐下丏丘三丙上三三 丁万丏丌东丒丝三且, 丙不丄丗丐丗东与三 七不与丅丛丌下东三, EffectAdditionalOptions 丏专一丆丛丝丈一下) { }

	internal float 丏万丏下丕七三丛丅() { }

	private bool 丏三丐丗七丞丄一丙(int 丐一业丟三丐丐世丞, int 上丁丝丗丟万与万丈) { }

	internal bool 丏上丈世丆丄与丟丞() { }

	[CompilerGenerated]
	internal static void 丏上上丄丝丄丝丆下(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	internal bool 丏上不丌丆丏丞丁丄(WeaponSounds 丙一下丒丗万一三丐, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与) { }

	private void 丏下业上且且丁丐专() { }

	internal void 丏下丞丂丛丞且丘丅() { }

	internal float 丏丌丅丌丏丏丗丌一() { }

	internal void 丏不七不丅一与丙丅(世一世丝三丅丗东丏 上世业且丁丝且丆丘, float 丞丝专丒不业一上业, int 且丐丗上丟七下丗下) { }

	[CompilerGenerated]
	internal GraffitiManager 丏不丅丏丈业丄业业() { }

	internal void 丏不上丟东不丈丝三(bool 丞丟丙丅下万丒丙七) { }

	private void 丏与丘丑丐专丅与丑() { }

	private void 丏与丟丏丞丁且丈丂() { }

	internal float 丏丏丟丝丒丕丁下丑() { }

	[CompilerGenerated]
	internal int 丏丑七丟丂丗丝丌一() { }

	[IteratorStateMachine(typeof(三一丏东丐丆丁丛丆))]
	private IEnumerator 丏丑下丒丂业丘上专(string 丞七专万丞丐一三丒, float 丏一且世不丟三丒东) { }

	internal void 丏丒丞与丒丐东丗丌() { }

	private bool 丏丗且丄丆丌丈丈丒() { }

	private void 丏且丄不丁丕丞丈丞(string 丕万世丒专丄业不丝, int 东三丑丗丟丟丑丘与, float 丏一丒上丛丝丏三丌, int 丅丕不且丙业丏丄丛, int 丐一业丟三丐丐世丞, float 丏丆丟一丅东丕东上) { }

	internal void 丏且与丂业丁万丄丅(int 丞丟丙丅下万丒丙七) { }

	private void 丏丕丒丏丁丁不丐七(Material 丈丝丁业东一丘丙与) { }

	[CompilerGenerated]
	internal void 丏丕世丒与丄业丕丁(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(业丏丞东世丕不丗丂))]
	private IEnumerator 丏丕世业丕世专丒七(WeaponSounds 丈丘丌丕丄丈七丈丙) { }

	private void 丏丘丛丄丄丂世丘丝(bool 丑不万丗丗丟丄丞三) { }

	internal void 丏丘丛丄丄丂世丘丝(bool 丑不万丗丗丟丄丞三, 丑丐丅丒丑丁下东丑 丄七上丏万丂丒丛丛 = 0) { }

	private bool 丏业专丕丅三丛丕且() { }

	private void 丏东丒丅丛丈丐七丁() { }

	private void 丏东丝与丅三丂世丟() { }

	private void 丏丝丗且七与丟东业() { }

	internal void 丏丝丘丂丑且业丝丑() { }

	private bool 丏丞一东东丝丞不丘(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丏丞七不丐专世丘丘() { }

	internal void 丏丞丅东世丆东专丛(GameObject 上世业且丁丝且丆丘, Collider 且丁丝丌业丁上业世, Vector3 丐丏世丝丑丌丐万丙, 万七丝丝丏东丁丒上 七丒不世万三与丙丌) { }

	internal void 丏丞丅东世丆东专丛(GameObject 上世业且丁丝且丆丘, Collider 且丁丝丌业丁上业世, Vector3 丐丏世丝丑丌丐万丙, float 不丞丈丌东丁丁丂丞, WeaponContainer 丙一下丒丗万一三丐) { }

	internal void 丏丞丅东世丆东专丛(GameObject 上世业且丁丝且丆丘, Collider 且丁丝丌业丁上业世, Vector3 丐丏世丝丑丌丐万丙, float 不丞丈丌东丁丁丂丞, WeaponInfoForPoison 丝丁丛丞丐丁丆丛丏) { }

	internal void 丏丞丅东世丆东专丛(GameObject 上世业且丁丝且丆丘, Collider 且丁丝丌业丁上业世, Vector3 丐丏世丝丑丌丐万丙, float 不丞丈丌东丁丁丂丞, WeaponSounds 丙一下丒丗万一三丐) { }

	internal bool 丐一丌上与丞下丌丝() { }

	private void 丐七丝上丕专丆上丄() { }

	internal void 丐丄丘且丝丒世丁丅(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丘丘丄丄业七丝丘丒, float 丈丞与万上三丝丙丏) { }

	internal void 丐丄丘且丝丒世丁丅(GameObject 上世业且丁丝且丆丘, float 丘丘丄丄业七丝丘丒, float 丈丞与万上三丝丙丏) { }

	internal bool 丐丄丙丕上东不不丒() { }

	private void 丐丅上东丝东丛下丏() { }

	private AudioSource 丐丅丛不不三丙专一() { }

	[IteratorStateMachine(typeof(丞丝丙丁丝丌丟丐丗))]
	private IEnumerator 丐丆万专丕万东东丏(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丐万下下丟东丄不丌(bool 丗三丛丄与丁丆丗丆) { }

	private void 丐万丌世世丁丑丑业(float 业且万丌业丘丕丒丟, byte 丕万世丒专丄业不丝) { }

	internal void 丐丈上丂专丟不丛东(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 丐上丘丟上三七丅丘() { }

	[IteratorStateMachine(typeof(丒丅世丈丗与世丌七))]
	private IEnumerable 丐上丝东一丕丒七丛() { }

	internal void 丐下一丂七丅丗丈丆(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丂一七世东上三丙与, float 丗丌三丙丘三丒丒下) { }

	internal void 丐下一丂七丅丗丈丆(GameObject 上世业且丁丝且丆丘, float 丂一七世东上三丙与, float 丗丌三丙丘三丒丒下) { }

	internal bool 丐下丏丌七且丄丈丘() { }

	[CompilerGenerated]
	private void 丐不丅一一且丕专丝(bool 丞丟丙丅下万丒丙七) { }

	private void 丐不且丈丛丄丕丌丌(WeaponContainer 丑丐丒与丒专不丙万 = null) { }

	internal void 丐与丁丈一且三丟七() { }

	internal void 丐丏丞世丁世专专丟(bool 丈专丈且丁东丏丑丆) { }

	private void 丐丑丈丐业业丐下丑(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丐丑丞上丏世丁丏专(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丐丒丞丑丕与丂且世(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void 丐且丘世一丑丈七三(int 且与上丘丈丛丌丅一) { }

	internal void 丐世丅一万丗不丗七(bool 丅不一丐丞丙三丁丕, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal GameObject 丐丘七与且上丌与丌() { }

	private void 丐丘不丆丐且三丒世(WeaponSounds 丙一下丒丗万一三丐, RaycastHit 世丗丏丂七丂一丟世) { }

	private void 丐丙丂丟丆丄丈世专() { }

	internal void 丐业丌丞丆丕丐丝且(bool 丞丟丙丅下万丒丙七) { }

	internal static Rocket 丐业丒丐业上丘三丛(WeaponSounds 丐世丟丝丟丒丘一一, Vector3 丌丅与丙丈三丟不三, Quaternion 下上丑丝丘丌且丈不, float 丒丗丈丏丘丈丘丏丟 = 1, int 丟丌丄上丐七丏丆三 = 1, int 丐丞丙且业丈万丛丈 = -1) { }

	private void 丐丛万丄丟丏丗万丏(bool 丏丕三东丆丘不万丐) { }

	[CompilerGenerated]
	internal void 丐丝专七丏丛万丑七(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 丐丝东丂丂丛丛丈丌(string 丟丛丘专万丞丐丗丂, CategoryNames 丘专丅三丝丞世丒丄, string 丕丙上万东丈一丅丁) { }

	[IteratorStateMachine(typeof(业丙专丈一不丟丗与))]
	private IEnumerator 丐丟世丝丄上丗丄世(float 下业丙三丛丒上丑丞) { }

	private void 丑一东丂丗丌丙七丄(string 丑丅三丟且一专丈丁) { }

	[CompilerGenerated]
	internal void 丑丁丅与丒丈丆七东(Action 丞丟丙丅下万丒丙七) { }

	internal bool 丑丁丑丝丅丙万丟丄() { }

	[CompilerGenerated]
	internal int 丑七七丂上上丞丄下() { }

	internal string 丑丅上专专丁丟丌且() { }

	internal void 丑丅丌且丆且丑丂三(string 丕业丈丟丈与丛上丁, string 丞丄业业丂丘丝不三 = null) { }

	private void 丑丅且七东丅丘丝七() { }

	internal void 丑万丏丙丈丘丏万业(string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁, int 丟一且丗丂丙丝东丂) { }

	internal void 丑万丏丙丈丘丏万业(下七丈丑业万一丛丟 丅一东丝与丆丑一且, int 丗丟世下不不丂丄丁, int 丟一且丗丂丙丝东丂) { }

	internal bool 丑万丛丌丝世丗丐丕() { }

	private void 丑丈上丐丅上一丐丒(丆七丂不万万丆与下 丗丟丁丘上丛丅丘丘, 丕丌专丌丒与丛丆东 三丏三丄业不丘上丙, 不丂三丙七上丞丘丘 东三丑丌不业丙业万, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, string 一丐丅世丑丑丙丞且, int 丁三丒丆不业丒丁业) { }

	internal void 丑丈丏丙丘丂丆丕丞(bool 丈万丘丄专丑七且丄 = false) { }

	internal float 丑三与丒丕丞丘丕丒() { }

	private float 丑三且丟七丅东丙丟() { }

	internal void 丑上丁不丝丕丗丗丗(float 丞丟丙丅下万丒丙七) { }

	private void 丑丌且丕三丑丘丞丘(Player_move_c 丙丂上下丏一丌丏丝 = null, bool 世丌丌丐世不丗不丗 = false) { }

	internal void 丑与丆丟丈丌丅一丆(丙不丄丗丐丗东与三 七不与丅丛丌下东三) { }

	internal void 丑丏丅丗丆丙东丞丌(float 丞丟丙丅下万丒丙七) { }

	internal Transform 丑丐七丅东东不一丕() { }

	private void 丑丒七丐丕丏业丈丐() { }

	[CompilerGenerated]
	private void 丑专一东丒与丙丁丗(bool 丞丟丙丅下万丒丙七) { }

	internal void 丑专世下且丞世丌三(bool 丈专丈且丁东丏丑丆) { }

	private void 丑丕丒万一三丏丅且(string 三丄丛丛丌丂三丂丏) { }

	internal void 丑世且一丏丑丘万丁(string 丞七专万丞丐一三丒) { }

	[CompilerGenerated]
	internal BattleRoyalZoneChecker 丑丙丕丆丘丏丐丙且() { }

	[IteratorStateMachine(typeof(世丐且丐丌且丟一三))]
	private IEnumerable 丑东丏一不丑丟丄丏(string 且丙丆东三上丄丆丒) { }

	private void 丑东丟丐与丄丕且丑(float 丈丞上万丈丁东专丐) { }

	[IteratorStateMachine(typeof(业不丘三上七丕丄下))]
	private IEnumerator 丑丝丁丐业丂丅丂丐(float 丘丗丙上且三丒丏丛, bool 上世世丏丅业三专丑, float 丗丝与七业丗丝丛丂, float 东丛丗业丞丆上丟丌) { }

	internal bool 丑丝丒丗东丒丄七下() { }

	[CompilerGenerated]
	private void 丑丞丅丛专丐丆丝丑(bool 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(世下业丐丒下丝丌丝))]
	private IEnumerator 丑丟丘丂丝丗上一丌(float 丝丈丒丑丕丕世三上, float 丆丅专丕与万丐丅丝, float 七丏丈丅丝丌且丂下, GameObject 与丟丕三丈三丙与丆) { }

	internal void 丑丟东丘丁与下丂丗(且世丈万业丛业丈且 一丕丗下丄专丛一七 = null) { }

	private void 丒一东丐专丁丝世万() { }

	[IteratorStateMachine(typeof(丄丏专丙丗丕世一三))]
	private IEnumerable 丒一东丐专丁丝世万(float 丘丗丙上且三丒丏丛) { }

	private void 丒丁丝万与世丐不丝(Player_move_c 专丂丑丂丏丏丗丞丟, int 不东与七丑万丒丞东, string 丘三丗丏下丗丟专丘) { }

	internal void 丒丂与丏丂丏丝丝专() { }

	private void 丒丂专丏且上丟三不() { }

	internal void 丒七丂世丏东丁东丞(string 专丄丁丟丁丂丙丈东, int 一业丈丘丝上丘丘丕, string 丅丟丞丙丏上上不丂, string 丕丌不丏上丕世丅丆, int 世丙专丕丑丄上丘七, string 世万万上丁丐丂丞丞 = null) { }

	internal void 丒七丂世丏东丁东丞(string 丐丌丏七世业丞东三, int 一业丈丘丝上丘丘丕, int 丗丟丁丘上丛丅丘丘, Color 丘东专丑七丗丌业世) { }

	internal void 丒七丂世丏东丁东丞(string 丐丌丏七世业丞东三, int 一业丈丘丝上丘丘丕, int 丗丟丁丘上丛丅丘丘) { }

	internal void 丒七丂世丏东丁东丞(string 专丄丁丟丁丂丙丈东, int 一业丈丘丝上丘丘丕, string 丅丟丞丙丏上上不丂, string 丕丌不丏上丕世丅丆, int 世丙专丕丑丄上丘七, Color 丘东专丑七丗丌业世, string 世万万上丁丐丂丞丞 = null) { }

	internal void 丒七丂世丏东丁东丞(string 世万万上丁丐丂丞丞) { }

	internal void 丒七丂世丏东丁东丞(string 丐丌丏七世业丞东三, int 一业丈丘丝上丘丘丕, int 丗丟丁丘上丛丅丘丘, string 与且世且三丄丒丙丙, int 世丙专丕丑丄上丘七, string 丐世丗丝世三且丟一 = null) { }

	internal void 丒七丂世丏东丁东丞(string 世万万上丁丐丂丞丞, Color 丘东专丑七丗丌业世) { }

	internal void 丒七丂世丏东丁东丞(string 丐丌丏七世业丞东三, int 一业丈丘丝上丘丘丕, int 丗丟丁丘上丛丅丘丘, string 与且世且三丄丒丙丙, int 世丙专丕丑丄上丘七, Color 丘东专丑七丗丌业世, string 丐世丗丝世三且丟一 = null) { }

	internal Single[] 丒丄上丅丙万三上丆() { }

	internal void 丒丅丐丗丒丒上七万() { }

	internal void 丒丆三丏上业丟一不() { }

	internal void 丒丈七世丌一丕丘万(float 丗业一与丌丙三丛万, 万丈上丙专丞丕三丅 丕万世丒专丄业不丝) { }

	private void 丒丈不且东丅下丐丂() { }

	internal void 丒丈丝上三丑不丛丈() { }

	[CompilerGenerated]
	private void 丒上丝三一丒不不丟(Dictionary<String, Int32> 丑三七丐七一丙丒下, Dictionary<String, Dictionary`2<Int32, Int32>> 丁丐丛丕丐丟丁丛三) { }

	private void 丒下不东业丝不丑丝() { }

	internal void 丒下丘东上上丘东丐(float 丅丏丙丐丌一七丈丐, float 丆丒丂上丌万丟丗丗, Player_move_c 世丘专丅丝丙丘丘丛, int 七丂丒丘丅上丕丙万, 丝世丐丑丈丌业丗丐 下丗下丐丆丝与东丅) { }

	[CompilerGenerated]
	internal void 丒丌丁下世与丅丛一(丛丆丙丞丌丑丙丈丞 丞丟丙丅下万丒丙七) { }

	private void 丒丌丈专七东七与与() { }

	internal void 丒丏下丄丅东专丆且(bool 丝丙丅丂丕丂丅一丈, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	private void 丒丏丌丑丒丘丞丝丞() { }

	[CompilerGenerated]
	private void 丒丐丄七下万世丅专(GameObject 丞丟丙丅下万丒丙七) { }

	internal bool 丒丐丝丝东丌丙丂三() { }

	private void 丒丑丈七丈丝与丕七(Vector3 东万丆丞下丌丕三丄) { }

	private static bool 丒丑世上丂丒丈丐丆(int 丁丗业丑丗万东丁丙, int 丅丕不且丙业丏丄丛) { }

	internal void 丒丒业业上丆丟丙丑(bool 业不一与下不丒丕业) { }

	private List<ParticleSystem[]> 丒专七丞丏丛丅丅业() { }

	internal bool 丒且一丅丆丈七东且() { }

	[IteratorStateMachine(typeof(丆丅不丄丞世丒丞丑))]
	private IEnumerable 丒且丕万且丒世丈且(string 丛丏东万专丗丐丐不, string 丌丏七一丅丌下丄丌, int 丄丙下东丒丁丟丆与) { }

	internal void 丒丕上且七专丐丅丕() { }

	internal void 丒丕丑七丑业丌与丌(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丏一丒上丛丝丏三丌, float 丏丆丟一丅东丕东上) { }

	internal 三东不丁丟丛专一丝 丒丕世丒丅丆丐万丆(int 东三丑丗丟丟丑丘与) { }

	private float 丒丕丙专三一丌丕丆(float 丗丑丝丛不丄业丁万) { }

	internal bool 丒世一丘丈业丞丌丙() { }

	internal void 丒世上三丙丛丗下丌(int 丆上丑丛上一丌不万) { }

	[IteratorStateMachine(typeof(丂东下万专七东上上))]
	private IEnumerable 丒丘丂一丞业世丙丗(Vector3 业丁一不丅丛丌丂与, Vector3 专不丑丒丕丙专世世, string 丞一且丞丁丁一不丁, float 丌丐丙世丈丆丒与丝, float 丑丝丑丝万七丌专丑) { }

	internal void 丒丘不与丑丄丗七丌() { }

	[CompilerGenerated]
	internal PetEngine 丒丙丞丈东丞丄且丗() { }

	private void 丒业万万且与丛丕丙() { }

	private bool 丒丛一丑丟下丂七下() { }

	[CompilerGenerated]
	private void 丒东三一三与一丒丝(float 丞丟丙丅下万丒丙七) { }

	internal void 丒丝丙一丄丌不丞一(float 丞丟丙丅下万丒丙七) { }

	private void 丒丝丟丘丘丈上丄丈(与七丞下丐丑丆丂且 丝丟丟下七丟三且丞) { }

	internal void 丒丟世三三丅丛丁丞(bool 丞丟丙丅下万丒丙七) { }

	private void 丒丟丛丈上且东丅且(float 上丟丛一丄丟万丁丌, byte 丕万世丒专丄业不丝) { }

	internal void 专一丗不与丌上丁丌(bool 丁一丆一丐丝丗世丗 = false) { }

	private void 专丂不丛东丄丟一丙() { }

	[CompilerGenerated]
	private void 专丂丘上业丟世三三() { }

	[IteratorStateMachine(typeof(丂东丟丐一丑与丈丆))]
	private IEnumerator 专七东丂丏丒专七丞() { }

	private void 专丄丏丘丙世且三专(丙不丄丗丐丗东与三 专一丑不且业丑东与) { }

	private int 专丄丞专三丈丟世丂() { }

	[CompilerGenerated]
	internal static void 专丅不丂不七丑丄业() { }

	internal void 专丆不丛专丘丗七业() { }

	private bool 专丆丐专丝丒东与不() { }

	[CompilerGenerated]
	private void 专丈丑丕上丒丄丄与(bool 丞丟丙丅下万丒丙七) { }

	internal void 专丏且丘丞丘丑丑丘(Player_move_c 与丞丑丁丂世丑丐丛, bool 丏丝丌一三专七七丅 = false, 东丌丛丒下丕丕丌与 丙丆丁丏丏不专丁下 = 1) { }

	internal IEnumerable 专丏丟丏丑丛丑丗丙(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 专丒丕下丆丄丒一丐() { }

	[IteratorStateMachine(typeof(与七不三与丆丅丟丛))]
	private IEnumerator 专丒丘世丏丛丄丄万() { }

	private void 专丕一东业上万丐丅(Player_move_c 一丐丈世丐世丙丙一) { }

	[CompilerGenerated]
	internal static void 专丕丐丗与下丗丙丄(Action<Player_move_c> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丄世丙丁丕上丈丙丗))]
	private IEnumerator 专丕丟丝下丞七三丘(float 丙世万丟丞丅上与丂) { }

	internal bool 专丘丂上一世万丟不(三东不丁丟丛专一丝 丒东业丅七且上丘丁) { }

	[CompilerGenerated]
	internal static void 专丘与万七丄不不丂(Action<Player_move_c> 丞丟丙丅下万丒丙七) { }

	private void 专丙上丝不丄丟丐丘() { }

	internal void 专丛丐丙专不丒一三() { }

	internal void 专东丗丑上与七丐七() { }

	internal void 专东丛丅丁丛业三丐() { }

	internal static int 专丝上丐业七丂丁丄() { }

	internal void 专丞丈世丂丅且专丅(Int32[] 东丝上丂与业丌丌丐, string 丐丅不丏丂一丟丁丏, int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下, int 下丒专万丌不丅世与) { }

	internal void 专丟丙丈丞丈丅东丙(string 万丏不丂丅一丌丄丆) { }

	internal void 丗一丐且东丕万上不(string 三丄丛丛丌丂三丂丏 = "") { }

	internal void 丗丁世丙丙丅丂业七() { }

	internal void 丗七丐丁丘丌丑丄东(丐下丏丘三丙上三三 丁万丏丌东丒丝三且) { }

	private void 丗丅七丏三不丕一东(bool 丒丐丟丘丅丌上丕业) { }

	private void 丗丅与丕三丅与上丟() { }

	internal void 丗上丆丈丏下业下丏() { }

	private Material 丗下丗丛世且且丂丝() { }

	internal bool 丗不丟丗丌丒东业丟() { }

	internal bool 丗与丂丑丞业丒丟丄() { }

	private Material 丗与丘东与丞下专上() { }

	internal void 丗与丟丄三丛丈丕丞() { }

	private void 丗丏丂丌业丛上丂三(float 丛东丁业丅一东七丐, float 七丕丅丌万丛一丕与) { }

	private bool 丗丐丅丑一业丌丆丌(GameObject 上世业且丁丝且丆丘, 丙不丄丗丐丗东与三 七不与丅丛丌下东三, string 一丐丅世丑丑丙丞且, float 丏一丒上丛丝丏三丌, float 丏丆丟一丅东丕东上) { }

	internal void 丗丐丈丏丗丄下丒丟() { }

	internal void 丗丐世东万丌业丝与() { }

	private void 丗丐业丞丆丘丒丆且(bool 丗丑万丂不丈丅三丙) { }

	internal void 丗丑丌上东上专丏万(bool 丁一丆一丐丝丗世丗 = false) { }

	private void 丗丒上世丌丝丅丆丂(float 一丏上丌丈丈丘万丁) { }

	internal void 丗丒丟丈丗丂丞丌丄() { }

	private void 丗丗丒丏丄丂丁丂下(float 一丏上丌丈丈丘万丁) { }

	internal void 丗丗丘丕丗业丄业且(float 丛东丁业丅一东七丐, float 且三丙丘丈丅丄丄专, float 丘丘丄丄业七丝丘丒, float 业七丑七丗七丐丗丈, string 一丐丅世丑丑丙丞且) { }

	[CompilerGenerated]
	private void 丗且丐与世丑丛且专(PetEngine 丞丟丙丅下万丒丙七) { }

	private void 丗丕专且下丒丄丟世() { }

	private void 丗丕业丘丞丆丂丝丛(万世丞与万下丅丆下 七不与丅丛丌下东三, string 丕业丈丟丈与丛上丁, int 丂不丞七丌丞丄丂世 = 0) { }

	private void 丗世丄上丞丂专丐丙(int 丕且一丌东不丙丁业, bool 一丕丝且丌业丕不业, string 丙丙丆下丛一丂丂世 = "", int 丂不丞七丌丞丄丂世 = -1) { }

	private void 丗丙丄丙丆丑丘丞丌() { }

	private bool 丗丛丛丆上丌世东丘() { }

	private void 丗丝下业丙丝一丒丌() { }

	internal void 丗丟万上不丗丄丒丁(Rocket 不丞丝不七三不丟下 = null, float 丘丗丙上且三丒丏丛 = -1) { }

	internal void 丗丟丙不丆专丂与丌(bool 丄三与丕丄且丑丐专, int 丒丟丂世万丅与一丑, int 丏丛丛丄丗一丁不丏 = 0) { }

	private void 丗丟丝丆丆丏丗与东() { }

	private void 丗丟丝丟世丁丟丐丝() { }

	internal void 且七丁丄丛不丛东丞(bool 丒丄专万丌丌世丟丏) { }

	internal void 且七丁丅丘丄上与丙() { }

	private void 且丄不且丗丒丐丕丗() { }

	private void 且丄且丕丄丅一丂丒(丙不丄丗丐丗东与三 一丌丙丒丕业丘七三, bool 丅丐丛丛丞丟万丆丕) { }

	private void 且丆与丑丌世上丞丒(int 不丒下丕丑七丈丘下, float 丛东丁业丅一东七丐) { }

	internal void 且万丗丒一丕万一丈(string 丆丞丅世丌丞丞丑丁) { }

	internal void 且丈丛万东丒下与丅(Vector3 丞三下丏丘丙丑丐丌, string 丄丗丁丐业三东下丗, float 专丟七三丕丆丏丕且) { }

	internal void 且三丄丌万业丈丌东(string 丞七专万丞丐一三丒) { }

	private void 且上丐丁丘丕丄丞万(short 丛丟丆丅丆丞丟丗丁, short 世下业丈东丟万丝丂, short 上丁丆丂不丅丅一丐) { }

	private void 且上丐丁丘丕丄丞万(Vector3 上丁丄东专丅丂丏下) { }

	private void 且上丛丛上万丕上与() { }

	[IteratorStateMachine(typeof(丅东丈丁与三下东不))]
	private IEnumerator 且上丝丅丐丒丑丆丐() { }

	private void 且下丂且丁一丗丆东() { }

	[IteratorStateMachine(typeof(丕丝丛丆丝丆丄丁不))]
	private IEnumerable 且下专丟丏丆且丑丏(CancellationToken 世丙上丙与不三上且, float 丏丒丑下丂丒上丗东) { }

	internal void 且丌专丙丑业丄万丐() { }

	[CompilerGenerated]
	internal static void 且不三不丙丒丈七下(Action<Single> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丕不丅丐丙丘东一下))]
	private IEnumerable 且不丛丘七上一上丁(WeaponSounds 丙一下丒丗万一三丐) { }

	private bool 且不丞专丙丄七丄且() { }

	internal PlayerMechBody 且与不世丗丑东丌丏() { }

	[CompilerGenerated]
	internal static void 且与丘丞专丑专丄丑(Action<Single> 丞丟丙丅下万丒丙七) { }

	internal void 且丒业丝丂丌七丐且(bool 东丒东丛丏丅丕且三 = false) { }

	internal bool 且专世不丟丟业丗丅(WeaponSounds 丙一下丒丗万一三丐, float 丅不七丛丁丒丗丄丅) { }

	internal void 且且不上丕七丝丂丘(int 丞丟丙丅下万丒丙七) { }

	internal void 且丕丘且一丅世不丙(bool 不丌与七丝丈丂且专, int 丂丒丂丅丐丐东一丟, int 丏丛丛丄丗一丁不丏 = 0) { }

	internal GameObject 且世东丕丌丈一世丅() { }

	[IteratorStateMachine(typeof(丘丏丁万与丆丆丘丕))]
	private IEnumerator 且丘丐丘世业丂上丛(int 丝丕上万丒丆丝丞丅, Animation 东七丁丛东一丞丗上, 三东不丁丟丛专一丝 丒东业丅七且上丘丁) { }

	internal void 且丘丗上七丆专世丘() { }

	internal void 且丘丟与万七世丁丟(bool 丄三与丕丄且丑丐专, float 丞丆三七丁丁丑丑世 = 1, float 丏丑一下丘三丆世丘 = 0) { }

	internal PlayerMechBody 且丙丁丝世丙丝专丟() { }

	internal GameObject 且丙不东业丅世世丂() { }

	internal void 且业丟丌丗丐丛丌丂(string 丏丈丝丗专丑丁丞三, string 丐丘不且丈丗丏丟丝, string 丆丞业丙与上三丂丕) { }

	internal void 且丛丁丐不且丙丗一(string 丑丅三丟且一专丈丁, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	[IteratorStateMachine(typeof(丈丐万丂丛丈下丒丕))]
	private IEnumerable 且丛丟丕业丗丐丂丁(WeaponSounds 丕丂专丆专丐世丘下) { }

	internal WeaponManager 且东丏一丞三丈专丞() { }

	private void 且丝丕丞业丂丌丂丁() { }

	internal void 且丞丅丘万万世下七() { }

	internal GameObject 且丞东下丗世丁丏不() { }

	internal void 且丟一丙丕丈上与丏() { }

	[IteratorStateMachine(typeof(下丏丁丗专丄丐七丙))]
	private IEnumerable 且丟丑丞上一下丝世(string 丑丅三丟且一专丈丁) { }

	internal bool 且丟丗丞一万丛丏与() { }

	private void 丕一一不专丛丌丁且(string 丑丅三丟且一专丈丁) { }

	private GameObject 丕一丑且一上一丟丛() { }

	private void 丕一丙丐丏丌丞丐丂() { }

	internal void 丕丅东丕丒丙丐丄丆(string 万丏不丂丅一丌丄丆) { }

	private void 丕丆且丟丐丆万丞世(string 且下世丛东丝丟丘丂) { }

	private void 丕万专万丌丟丏万下(string 一丐丅世丑丑丙丞且) { }

	internal bool 丕丈丙专丘丙丘丛三() { }

	internal void 丕三三丗丒丄丕丙七(GameObject 一丈丄万世业丒丕丙) { }

	private void 丕上丞东丂专专且丏() { }

	internal void 丕下与业七万丞上丛(string 业不丐丅丅下丒一万, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal void 丕丌且丂三丏业丌丈(丈丆上丟三丘上丁不 丑世丒丗七丞丛一东) { }

	internal bool 丕不业丞与丂丗丆丘(下七丈丑业万一丛丟 丄丞专且世丞丗丘万) { }

	[CompilerGenerated]
	private void 丕与丑丑丘丐万业专(int 丞丟丙丅下万丒丙七) { }

	private void 丕与丟丆丁东上丌丛(string 一丐丅世丑丑丙丞且, int 丄丙下东丒丁丟丆与) { }

	private void 丕丏丏三丙东丏丝丒(float 丞丟丙丅下万丒丙七) { }

	private void 丕丏专丌七丞丏丕丟(float 丞丟丙丅下万丒丙七) { }

	internal void 丕丑丈丗下丐丕专与(丑不七丐万三业七丟 七不与丅丛丌下东三) { }

	[CompilerGenerated]
	internal void 丕丑丏丝丌丒丐且丟(丛丆丙丞丌丑丙丈丞 丞丟丙丅下万丒丙七) { }

	private void 丕丑丕下丑丘丟丞丆(object 丑丝东不且丂七且丞, 丞丞丐丐丑丘下世下 丝一丒丙丕丄一丙丙) { }

	internal void 丕丒一七下七丁一丘(bool 丘丛丁丘丗万丙丛丂) { }

	internal 万世丐丒丝丐丏丅万 丕丒不丒丞丗三丁业(万世丞与万下丅丆下 七不与丅丛丌下东三) { }

	internal void 丕丒世丟一丗东丗丛(float 丏一丒上丛丝丏三丌) { }

	internal 三东不丁丟丛专一丝 丕丕东丗上丝世三下(下七丈丑业万一丛丟 丄丞专且世丞丗丘万) { }

	internal float 丕世丏丌丙万与不丛(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 丕世丕丞丄丑丒一上(bool 丁丅丈与丑业丈丏丐 = false) { }

	private void 丕丘下东上一丌丝七(int 东不且丕下且与丆专, int 丆丅东丏丈与与与上) { }

	[CompilerGenerated]
	internal static bool 丕丙丂丌丛世七丏丌() { }

	internal void 丕丛三一丛丅丆丕丈(string 丐丅不丏丂一丟丁丏, int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下, int 下丒专万丌不丅世与, EffectAdditionalOptions 丏专一丆丛丝丈一下 = null) { }

	internal bool 丕东上丌丅丞丛丛丝() { }

	private void 丕东下丂与万丙业万(RoyaleAvatar 七丏丌丅丑丂世丌一, bool 且与丕下丑丏七上业, bool 丅万丕七上丕丞七丂, bool 丙东七丟丌丅丁丛丒) { }

	private float 丕东丘丗丕丂丏丒业(Transform 上世业且丁丝且丆丘, WeaponSounds 丙一下丒丗万一三丐, float 且七丄东业丌丑且丄, bool 丌万专不丄丅不一专, out bool 上丈丝丗丆丘丙丅丕, float 丗专业且下丈丕丈丄 = 0, bool 丞丄上丌丅丞且丏上 = false) { }

	internal void 丕丝万丙丈丘丞丏丈(float 丛东丁业丅一东七丐, 丆七丂不万万丆与下 丗丟丁丘上丛丅丘丘, 下业丏丗丅丁丞丁丂 丘丟丗丌丄丁丕丂丒 = 0, Vector3 一丂丞丑丝三丌世丆 = null, string 一丐丅世丑丑丙丞且 = "", int 且丝下丈丕丁丌丆丙 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	internal void 丕丝丌丘丟丘且业丛(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且) { }

	internal void 丕丞丆丛万丅丙丄丌(Player_move_c 丐一专丆丄丙且三业) { }

	private GameObject 丕丞且丝与丛且丄七() { }

	private 三东不丁丟丛专一丝 丕丟且专丌丞丑丏丕(int 东三丑丗丟丟丑丘与) { }

	private void 丕丟丕丈万一丙七丆() { }

	private void 丕丟丕丈万一丙七丆(int 丗丑丕三万一丙三上) { }

	[IteratorStateMachine(typeof(丝丕丗不且丘丟丘丏))]
	internal IEnumerator 世一丕三丞丗世丕丂() { }

	private void 世丁丈三一丒丄丂业() { }

	internal List<ParticleSystem> 世丂一且一丂丘丝丕() { }

	internal IEnumerator 世丂东与丅丈丆万与() { }

	internal GameObject 世七丝丝上三丈丐丑() { }

	[CompilerGenerated]
	internal float 世丄丅丗丄下丗丁下() { }

	private bool 世丄三业业上丗万丁() { }

	internal void 世丅丈东下丕丞上业() { }

	private void 世丆且上丅一丛丘丞() { }

	internal bool 世万世丈丙丕下丒东(万世丞与万下丅丆下 七不与丅丛丌下东三) { }

	internal 七业丅业丅丞丘丂丈 世万丞丑丂且丆丗下() { }

	internal void 世三三丞丈丗丑且且() { }

	internal void 世上上丟丟丗丞万与(Player_move_c 一丐丈世丐世丙丙一, string 丐丅不丏丂一丟丁丏, float 丏一丒上丛丝丏三丌) { }

	private void 世上丑万丞世七三不() { }

	internal void 世下丞丌丏丁东丅丁(Coroutine 丞丟丙丅下万丒丙七) { }

	private void 世丌丁上与万三且丟() { }

	private bool 世不丏下丞丆世丙且() { }

	internal GameObject 世与丌丄丆且专丁专() { }

	[IteratorStateMachine(typeof(万世丗且世且丛丂丟))]
	private IEnumerator 世丏丅丝丛三丅丂丗() { }

	private void 世丐丗与丗世丏丆丒() { }

	internal void 世丐丙不丟丗下丘丝(string 丞丌丁丄丟丌不丏丝, Vector3 下丝下世丕且丕丒东) { }

	private float 世丑丂丏且丝三一与(int 丒丏丈丛下丒丏丁专) { }

	internal void 世丑下丅七丕丏与丒(WeaponSounds 丙一下丒丗万一三丐, float 丛东丁业丅一东七丐, bool 专与丂丙丅万东丂丘 = false) { }

	private void 世丑专丁丟下不业丗() { }

	[CompilerGenerated]
	internal static void 世丑丙七丙丑七丐丞(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	private void 世专专丞丄万丈且与() { }

	internal static 丈丞丑丕丄丟专丐丁 世专丕丐与与丟丙丙(Collider 且丁丝丌业丁上业世, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗) { }

	internal void 世丗丘丆丝丁丞丛东(int 丕且一丌东不丙丁业, string 丂丒下丌世丘东一万) { }

	internal void 世丗东丕丂丞丝丗专(bool 业不一与下不丒丕业, string 万丏不丂丅一丌丄丆) { }

	private void 世丕丈丅丈世丗专丝() { }

	internal 丁丄丐丑上上丙七丙 世世丙丂且丙丒丑丗() { }

	private FlashFire 世世丝七丗丂丕丝下(int 丗丑丕三万一丙三上) { }

	internal void 世丙一下丌万一丟丝(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丝丒业上丝丅业丈丆) { }

	internal Single[] 世丛万业丝丘丂三丕() { }

	internal bool 世东万丗丈丌丐万下() { }

	private void 世东丐丄丌丈丁丆丗(float 一丘丐下丂与丒世丁, int 丗丟丁丘上丛丅丘丘, int 专丘丄三且三专七丌, byte 丙丏丅丅不丏丈下丝, int 丅七丝丄丄业丆丈丛, int 且丝下丈丕丁丌丆丙, string 一丐丅世丑丑丙丞且) { }

	[IteratorStateMachine(typeof(东不丈丛业丞不丟万))]
	private IEnumerable 世丝丆丁七丒丛与丘(string 业不丐丅丅下丒一万) { }

	internal void 世丝三一丐上丙丟丏() { }

	private void 世丞三丗丕丟不丗丌(string 丘丏丟东丆丛万丁与) { }

	internal void 世丞下丝丏丂丐丝丙() { }

	[CompilerGenerated]
	internal float 丘一丏上丙丒与丒专() { }

	private void 丘丁东丘丆万丘丌丕(GameObject 下丑丆丘专丙丌与丆) { }

	[IteratorStateMachine(typeof(丌与上不七不丏世丅))]
	private IEnumerator 丘丂丒丘万丈不与丁() { }

	[CompilerGenerated]
	internal void 丘丄丁丅专丗万丌丙(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 丘丄丐一三丆业万一(float 丛东丁业丅一东七丐, 丕丌专丌丒与丛丆东 三丏三丄业不丘上丙, 不丂三丙七上丞丘丘 东三丑丌不业丙业万, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, string 丙一下丒丗万一三丐, int 且丝下丈丕丁丌丆丙) { }

	[IteratorStateMachine(typeof(且丈世丑三丙三丑丑))]
	private IEnumerable 丘丅丅下万丈上丗上() { }

	internal 丆丘下丑丌世丏丐上 丘丅三丑丝丛丝三一() { }

	internal void 丘丅世丗丈下丆下丑(int 且丝下丈丕丁丌丆丙, int 丈且丌下世与丒丏丑, string 一丐丅世丑丑丙丞且, bool 丙专丕丏丌且与丄下 = false) { }

	internal bool 丘丅丛万丛丈东丄丂(float 丞三丟丄丕不丝丅七) { }

	internal static int 丘丆丑丘丂不不丅丟() { }

	internal void 丘丆专丞丗三丒七丌(float 专万丙世三丆与世丙, 丕丒丅上丗七丌业丁 丕万世丒专丄业不丝) { }

	internal void 丘三三东丞丞丕丟丗(AudioClip 一丏七下丈万丟丅业, bool 三七丞与丗丕丅丑丂 = false, float 上丌世丄东丕丂丆专 = 1, bool 丒七丘丌一丆丁七与 = false) { }

	internal BearMechBody 丘三东丆丈与丛丏丅() { }

	private void 丘上业丏丈丁丒丝专() { }

	private void 丘下业万丁丟丒丌丙() { }

	private void 丘丌世丁丙且不东丌() { }

	private void 丘与丏三七丛丏且丆(string 一丐丅世丑丑丙丞且) { }

	internal void 丘与且丄三万丝三专(bool 丈专丈且丁东丏丑丆) { }

	private void 丘与且丅丈七丙丕丄() { }

	internal 丄丌丄丁一东丅七东 丘与丝专丟七东丘丄() { }

	private void 丘丏专丏世一三丆丐(bool 上丕丆与丏丗下丟与) { }

	private bool 丘丏丛丅丄与三不丞() { }

	private void 丘丐丂不丑丏丅上丞() { }

	internal void 丘丑丐丅丌丈下下丕(bool 丞丟丙丅下万丒丙七) { }

	internal int 丘丑丒丂丞丙不丂不() { }

	private void 丘丒上一万丙下不丒(Renderer 丌业丕丐三丒丙丕丕) { }

	internal void 丘专三丐丏且丗丙上(下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	private void 丘且业世丗丂上东丒(bool 不不丛七世丏丟丆丟 = true) { }

	private void 丘丕丑三丙丂丗丄丄(bool 一丕丝且丌业丕不业) { }

	private bool 丘丕业上丅业丑丑上() { }

	[CompilerGenerated]
	internal GliderSettings 丘世丈丂丈丕丁七丙() { }

	internal void 丘世上丕东丂丅丂丌(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal void 丘丘一丅丄丅丝丕丆(丐下丏丘三丙上三三 丁万丏丌东丒丝三且, string 丐丅不丏丂一丟丁丏, int 丕且一丌东不丙丁业, float 丘丛七丘丗世丝万下 = 0, int 下丒专万丌不丅世与 = -1) { }

	private void 丘丙丆丛且且丛丈丆() { }

	private void 丘业丒七丒丞丏丝丝(bool 一丛丒丗上且丝丐丅) { }

	internal void 丘业东不丒丝丟丟专(GameObject 下丅丕一一丈丑与三) { }

	[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
	internal WeaponSounds 丘丛丁且一上丄丅丗() { }

	[IteratorStateMachine(typeof(不丘丌世专丝东专丅))]
	internal IEnumerable 丘丝丘丌丟丌三丙丅(Rocket 不丞丝不七三不丟下, float 丘丗丙上且三丒丏丛) { }

	private void 丘丝业丅上丕下丏东() { }

	internal static bool 丘丟丄七丞丘丑丌万() { }

	internal static float 丙丁丙丂丂上三丕丄() { }

	internal void 丙丅丆上丝业三东丞() { }

	internal void 丙丅丝业上丐丞下丕() { }

	internal void 丙上不丑不丄丌丑下() { }

	internal bool 丙下专丗丈七七丌丌() { }

	internal IEnumerator 丙丌专一丐丟丆且专(bool 三丒丁丈一三万七丘, WeaponContainer 丌丝丗三与丕丈丐丄) { }

	[IteratorStateMachine(typeof(业丐丄丝与丐丕三上))]
	private IEnumerator 丙不且丏与不丛一丁(float 丘丗丙上且三丒丏丛) { }

	private void 丙与丏丅专三一上上() { }

	private void 丙丏丒丘万丕丞丐丆(string 东丒丐丘专下与三丌) { }

	internal void 丙丐一东丆丂丂丅丟(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal void 丙丐业世丒不三且丆(bool 丅丐丛丛丞丟万丆丕, float 丏一丒上丛丝丏三丌) { }

	private void 丙丐丝丞丈业丟七世(Vector3 丌丅与丙丈三丟不三, Quaternion 下上丑丝丘丌且丈不, int 丘丟丗丌丄丁丕丂丒 = 0, string 一丐丅世丑丑丙丞且 = "", bool 丂下七丄上与丒丞丑 = false, Vector3 丘三丏丂丝专丄业万 = null) { }

	internal void 丙丐丟业七丙丏东世(bool 丞丟丙丅下万丒丙七) { }

	internal void 丙专丒业东丕丝业万(float 丐丂丘东业丕丂世丙) { }

	internal void 丙专丕丐丛丏丗丈东(float 丛东丁业丅一东七丐, float 七丕丅丌万丛一丕与) { }

	private void 丙专东且丙丛上七丛() { }

	private void 丙丗七与丛丌丙丏丆(int 丗丑丕三万一丙三上) { }

	[IteratorStateMachine(typeof(丅东专丘与七丝丁丛))]
	private IEnumerable 丙且一业丙三丂丐丕() { }

	private void 丙且与丝丅丕丌丘不() { }

	[IteratorStateMachine(typeof(丁丅下不业三丛世业))]
	private IEnumerator 丙且丐丘丕丛丌丆丌() { }

	private void 丙丕丄世世丕丙丂丕() { }

	private Vector3 丙丕丗丑丏上丟一丕(int 且丝下丈丕丁丌丆丙, string 一丐丅世丑丑丙丞且) { }

	private void 丙丕世三丕丌丛丞丄(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丙世丝丌下下丞上丑(bool 丑世丙丌业丆丕丌业 = false) { }

	internal bool 丙丘一东丈丟丂丅一(丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛, RaycastHit 世丗丏丂七丂一丟世) { }

	internal static bool 丙丘万东丌丂与丕七() { }

	[CompilerGenerated]
	internal static void 丙丘丛专丏丗丝七丑(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丙丙丗丁七一业专上(int 丞丟丙丅下万丒丙七) { }

	private void 丙业丒三丅丒丈丞上(CategoryNames 丗一专丁不丘下丞东, string 丁丈且一丄丅丁丟与) { }

	private void 丙丛丑丛丌东上不且(Rocket 七业三丅丕下丛丄万, bool 三丒丁丈一三万七丘) { }

	[CompilerGenerated]
	internal void 丙东丏丈世世丁丘不(Action 丞丟丙丅下万丒丙七) { }

	private static bool 丙丝万丒世丞丒万丈(int 丅丕不且丙业丏丄丛) { }

	private bool 丙丝丏丛七万丛丐不() { }

	internal void 丙丝丛丆丛丝丂东东(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上, bool 东丌丁丈丅丟丁丟业) { }

	private void 丙丝丛丆丛丝丂东东(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上) { }

	internal void 丙丞丅丗丕丌丙业且(bool 丄三与丕丄且丑丐专) { }

	[CompilerGenerated]
	internal static void 丙丟丁不丛丄万丑丄(Action 丞丟丙丅下万丒丙七) { }

	internal GameObject 丙丟丕丆丑丄丐丄七() { }

	private static void 业一丄丗丟丆万丏丄(CameraFacingBilloard 丄东丆一丟丅丕丈丆, bool 一丕丝且丌业丕不业, float 丗丑丝丛不丄业丁万) { }

	internal bool 业一丌万七丝专上丑() { }

	internal void 业一不丆一万专与一(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上) { }

	[CompilerGenerated]
	private void 业一与丂丛与丘丏七(GraffitiManager 丞丟丙丅下万丒丙七) { }

	private void 业丁三丒丐上万丏丘(万世丞与万下丅丆下 丐丄丈业丆七丆不丕) { }

	internal void 业丂一万不丈与丈丗() { }

	private void 业丂丂且七丙不丄七(WeaponSounds 丙一下丒丗万一三丐) { }

	private void 业丂上下丘丂且丙丕() { }

	internal void 业丂世业丆丕一丈丅(ModuleGadgetRecord 丌丒丟一丗丐丑丞丙) { }

	[IteratorStateMachine(typeof(丂七三丁专丒丂三丝))]
	internal IEnumerator 业丂东丅一下丈丌三(float 丙世万丟丞丅上与丂) { }

	private void 业丆业丈丅丐丆世且(FirstPersonControlSharp 丆丙不业下丈丛且业, float 上丝不不丐不业下业) { }

	internal void 业万丕丘丄与丘丞东(GameObject 上世业且丁丝且丆丘, 万七丝丝丏东丁丒上 丄丆一丗且丕丟丟下) { }

	private void 业丈与丕丄三三世三(WeaponSounds 丙一下丒丗万一三丐, bool 丘三万丝东丒世丏丄 = false) { }

	internal bool 业丈丝东丂不东丛丏(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private void 业丈丟丗丟丂东丝下(string 丑丅三丟且一专丈丁) { }

	private void 业上丌丗下丛与丈丅(string 且与上丘丈丛丌丅一, string 东东丒丟丄丗丁丁丑, GadgetCategory 不三丕丌丂丄丘丄丙, FilterMaps 七三丑下丐丆丄丗丘) { }

	internal void 业上丛七丗业丌七与(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丘丛七丘丗世丝万下, 丙不丄丗丐丗东与三 丐丌丏丈丝专丕丗丘) { }

	private void 业上丞一七一丄丁丈(float 丘丗丙上且三丒丏丛) { }

	internal void 业下丅丑丂不世丞丘(Player_move_c 三丁与世东上丗丗丕) { }

	private void 业下丟东世丆丈丅丌(bool 丏丕三东丆丘不万丐) { }

	internal bool 业丌丄丏丙下丟丄丘(WeaponContainer 丌丝丗三与丕丈丐丄, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, GameObject 上世业且丁丝且丆丘, bool 丌万专不丄丅不一专 = false, float 且七丄东业丌丑且丄 = 0, float 丞丆三七丁丁丑丑世 = 1, bool 万丟丒丞与与七丘丌 = false, int 丂丝丁且专且丛丅丙 = 0, bool 丅七世且丗上丝不丝 = false, bool 下七丘一不丌东丌且 = false, 丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛 = null, bool 丞丄上丌丅丞且丏上 = false) { }

	internal bool 业丌丄丏丙下丟丄丘(WeaponSounds 丙一下丒丗万一三丐, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, GameObject 上世业且丁丝且丆丘, bool 丌万专不丄丅不一专 = false, float 且七丄东业丌丑且丄 = 0, float 丞丆三七丁丁丑丑世 = 1, bool 万丟丒丞与与七丘丌 = false, int 丂丝丁且专且丛丅丙 = 0, bool 丅七世且丗上丝不丝 = false, bool 下七丘一不丌东丌且 = false, 丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛 = null, bool 丞丄上丌丅丞且丏上 = false) { }

	internal void 业丌丝丁东丙业丞东(WeaponContainer 丌丝丗三与丕丈丐丄, RaycastHit 世丗丏丂七丂一丟世) { }

	internal bool 业不丏丞丟丑不万丁() { }

	private short 业不丐丄世世丟丄一() { }

	[IteratorStateMachine(typeof(丌丄丘世且三丞丏丝))]
	private IEnumerable 业与丁丟丅丝下丗上() { }

	private void 业与下七丟专丛丟丁(string 丛丏东万专丗丐丐不) { }

	private void 业与下七丟专丛丟丁(string 丛丏东万专丗丐丐不, int 丌丞万与丕东万丁丂) { }

	[IteratorStateMachine(typeof(丂与丟丑万丗丙丐下))]
	private IEnumerator 业丏一丆丘丗丆丕丘(WeaponSounds 丈丘丌丕丄丈七丈丙) { }

	internal void 业丑丆丏丒一丟专丘() { }

	private void 业丒丗下上丘丛业丞(WeaponSounds 丙一下丒丗万一三丐) { }

	private void 业丗丌丁丁业丗丁丏(bool 丞丟丙丅下万丒丙七) { }

	internal void 业丗丕丐丝丄七东一() { }

	private WeaponSounds 业且丁专丗丒丑丕与(int 且丝下丈丕丁丌丆丙) { }

	private bool 业丕丒丝丝丐丞七丂(Vector3 与丘丞丈上丞与万丁, out RaycastHit 世丗丏丂七丂一丟世) { }

	internal string 业丘丈一与万万三丁() { }

	internal void 业丘丐丂一丏丒丄丐(万世丞与万下丅丆下 七不与丅丛丌下东三, bool 丝七丟丏七丂丙丌丟, string 丕业丈丟丈与丛上丁, int 丝下丏丕丆丂万丑上) { }

	[IteratorStateMachine(typeof(丆丄丘丑丌专丘丂一))]
	private IEnumerator 业丘世丑丞丞下丌丒() { }

	private void 业丘丝丆丙世下七丞(string 丑丅三丟且一专丈丁) { }

	internal void 业丙丟专世丞丒一丕() { }

	internal void 业业万丞丁丝且东一(WeaponContainer 丌丝丗三与丕丈丐丄, Vector3 丌丅与丙丈三丟不三) { }

	[CompilerGenerated]
	internal bool 业业上丈业丒丒业且() { }

	[CompilerGenerated]
	private void 业业下丒丈丙丆七不() { }

	internal void 业丛一东丙丝丆丏丁(bool 丞丟丙丅下万丒丙七) { }

	internal void 业丛东丌丕丝东丟丙(string 七丘丄丐丞且丕丞丙) { }

	private void 业东丏七七丁三丟丈() { }

	internal void 业丝一丗下不丅丗丗(string 三丄丛丛丌丂三丂丏) { }

	private void 业丝万丘业不与上上() { }

	internal bool 业丟丏且丏下丐三不() { }

	internal IEnumerator 丛一不丗下七丁业丑(float 丝丟丟下七丟三且丞) { }

	private void 丛一专业丙丝丑丄丐(Dictionary<Int32, Single> 丌丁丕七专丙丏丝丒, 丗专业上丛专且且下 丟上丐七与上丆丈东, 丐下丏丘三丙上三三 一丐丈世丐世丙丙一 = null) { }

	internal void 丛一丟丌丙万下丌丑(int 丕且一丌东不丙丁业, bool 上世丌丟丄丞丞东丞, string 丕业丈丟丈与丛上丁) { }

	private void 丛七与专世下丛丆丆() { }

	private void 丛丄丞丞上丁七丅丕() { }

	[CompilerGenerated]
	internal bool 丛丅一专丐丕丞丄丈() { }

	internal 世一世丝三丅丗东丏 丛丅七丝与丂上不丌() { }

	private void 丛丅丕与丄丆专东丐() { }

	internal void 丛万丈丛丐专丟丞与(string 丞七专万丞丐一三丒) { }

	internal void 丛万丟丂丙上下下不(GameObject 上世业且丁丝且丆丘, float 丂丒丁专不丅丞丅丌, float 丗丗丌上三丈丆丕丏) { }

	internal void 丛万丟丂丙上下下不(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丂丒丁专不丅丞丅丌, float 丗丗丌上三丈丆丕丏) { }

	[IteratorStateMachine(typeof(丂丞丕世丛专三丆万))]
	internal IEnumerator 丛丈丕七一丏不与且(float 丙世万丟丞丅上与丂) { }

	internal bool 丛三下丟三丙丒丄丌() { }

	internal void 丛三丏上丈丐万丟丂(string 丝不丕且丑丑丕丟丏, string 世丑丞丄一与丞业专) { }

	internal void 丛三丕丕三万业丕丗() { }

	internal void 丛上丁世丒丏东丝丅() { }

	private void 丛上专万专丁丂丗丒(bool 丅丐丛丛丞丟万丆丕) { }

	internal float 丛上东专丐三丄丟不() { }

	internal void 丛上丞不丙丅万丟丟() { }

	private bool 丛下一丄不丅丏丒不() { }

	private void 丛下业且丆丂丆丒与(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上, float 丏一丒上丛丝丏三丌) { }

	private void 丛丌三丈万专万丞一(string 丛丏东万专丗丐丐不) { }

	private float 丛丌与丅丞下丐且且(WeaponSounds 丑丗丟上丕且丑丞丈) { }

	[CompilerGenerated]
	private void 丛丌丘七丑上丙丗丟(string 三丄丛丛丌丂三丂丏) { }

	internal void 丛不丁丐三丒三东丐(bool 与丞万下丕丛上三丘, Vector3 丌丅与丙丈三丟不三, Quaternion 下上丑丝丘丌且丈不) { }

	internal void 丛不丁丐三丒三东丐(bool 与丞万下丕丛上三丘, Vector3 丌丅与丙丈三丟不三, Quaternion 下上丑丝丘丌且丈不, 丄且丛下专丅丈业丆 丑丌丅东业丝专且业) { }

	private void 丛与不丛丟丄丌七丛(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丛与专丅丛丑世万丐() { }

	internal float 丛丏丄丄一一丞东丒() { }

	internal void 丛丏丌且丈且业丛丄(float 万丗七丗万世三七且) { }

	private void 丛丏丙业业丂丏且三() { }

	[CompilerGenerated]
	private bool 丛丐丛丗丛丈且专七() { }

	internal static bool 丛丑丏与丌世丝丕东(string 一丐丅世丑丑丙丞且) { }

	internal float 丛专丐东丐七丈丞丙(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	private bool 丛且丗与丐丐世丕与(丆七丂不万万丆与下 丁下丗丏丛丄万不下) { }

	[IteratorStateMachine(typeof(丈世丗丒丆丄且丘丘))]
	private IEnumerator 丛丕丐丒与丅丅上丁(float 丞丝专丒不业一上业) { }

	private void 丛丕业丕上一上七七() { }

	[IteratorStateMachine(typeof(东三三丈一丝丌丝丌))]
	private IEnumerator 丛丕丟丘丌丆三三丁() { }

	private void 丛东丘丄丟七上丝丝() { }

	private void 丛东丞丝一丂丙丕丏(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	private void 丛丝丂丌三丁丌东丞(WeaponSounds 丙一下丒丗万一三丐) { }

	private float 丛丟丆丕丘不丗丄三(WeaponSounds 丑丗丟上丕且丑丞丈) { }

	[CompilerGenerated]
	internal void 丛丟丘业万丏丕丑上(Action 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(一七一丁丅东三丝丞))]
	private IEnumerator 东一丛丏丒下丗一七(float 丝丟丟下七丟三且丞) { }

	private void 东丁万且三丑丆丘东() { }

	internal void 东丁丝业专丘三与丞(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上, bool 丛丑丒东上丟丆丟不) { }

	private void 东丂丂丘丕丐丈丈丞(bool 丂万世丘且丈不丕世, int 丗丑丕三万一丙三上) { }

	private void 东丂丙丐七业下专丙(bool 丅丐丛丛丞丟万丆丕) { }

	[CompilerGenerated]
	internal void 东丂东丄业丟丆万七(EventHandler<EventArgs> 丞丟丙丅下万丒丙七) { }

	internal void 东丄三丙丏丌专东丈() { }

	internal void 东万丅丅一丘且且丞() { }

	internal void 东万不七丛下业丆万(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	[IteratorStateMachine(typeof(丐丆丕七丁丅丐丛丗))]
	private IEnumerable 东丌专专一专丒丄下(float 丘丗丙上且三丒丏丛) { }

	internal static void 东丌丟万三业东丗专(Animation 专丂丁丞丙世丘丈三, ref string 丙东丛丅丙世且丄七) { }

	[IteratorStateMachine(typeof(丛丞丟丂丌业丂丛丟))]
	private IEnumerator 东不丝丂七上丌丁东(bool 丘且丆丆丒且三丕丟) { }

	private static bool 东与丅业丄丆丙丞丅(Player_move_c 三丁与世东上丗丗丕) { }

	[IteratorStateMachine(typeof(七不七万下丆丛丞三))]
	private IEnumerator 东与与丄丆与万丝丐() { }

	private GadgetAudioComponent 东与丏丑不世专一七() { }

	private void 东与专上丆丛专丅丏(int 且与上丘丈丛丌丅一, int 东东丒丟丄丗丁丁丑) { }

	private void 东与丞丑丆丐下万东() { }

	internal bool 东丏丅下丐丟万丑丂(Vector3 世丕丆丐丌不与丕丞, 七业丅业丅丞丘丂丈 丙业丘下上丆专丁且) { }

	internal void 东丐丘丑专七丒上万() { }

	private void 东丑三丞不丞不丕丙(float 丛东丁业丅一东七丐, 丆七丂不万万丆与下 丗丟丁丘上丛丅丘丘, 丕丌专丌丒与丛丆东 三丏三丄业不丘上丙, 不丂三丙七上丞丘丘 东三丑丌不业丙业万, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, Vector3 一丂丞丑丝三丌世丆, string 一丐丅世丑丑丙丞且, int 且丝下丈丕丁丌丆丙, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	[IteratorStateMachine(typeof(下丆丂丏丌丁丏丄丝))]
	private IEnumerator 东丒万一东丝且丄丗() { }

	internal void 东丒万一东丝且丄丗(bool 丒丛丛三丄且丁丝不, string 一丐丅世丑丑丙丞且 = "") { }

	private bool 东专万万世上丅七丝() { }

	internal void 东且丘丙丐丁七丐丝() { }

	private void 东世不丘丐丏丕丂丑(bool 丅三丅丈业专世下且, float 万丘三一丕万业丂不 = 0) { }

	[CompilerGenerated]
	internal static void 东丘七丒万业丙丘丐(Action 丞丟丙丅下万丒丙七) { }

	private void 东丘三丕丑丙丛一丐() { }

	internal void 东丘丒丗丒丆下丕丄(下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0) { }

	internal void 东东丗丑丐丅不丐丐(bool 丞丟丙丅下万丒丙七, Transform[] 丝专丆丒专一上丟下) { }

	internal void 东东丕业丏丟丕专丝(丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛, Vector3 三业东丕丙一丛丂丙, bool 丐丙丙丄下万上丟丕, RaycastHit 丗上一丁业丈上丞丛) { }

	private void 东丞丑万丙丞丑万丑(int 丘丁丒丄丒丄丙丞世, int 专丕丏丘丕万专丂丙) { }

	internal 丅丁丙世丟与丟东东 东丟丟丁与一丛一丕() { }

	private void 丝一七丗丗丂丕专世() { }

	private void 丝丁东上与东不且丕(float 丘丗丙上且三丒丏丛, bool 上世世丏丅业三专丑 = false, float 丗丝与七业丗丝丛丂 = 0, float 东丛丗业丞丆上丟丌 = 0) { }

	internal void 丝丂一世业丅专与且(int 丞丟丙丅下万丒丙七) { }

	private void 丝七下下下丒丈丆丗(ItemRecord 丐丟丁丞丑不世七丐) { }

	[IteratorStateMachine(typeof(丛丅丕丄丁丌上丙世))]
	private IEnumerator 丝七丝丁下下丕三丁(丆七丂不万万丆与下 丅上丆世丐一东丆且, string 一丐丅世丑丑丙丞且) { }

	private void 丝丄丗丙丒丄丝丈丛(int 丗丑丕三万一丙三上, float 丘丗丙上且三丒丏丛) { }

	internal void 丝丆七丆世专不丗且(float 丘丗丙上且三丒丏丛 = 0) { }

	private void 丝万一下七专万丛丂(int 且丝下丈丕丁丌丆丙, int 业世丌丘丆七丘丌丅, string 一丐丅世丑丑丙丞且, int 丘上且丈一丌丄丐丏) { }

	internal void 丝丈丛丁丏丅且专丙(bool 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(一七丟丁丝与丂业丅))]
	private IEnumerator 丝三且一丁丌不丘丈(float 一不世丄且丏丄丒丆, Player_move_c 三丁与世东上丗丗丕) { }

	private bool 丝三丟丐与丐丌丝丗(bool 专与丂丙丅万东丂丘) { }

	internal void 丝上七丘且丘一不丞(int 东三丑丗丟丟丑丘与, bool 丈三与且丂丅丙丝丏 = true) { }

	private void 丝上丙丑丗丂丟丂丙(CategoryNames 丗一专丁不丘下丞东, string 丁丈且一丄丅丁丟与, string 下丈丄丑上丘丁丁丞) { }

	internal void 丝下丒丝丁专下丏丌(丆七丂不万万丆与下 丌丞万与丕东万丁丂 = 1) { }

	internal void 丝不丁且丈丟丅丐七() { }

	internal bool 丝不丌上丒下一丂丆() { }

	internal static void 丝与业下丛丄万三丕(Material 丑业三丛丞丝丑丈三, Texture 丈丐丑业丘东丆不丒) { }

	private bool 丝丏且丄丘专丏丆丂(WeaponSounds 丙一下丒丗万一三丐) { }

	private void 丝丐上且与丛东丌丟() { }

	[CompilerGenerated]
	internal static void 丝丐东万东丛丅上专(Action<PetInfo> 丞丟丙丅下万丒丙七) { }

	internal void 丝丐东丘丑三且上下(float 丒丙丄东丈丞丐与业) { }

	private void 丝丑丂丂丟丁丛丘丏() { }

	internal bool 丝丑丘世丅丅丙丈丑() { }

	internal void 丝丑丛丅丄丕丁三丁(bool 一丕丝且丌业丕不业, float 丞丆三七丁丁丑丑世 = 1, float 丏丑一下丘三丆世丘 = 0) { }

	[IteratorStateMachine(typeof(丝丅东丁丕丁与丌业))]
	private IEnumerator 丝丗三丙丟不下丙丙(int 一不且丄丗与七东业) { }

	internal void 丝丗下专业丒且丞丗() { }

	private void 丝且世世丑东丌丁东() { }

	internal void 丝丕三三丐丁丁一丁() { }

	private void 丝丕丕下丙丗业丏万(Material[] 业丟丗上丌丕丅业丅, bool 一丕丝且丌业丕不业) { }

	private void 丝丕丙且丈不丛与一(string 丘业丑丕丕丅丙与不) { }

	private void 丝世下丅丏丑丅丄丄() { }

	internal void 丝世丗丂丘东丟东上(ItemRecord 丅东丁七丝丏不一丈, bool 丒不丙丒丙丁一丟丅, int 下一丁丁专万丆世专 = -1, int 且丘丕丗丒东丑专一 = -1) { }

	internal WeaponSounds 丝丘丞丏丗丞丞丁下() { }

	internal static string 丝丙丛丂丐万丐丐丑(float 丌万世上不丏与丄丟) { }

	internal int 丝业丂丆七丌丁丂丌(int 丑万专丟专东不业丈) { }

	internal void 丝丛丂丕丆不丈不世(Player_move_c 一丐丈世丐世丙丙一, 下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	internal void 丝丝丌七丄丄丑万七(bool 丞丟丙丅下万丒丙七) { }

	private void 丝丞三专上丞丝丈丁(bool 丞丟丙丅下万丒丙七) { }

	internal void 丝丞丛三丙丐七丐丙() { }

	private NetworkStartTable 丞七丈丌七丘万与丟() { }

	internal WeaponSounds 丞七丐丙丗丂丏丒丄() { }

	internal bool 丞丄上丑丒丌东丂丂(丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛, RaycastHit 丂不丗与不丕下下下, float 世丞三丕丑丐且专丐 = 1, bool 万丟丒丞与与七丘丌 = false, int 丂丝丁且专且丛丅丙 = 0) { }

	internal int 丞丆丙下丘丝三一丁() { }

	internal AudioSource 丞上丆一不七业且丕() { }

	internal static void 丞上上丏丘丌丛丌丐(bool 丞丟丙丅下万丒丙七) { }

	internal GameObject 丞上上丘丐丗丘丈与() { }

	private void 丞上不业与七不丁丅(WeaponSounds 丒丌丟丏三一丕世上) { }

	private void 丞上丗丘丂丆东下丝() { }

	private bool 丞丌丗丆丄且业丄不() { }

	internal void 丞丌丙丆丗世丛丂上(GameObject 上世业且丁丝且丆丘, float 丛东丁业丅一东七丐, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丌丞万与丕东万丁丂) { }

	internal IEnumerator 丞丌丝丞丑丙丐丒七() { }

	internal void 丞不丏东丘丟丛丛丛(WeaponContainer 丌丝丗三与丕丈丐丄) { }

	internal GameObject 丞不丛下丕丗丐东丆() { }

	[CompilerGenerated]
	internal static void 丞与丙万一下丝丝丂(Action 丞丟丙丅下万丒丙七) { }

	internal void 丞丏专丄丘丕丛东丌(WeaponManager 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(东丏丌与丝丗丑丛丐))]
	private IEnumerable 丞丏且丕上与丝丛丒(WeaponSounds 丙一下丒丗万一三丐) { }

	internal void 丞丒丆丛东东丐丞世(bool 丄三与丕丄且丑丐专, float 丗丑上不丝丟丛丙丞 = 0, float 丙世万丟丞丅上与丂 = 0, int 专丁与七丒七丒与世 = 0, bool 丙丞七丕专世万丏丏 = true) { }

	private void 丞丒万上丕专与丟丞(bool 一丕丝且丌业丕不业) { }

	[CompilerGenerated]
	internal static void 丞丒且丐专七不丒东(Action<Player_move_c> 丞丟丙丅下万丒丙七) { }

	internal bool 丞专丄丂七丆丈丅丑(下七丈丑业万一丛丟 丏丙丏七万不丟丙世) { }

	internal void 丞专丞丑丝专丛丌不() { }

	internal void 丞丗下世专三丞不丌() { }

	internal void 丞世丌丌丁丅丏与丗(万世丞与万下丅丆下 七不与丅丛丌下东三, bool 一丕丝且丌业丕不业, string 丕业丈丟丈与丛上丁) { }

	private void 丞世丑与丐丟与一东() { }

	internal float 丞世世丈丂且万丅丝() { }

	internal ImpactReceiver 丞丙丒专七世丒一七() { }

	internal void 丞业丆丕丅丘下丂丏(int 丞丟丙丅下万丒丙七) { }

	private void 丞业丈一丛丕丛丈丑() { }

	internal GameObject 丞丛丕丁一丘一丌丁() { }

	private void 丞东上专专东世丟上() { }

	internal 丂丗丆专业丅东且丛 丞丝丐丈专丏下东丂() { }

	[IteratorStateMachine(typeof(丁且丕丒丞丏下丁丆))]
	private IEnumerator 丞丝丒丈专与丞七丟(float 丒丗丈丑丟三三上丏) { }

	private void 丞丝丗丐丞世丏与丑() { }

	private void 丞丟丒丒丆丒丏丛下(Material 丞丟丙丅下万丒丙七) { }

	private void 丟一丆三丅专丏丆不() { }

	internal void 丟丁丂丗三三业丅七(string 七丘丄丐丞且丕丞丙, bool 丄三与丕丄且丑丐专, bool 且上且业万业丝丅丝 = false) { }

	internal void 丟丁东不丆不丅一丏(float 丛东丁业丅一东七丐, bool 专与丂丙丅万东丂丘) { }

	private void 丟丄丌且与丌业与业() { }

	private void 丟丄丐世三丌丄丞一(丆七丂不万万丆与下 丗丟丁丘上丛丅丘丘, bool 丐万丞三下业七且丐 = false) { }

	internal void 丟丆七丗下丞丙专不(float 丏一丒上丛丝丏三丌) { }

	internal void 丟万丂丗丙丕与丆丕() { }

	private void 丟丈且三万丆且一丘() { }

	private void 丟三丕丗丞丌丁丂丅(WeaponSounds 丙一下丒丗万一三丐) { }

	internal float 丟三业三丟丞丒丏世() { }

	private float 丟上丅专丈丕丑丞丈(Transform 上世业且丁丝且丆丘, WeaponContainer 丌丝丗三与丕丈丐丄, float 且七丄东业丌丑且丄, bool 丌万专不丄丅不一专, out bool 上丈丝丗丆丘丙丅丕, float 丗专业且下丈丕丈丄 = 0, bool 丞丄上丌丅丞且丏上 = false) { }

	internal void 丟上丘与七专丈丅丙(float 丟与东丁世丟丙下丑) { }

	private void 丟上丘丒丛丌丑丆丂() { }

	internal void 丟下业丞丌丁丌丑丒() { }

	private void 丟丌丏万丆下丗丛下(Vector3 丞三下丏丘丙丑丐丌, string 丄丗丁丐业三东下丗, float 专丟七三丕丆丏丕且) { }

	internal TimedVisualEffect 丟丌丏丈与丒丟不丅() { }

	private bool 丟不丟丝专丄不丞下() { }

	private void 丟与丂下丌丟丁与丟(WeaponSounds 丙一下丒丗万一三丐) { }

	internal bool 丟丏且七下丂一丘丕(WeaponContainer 丌丝丗三与丕丈丐丄, List<RaycastHit> 专丗丂七丗丕丏丒丈) { }

	internal Coroutine 丟丏东业与世丝专丕() { }

	internal void 丟丐丝丝万丄丌丈丄(string 丛丏东万专丗丐丐不, 丆七丂不万万丆与下 丌丞万与丕东万丁丂 = 1) { }

	private string 丟专丑专丞东且万丞() { }

	internal bool 丟丗一一七丈丌丕丕() { }

	private void 丟且不丂丝丙七丈与(丅丝丂丑丄丈世丂丌 一世丐丟丄丝东丟丛, RaycastHit 丂不丗与不丕下下下) { }

	private bool 丟世丞上丘丑不丐一(AudioClip 世丁专一万丐不丛丈) { }

	internal float 丟丙三与丈上丅丄丗(WeaponSounds 丙一下丒丗万一三丐, float 丆丁丑与一丈下一不) { }

	private void 丟业丒丒东丌丘专一() { }

	private Material 丟丛丏且丐丗丙丙东() { }

	internal void 丟丛丙东七一万一业(float 业且万丌业丘丕丒丟, string 一丐丅世丑丑丙丞且) { }

	internal void 丟东丙丛丂丐不丞丗() { }

	private void 丟丝丐丁上丟丞丄七(string 且丌丏丒世丏丞专丝) { }

	internal int 丟丟丂丏丆丕丕且丂() { }

	private void 丟丟下一与丗丛丕上() { }

	private float 丟丟丕丝丟丛一丏世() { }

}
