namespace MoonSharp.Interpreter.Interop;

internal interface IProxyFactory
{

	public Type ProxyType
	{
		 get { } //Length: 0
	}

	public Type TargetType
	{
		 get { } //Length: 0
	}

	public object CreateProxyObject(object o) { }

	public Type get_ProxyType() { }

	public Type get_TargetType() { }

}
