//Type is in global namespace

public class MainThreadCallback
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public MainThreadCallback <>4__this; //Field offset: 0x0
		public Action<T> callback; //Field offset: 0x0

		public <>c__DisplayClass3_0`1() { }

		internal void <From>b__0(T arg) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		public T arg; //Field offset: 0x0
		public <>c__DisplayClass3_0<T> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass3_1`1() { }

		internal void <From>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public MainThreadCallback <>4__this; //Field offset: 0x0
		public Action<T1, T2> callback; //Field offset: 0x0

		public <>c__DisplayClass4_0`2() { }

		internal void <From>b__0(T1 arg1, T2 arg2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public T1 arg1; //Field offset: 0x0
		public T2 arg2; //Field offset: 0x0
		public <>c__DisplayClass4_0<T1, T2> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass4_1`2() { }

		internal void <From>b__1() { }

	}

	private readonly ConcurrentQueue<Action> tasks; //Field offset: 0x10

	public MainThreadCallback(XsollaBrowserTaskManager taskManager) { }

	public Action<T> From(Action<T> callback) { }

	public Action<T1, T2> From(Action<T1, T2> callback) { }

}
