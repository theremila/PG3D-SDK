namespace PuppeteerSharp;

internal static class BindingUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ParameterInfo, Type> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Type <ExecuteBindingAsync>b__2_0(ParameterInfo parameter) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Type[] methodParams; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal object <ExecuteBindingAsync>b__1(JToken token, int i) { }

	}

	[CompilerGenerated]
	private struct <ExecuteBindingAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x8
		public ConcurrentDictionary<String, Delegate> pageBindings; //Field offset: 0x20
		public BindingCalledResponse e; //Field offset: 0x28
		private object <result>5__2; //Field offset: 0x30
		private Task <taskResult>5__3; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[CompilerGenerated]
	internal static string <EvaluationString>g__SerializeArgument|1_0(object arg) { }

	internal static string EvaluationString(string fun, Object[] args) { }

	[AsyncStateMachine(typeof(<ExecuteBindingAsync>d__2))]
	internal static Task<Object> ExecuteBindingAsync(BindingCalledResponse e, ConcurrentDictionary<String, Delegate> pageBindings) { }

	internal static string PageBindingInitString(string type, string name) { }

}
