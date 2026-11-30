namespace Org.BouncyCastle.Utilities.Collections;

public sealed class EmptyEnumerator : IEnumerator
{
	public static readonly IEnumerator Instance; //Field offset: 0x0

	public override object Current
	{
		 get { } //Length: 78
	}

	private static EmptyEnumerator() { }

	private EmptyEnumerator() { }

	public override object get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

}
