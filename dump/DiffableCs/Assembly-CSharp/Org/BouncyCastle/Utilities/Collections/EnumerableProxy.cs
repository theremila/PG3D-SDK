namespace Org.BouncyCastle.Utilities.Collections;

public sealed class EnumerableProxy : IEnumerable
{
	private readonly IEnumerable inner; //Field offset: 0x10

	public EnumerableProxy(IEnumerable inner) { }

	public override IEnumerator GetEnumerator() { }

}
