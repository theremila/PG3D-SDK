namespace Newtonsoft.Json;

internal abstract class JsonNameTable
{

	protected JsonNameTable() { }

	[NullableContext(1)]
	public abstract string Get(Char[] key, int start, int length) { }

}
