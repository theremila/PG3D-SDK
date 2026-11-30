namespace ZeroFormatter.Formatters;

internal interface ITypeResolver
{

	public bool IsUseBuiltinSerializer
	{
		 get { } //Length: 0
	}

	public bool get_IsUseBuiltinSerializer() { }

	public object ResolveFormatter(Type type) { }

}
