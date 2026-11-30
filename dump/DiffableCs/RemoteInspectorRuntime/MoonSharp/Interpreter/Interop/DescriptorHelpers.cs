namespace MoonSharp.Interpreter.Interop;

[Extension]
internal static class DescriptorHelpers
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MoonSharpUserDataMetamethodAttribute, String> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetMetaNamesFromAttributes>b__7_0(MoonSharpUserDataMetamethodAttribute a) { }

	}

	[CompilerGenerated]
	private sealed class <GetAllImplementedTypes>d__10 : IEnumerable<Type>, IEnumerable, IEnumerator<Type>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Type <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Type t; //Field offset: 0x28
		public Type <>3__t; //Field offset: 0x30
		private Type <ot>5__1; //Field offset: 0x38
		private Type[] <>7__wrap1; //Field offset: 0x40
		private int <>7__wrap2; //Field offset: 0x48

		private override Type System.Collections.Generic.IEnumerator<System.Type>.Current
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
		public <GetAllImplementedTypes>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Type> System.Collections.Generic.IEnumerable<System.Type>.GetEnumerator() { }

		[DebuggerHidden]
		private override Type System.Collections.Generic.IEnumerator<System.Type>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public static string Camelify(string name) { }

	[Extension]
	public static IEnumerable<Type> GetAllImplementedTypes(Type t) { }

	[Extension]
	public static string GetClrVisibility(Type type) { }

	[Extension]
	public static string GetClrVisibility(FieldInfo info) { }

	[Extension]
	public static string GetClrVisibility(PropertyInfo info) { }

	[Extension]
	public static string GetClrVisibility(MethodBase info) { }

	[Extension]
	public static string GetConversionMethodName(Type type) { }

	[Extension]
	public static List<String> GetMetaNamesFromAttributes(MethodInfo mi) { }

	[Extension]
	public static Nullable<Boolean> GetVisibilityFromAttributes(MemberInfo mi) { }

	[Extension]
	public static bool IsDelegateType(Type t) { }

	[Extension]
	public static bool IsPropertyInfoPublic(PropertyInfo pi) { }

	public static bool IsValidSimpleIdentifier(string str) { }

	[Extension]
	public static Type[] SafeGetTypes(Assembly asm) { }

	public static string ToValidSimpleIdentifier(string str) { }

	public static string UpperFirstLetter(string name) { }

}
