namespace ZeroFormatter;

[AttributeUsage(AttributeTargets::Property (128), AllowMultiple = False, Inherited = True)]
internal class UnionKeyAttribute : Attribute
{

	public UnionKeyAttribute() { }

}
