namespace ZeroFormatter.Internal;

internal class PseudoTypeInfo
{
	private readonly Type type; //Field offset: 0x10

	public bool IsEnum
	{
		 get { } //Length: 42
	}

	public bool IsGenericType
	{
		 get { } //Length: 42
	}

	public bool IsValueType
	{
		 get { } //Length: 29
	}

	public PseudoTypeInfo(Type type) { }

	public bool get_IsEnum() { }

	public bool get_IsGenericType() { }

	public bool get_IsValueType() { }

	public Type[] GetGenericArguments() { }

	public Type[] GetInterfaces() { }

	public bool IsNullable() { }

}
