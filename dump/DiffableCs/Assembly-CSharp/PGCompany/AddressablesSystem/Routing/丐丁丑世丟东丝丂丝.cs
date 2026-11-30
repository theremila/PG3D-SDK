namespace PGCompany.AddressablesSystem.Routing;

internal static class 丐丁丑世丟东丝丂丝
{
	[CompilerGenerated]
	private sealed class 丂世万与丘世上丛丁
	{
		public Nullable<Boolean> initialized; //Field offset: 0x10
		public int pending; //Field offset: 0x14
		public int arrived; //Field offset: 0x18

		public 丂世万与丘世上丛丁() { }

		internal void 丕丝丝下丑丝丄丘上(bool ready) { }

	}

	[CompilerGenerated]
	private sealed class 丅丆世丅三一丞丁下
	{
		public bool answered; //Field offset: 0x10
		public 丂世万与丘世上丛丁 CS$<>8__locals1; //Field offset: 0x18

		public 丅丆世丅三一丞丁下() { }

		internal void 丙丑丘七丆丛下丝不(bool ok) { }

	}

	[CompilerGenerated]
	private sealed class 万丒丝且丒丂不丒丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerable<String> paths; //Field offset: 0x20
		public Func<String, Boolean> isMigratedEarlyLocal; //Field offset: 0x28
		public Func<Double> now; //Field offset: 0x30
		public Action<Action`1<Boolean>> initializeAsync; //Field offset: 0x38
		public Action<String> log; //Field offset: 0x40
		private 丂世万与丘世上丛丁 <>8__1; //Field offset: 0x48
		public Action onInitFailed; //Field offset: 0x50
		public 丈丆丑丑万丙万专丑 route; //Field offset: 0x58
		public 丐丝丈七丐丙三丐丆 loadAsync; //Field offset: 0x60
		public double loadCeilingSeconds; //Field offset: 0x68
		private List<String> <requested>5__2; //Field offset: 0x70
		private int <initFrames>5__3; //Field offset: 0x78
		private 业丟丂丄业丂东东东 <initTime>5__4; //Field offset: 0x80
		private List<String> <addresses>5__5; //Field offset: 0x88
		private int <loadFrames>5__6; //Field offset: 0x90
		private 业丟丂丄业丂东东东 <loadTime>5__7; //Field offset: 0x98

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
		public 万丒丝且丒丂不丒丐(int <>1__state) { }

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

	public sealed class 丈丆丑丑万丙万专丑 : MulticastDelegate
	{

		public 丈丆丑丑万丙万专丑(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(string 丄上业丆丑七且丞不, out string 世下业丑丙万专丙丂, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override bool EndInvoke(out string 世下业丑丙万专丙丂, IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override bool Invoke(string 丄上业丆丑七且丞不, out string 世下业丑丙万专丙丂) { }

	}

	public sealed class 丐丝丈七丐丙三丐丆 : MulticastDelegate
	{

		public 丐丝丈七丐丙三丐丆(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(string 世下业丑丙万专丙丂, Action<Boolean> 上丂丛丏丒丐丂七业, AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke(string 世下业丑丙万专丙丂, Action<Boolean> 上丂丛丏丒丐丂七业) { }

	}

	private sealed class 业丟丂丄业丂东东东
	{
		private readonly Func<Double> 三丝七东东丆且七下; //Field offset: 0x10
		private double 丅上丗丒丐丅世不丁; //Field offset: 0x18
		private double 丐专丗丞七丆丈与不; //Field offset: 0x20

		internal 业丟丂丄业丂东东东(Func<Double> 丅世丕丛丝不且丒丝) { }

		internal double 万不丝业丄下下丛世() { }

	}

	internal const double 丏丙下一丂丂丛丂丞; //Field offset: 0x0
	internal const double 东丘丐业业万一丏丂; //Field offset: 0x0
	internal const double 万丗丑丗业丂一丘一; //Field offset: 0x0
	internal const double 不七丑丌下丆丟丌丝; //Field offset: 0x0

	[IteratorStateMachine(typeof(万丒丝且丒丂不丒丐))]
	internal static IEnumerator 丏万丛丄丗丄与专上(IEnumerable<String> 丞丆丗丌丞三丑与业, Func<String, Boolean> 丙丞七丙丑下七丘专, Action<Action`1<Boolean>> 不丅丑丕东丝世世丙, Action 东下丈丕万丏丒丄东, 丈丆丑丑万丙万专丑 东下专丌丆丁丂丁丂, 丐丝丈七丐丙三丐丆 丅不丙丂丝丈丈丌丗, Action<String> 丆专七丂七七丐丈专, Func<Double> 丅世丕丛丝不且丒丝, double 丘丑丄丂业东丁丁丅 = 10) { }

}
