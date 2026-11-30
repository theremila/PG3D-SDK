namespace HuaweiMobileServices.Utils;

public abstract class JavaObjectWrapper
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AndroidJavaObject <JavaObject>k__BackingField; //Field offset: 0x10

	protected private override AndroidJavaObject JavaObject
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public JavaObjectWrapper(AndroidJavaObject javaObject) { }

	protected private JavaObjectWrapper(string javaObjectCanonicalName, Object[] args) { }

	protected private T Call(string methodName, Object[] args) { }

	protected private void Call(string methodName, Object[] args) { }

	protected private bool CallAsBool(string methodName, Object[] args) { }

	protected private IList<Int32> CallAsIntList(string methodName, Object[] args) { }

	protected private string CallAsString(string methodName, Object[] args) { }

	protected private String[] CallAsStringArray(string methodName, Object[] args) { }

	protected private string CallAsUriString(string methodName, Object[] args) { }

	protected private T CallAsWrapper(string methodName, Object[] args) { }

	protected private T[] CallAsWrapperArray(string methodName, Object[] args) { }

	protected private IList<T> CallAsWrapperList(string methodName, Object[] args) { }

	protected private void CallOnMainThread(Action action) { }

	protected private void CallStatic(string methodName, Object[] args) { }

	protected private T CallStatic(string methodName, Object[] args) { }

	protected private IList<T> CallStaticAsWrapperList(string methodName, Object[] args) { }

	protected private void Get(string methodName) { }

	[CompilerGenerated]
	protected private override AndroidJavaObject get_JavaObject() { }

	protected private void GetStatic(string methodName) { }

	[CompilerGenerated]
	protected private override void set_JavaObject(AndroidJavaObject value) { }

}
