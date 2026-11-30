namespace MoonSharp.Interpreter.Interop;

internal class DelegateProxyFactory : IProxyFactory<TProxy, TTarget>, IProxyFactory
{
	private Func<TTarget, TProxy> wrapDelegate; //Field offset: 0x0

	public override Type ProxyType
	{
		 get { } //Length: 57
	}

	public override Type TargetType
	{
		 get { } //Length: 57
	}

	public DelegateProxyFactory`2(Func<TTarget, TProxy> wrapDelegate) { }

	public override TProxy CreateProxyObject(TTarget target) { }

	public override object CreateProxyObject(object o) { }

	public override Type get_ProxyType() { }

	public override Type get_TargetType() { }

}
