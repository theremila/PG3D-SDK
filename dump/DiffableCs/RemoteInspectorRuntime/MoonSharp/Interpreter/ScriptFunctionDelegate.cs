namespace MoonSharp.Interpreter;

internal sealed class ScriptFunctionDelegate : MulticastDelegate
{

	public ScriptFunctionDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(Object[] args, AsyncCallback callback, object object) { }

	public override object EndInvoke(IAsyncResult result) { }

	public override object Invoke(Object[] args) { }

}
