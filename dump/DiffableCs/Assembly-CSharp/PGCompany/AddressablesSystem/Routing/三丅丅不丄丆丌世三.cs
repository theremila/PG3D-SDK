namespace PGCompany.AddressablesSystem.Routing;

internal static class 三丅丅不丄丆丌世三
{
	public sealed class 丂丅东东丛下三与丐 : MulticastDelegate
	{

		public 丂丅东东丛下三与丐(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(string 丟丆丙丁丗上丄东丆, out string 一丁丆丒丂丕丏丞专, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override bool EndInvoke(out string 一丁丆丒丂丕丏丞专, IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override bool Invoke(string 丟丆丙丁丗上丄东丆, out string 一丁丆丒丂丕丏丞专) { }

	}

	private sealed class 万丐世丏丄业丂丆上
	{
		private readonly Func<Double> 业且丟专世业一丈丐; //Field offset: 0x10
		private double 丙丅丝丘下一丈且下; //Field offset: 0x18
		private double 一专丌丑丄丘丕丁且; //Field offset: 0x20

		internal 万丐世丏丄业丂丆上(Func<Double> 世且七与丗丆不与且) { }

		internal double 下丁丕丞不丟东不丏() { }

	}

	public sealed class 万丟与七丕丝与东丁 : MulticastDelegate
	{

		public 万丟与七丕丝与东丁(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(string 一丁丆丒丂丕丏丞专, Action<Boolean> 丑丝东与丗丈丈丄丞, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke(string 一丁丆丒丂丕丏丞专, Action<Boolean> 丑丝东与丗丈丈丄丞) { }

	}

	[CompilerGenerated]
	private sealed class 丐丏丄丁业丕丌丏丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerable<String> paths; //Field offset: 0x20
		public Func<String, Boolean> isMigratedEarlyLocal; //Field offset: 0x28
		public Func<Double> now; //Field offset: 0x30
		public Action<Action`1<Boolean>> initializeAsync; //Field offset: 0x38
		public Action<String> log; //Field offset: 0x40
		private 丒与丟丝丕世丏丕与 <>8__1; //Field offset: 0x48
		public Action onInitFailed; //Field offset: 0x50
		public 丂丅东东丛下三与丐 route; //Field offset: 0x58
		public 万丟与七丕丝与东丁 loadAsync; //Field offset: 0x60
		public double loadCeilingSeconds; //Field offset: 0x68
		private List<String> <requested>5__2; //Field offset: 0x70
		private int <initFrames>5__3; //Field offset: 0x78
		private 万丐世丏丄业丂丆上 <initTime>5__4; //Field offset: 0x80
		private List<String> <addresses>5__5; //Field offset: 0x88
		private int <loadFrames>5__6; //Field offset: 0x90
		private 万丐世丏丄业丂丆上 <loadTime>5__7; //Field offset: 0x98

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
		public 丐丏丄丁业丕丌丏丞(int <>1__state) { }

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
	private sealed class 丒与丟丝丕世丏丕与
	{
		public Nullable<Boolean> initialized; //Field offset: 0x10
		public int pending; //Field offset: 0x14
		public int arrived; //Field offset: 0x18

		public 丒与丟丝丕世丏丕与() { }

		internal void 丕丄三且专丕丞丟丌(bool ready) { }

	}

	[CompilerGenerated]
	private sealed class 丙丝丈丙丟丘丄一丒
	{
		public bool answered; //Field offset: 0x10
		public 丒与丟丝丕世丏丕与 CS$<>8__locals1; //Field offset: 0x18

		public 丙丝丈丙丟丘丄一丒() { }

		internal void 丛丒且七下丌一丐丗(bool ok) { }

	}

	internal const double 三世不丕丟丑丕下与; //Field offset: 0x0
	internal const double 世丝专丙上丛丁丐丏; //Field offset: 0x0
	internal const double 且丕丐专不上业业不; //Field offset: 0x0
	internal const double 丞万丌丅丟丛丞丌世; //Field offset: 0x0

	[IteratorStateMachine(typeof(丐丏丄丁业丕丌丏丞))]
	internal static IEnumerator 一丞三丞丘丅丆丐丂(IEnumerable<String> 丝丌丒丂万丁丛且丐, Func<String, Boolean> 丙丅三丝丙丒丐不专, Action<Action`1<Boolean>> 不上丝丅万丅不丆丏, Action 与与丆丗世万丛丁万, 丂丅东东丛下三与丐 丁东丑丙丏专丟世丙, 万丟与七丕丝与东丁 世丞丕三一丛丈丌丞, Action<String> 丆丅三丞丝丟丄丘专, Func<Double> 世且七与丗丆不与且, double 丞专丘上丅丑丛丂丒 = 10) { }

}
