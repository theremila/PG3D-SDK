//Type is in global namespace

public static class ActionExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public bool flag; //Field offset: 0x0
		public Action<T> callback; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal bool <AttachWaitMethod>b__0() { }

		internal void <AttachWaitMethod>b__1(T obj) { }

	}

	[CompilerGenerated]
	private sealed class <WaitMethod>d__0 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public Action<T> callback; //Field offset: 0x0
		public Action<Action`1<T>> method; //Field offset: 0x0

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
		public <WaitMethod>d__0`1(int <>1__state) { }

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
	private sealed class <WaitMethod>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public Action<T> callback; //Field offset: 0x0
		public Action<T, Action`1<T>> method; //Field offset: 0x0
		public T arg; //Field offset: 0x0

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
		public <WaitMethod>d__1`1(int <>1__state) { }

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


	public static Action<T> AttachWaitMethod(out Func<Boolean>& isBusyMethod, Action<T> callback) { }

	[IteratorStateMachine(typeof(<WaitMethod>d__1`1))]
	public static IEnumerator WaitMethod(Action<T, Action`1<T>> method, T arg, Action<T> callback = null) { }

	[IteratorStateMachine(typeof(<WaitMethod>d__0`1))]
	public static IEnumerator WaitMethod(Action<Action`1<T>> method, Action<T> callback = null) { }

}
