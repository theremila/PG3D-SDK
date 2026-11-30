namespace MoonSharp.Interpreter;

internal class Coroutine : RefIdObject, IScriptPrivateResource
{
	[CompilerGenerated]
	private sealed class <AsEnumerable>d__11 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Coroutine <>4__this; //Field offset: 0x28
		private IEnumerator<DynValue> <>7__wrap1; //Field offset: 0x30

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
		public <AsEnumerable>d__11(int <>1__state) { }

		private void <>m__Finally1() { }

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
	private sealed class <AsEnumerable>d__12 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public Coroutine <>4__this; //Field offset: 0x0
		private IEnumerator<DynValue> <>7__wrap1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 172
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 173
		}

		[DebuggerHidden]
		public <AsEnumerable>d__12`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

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
	private sealed class <AsTypedEnumerable>d__10 : IEnumerable<DynValue>, IEnumerable, IEnumerator<DynValue>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private DynValue <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Coroutine <>4__this; //Field offset: 0x28

		private override DynValue System.Collections.Generic.IEnumerator<MoonSharp.Interpreter.DynValue>.Current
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
		public <AsTypedEnumerable>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<DynValue> System.Collections.Generic.IEnumerable<MoonSharp.Interpreter.DynValue>.GetEnumerator() { }

		[DebuggerHidden]
		private override DynValue System.Collections.Generic.IEnumerator<MoonSharp.Interpreter.DynValue>.get_Current() { }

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
	private sealed class <AsUnityCoroutine>d__13 : IEnumerator<Object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Coroutine <>4__this; //Field offset: 0x20
		private IEnumerator<DynValue> <>7__wrap1; //Field offset: 0x28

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
		public <AsUnityCoroutine>d__13(int <>1__state) { }

		private void <>m__Finally1() { }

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

	internal enum CoroutineType : int
	{
		Coroutine = 0,
		ClrCallback = 1,
		ClrCallbackDead = 2,
	}

	[CompilerGenerated]
	private CoroutineType <Type>k__BackingField; //Field offset: 0x18
	private CallbackFunction m_ClrCallback; //Field offset: 0x20
	private Processor m_Processor; //Field offset: 0x28
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x30

	public long AutoYieldCounter
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public private override Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CoroutineState State
	{
		 get { } //Length: 58
	}

	public private CoroutineType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Coroutine(CallbackFunction function) { }

	internal Coroutine(Processor proc) { }

	public IEnumerable<Object> AsEnumerable() { }

	public IEnumerable<T> AsEnumerable() { }

	public IEnumerable<DynValue> AsTypedEnumerable() { }

	public IEnumerator AsUnityCoroutine() { }

	public long get_AutoYieldCounter() { }

	[CompilerGenerated]
	public override Script get_OwnerScript() { }

	public CoroutineState get_State() { }

	[CompilerGenerated]
	public CoroutineType get_Type() { }

	public WatchItem[] GetStackTrace(int skip, SourceRef entrySourceRef = null) { }

	internal void MarkClrCallbackAsDead() { }

	public DynValue Resume(ScriptExecutionContext context, Object[] args) { }

	public DynValue Resume(ScriptExecutionContext context, DynValue[] args) { }

	public DynValue Resume(ScriptExecutionContext context) { }

	public DynValue Resume() { }

	public DynValue Resume(DynValue[] args) { }

	public DynValue Resume(Object[] args) { }

	public void set_AutoYieldCounter(long value) { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

	[CompilerGenerated]
	private void set_Type(CoroutineType value) { }

}
