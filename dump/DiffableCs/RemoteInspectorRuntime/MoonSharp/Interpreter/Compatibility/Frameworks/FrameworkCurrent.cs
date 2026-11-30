namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal class FrameworkCurrent : FrameworkClrBase
{

	public FrameworkCurrent() { }

	public virtual Type GetInterface(Type type, string name) { }

	public virtual Type GetTypeInfoFromType(Type t) { }

	public virtual bool IsDbNull(object o) { }

	public virtual bool StringContainsChar(string str, char chr) { }

}
