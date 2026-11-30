namespace MoonSharp.Interpreter.Interop;

internal interface IProxyFactory : IProxyFactory
{

	public TProxy CreateProxyObject(TTarget target) { }

}
