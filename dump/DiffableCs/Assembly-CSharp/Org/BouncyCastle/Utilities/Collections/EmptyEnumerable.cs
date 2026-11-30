namespace Org.BouncyCastle.Utilities.Collections;

public sealed class EmptyEnumerable : IEnumerable
{
	public static readonly IEnumerable Instance; //Field offset: 0x0

	private static EmptyEnumerable() { }

	private EmptyEnumerable() { }

	public override IEnumerator GetEnumerator() { }

}
