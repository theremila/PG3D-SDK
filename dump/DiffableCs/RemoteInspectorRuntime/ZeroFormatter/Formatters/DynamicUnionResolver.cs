namespace ZeroFormatter.Formatters;

internal class DynamicUnionResolver
{
	internal bool isStartRegister; //Field offset: 0x10
	internal Type unionKeyType; //Field offset: 0x18
	internal List<KeyTuple`2<Object, Type>> subTypes; //Field offset: 0x20
	internal Type fallbackType; //Field offset: 0x28

	public DynamicUnionResolver() { }

	public void RegisterFallbackType(Type type) { }

	public void RegisterSubType(object key, Type subType) { }

	public void RegisterUnionKeyType(Type keyType) { }

}
