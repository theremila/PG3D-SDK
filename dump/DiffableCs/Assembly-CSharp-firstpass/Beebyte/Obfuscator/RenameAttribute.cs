namespace Beebyte.Obfuscator;

[AttributeUsage(5596)]
public class RenameAttribute : Attribute
{
	private readonly string target; //Field offset: 0x10

	private RenameAttribute() { }

	public RenameAttribute(string target) { }

	public string GetTarget() { }

}
