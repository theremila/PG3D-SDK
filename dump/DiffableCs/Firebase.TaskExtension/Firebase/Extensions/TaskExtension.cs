namespace Firebase.Extensions;

[Extension]
public static class TaskExtension
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Task`1<T>> continuation; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal Task<Boolean> <ContinueWithOnMainThread>b__0(Task<T> t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public Task<T> t; //Field offset: 0x0
		public <>c__DisplayClass4_0<T> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass4_1`1() { }

		internal bool <ContinueWithOnMainThread>b__1() { }

	}


	[Extension]
	public static Task ContinueWithOnMainThread(Task<T> task, Action<Task`1<T>> continuation) { }

}
