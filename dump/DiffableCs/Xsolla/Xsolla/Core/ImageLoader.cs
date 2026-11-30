namespace Xsolla.Core;

public static class ImageLoader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Error> <>9__1_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <LoadSprite>b__1_1(Error error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string url; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal void <LoadSprite>b__0(Sprite sprite) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string url; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <WaitSprite>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <WaitSprite>d__2 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public Action<Sprite> callback; //Field offset: 0x28
		private <>c__DisplayClass2_0 <>8__1; //Field offset: 0x30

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
		public <WaitSprite>d__2(int <>1__state) { }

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

	private static readonly Dictionary<String, Sprite> Sprites; //Field offset: 0x0

	private static ImageLoader() { }

	public static void LoadSprite(string url, Action<Sprite> callback) { }

	[IteratorStateMachine(typeof(<WaitSprite>d__2))]
	private static IEnumerator WaitSprite(string url, Action<Sprite> callback) { }

}
