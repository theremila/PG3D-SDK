namespace Org.BouncyCastle.Asn1.X509;

public class BasicConstraints : Asn1Encodable
{
	private readonly DerBoolean cA; //Field offset: 0x10
	private readonly DerInteger pathLenConstraint; //Field offset: 0x18

	public BigInteger PathLenConstraint
	{
		 get { } //Length: 111
	}

	private BasicConstraints(Asn1Sequence seq) { }

	public BasicConstraints(bool cA) { }

	public BasicConstraints(int pathLenConstraint) { }

	public BigInteger get_PathLenConstraint() { }

	public static BasicConstraints GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static BasicConstraints GetInstance(object obj) { }

	public bool IsCA() { }

	public virtual Asn1Object ToAsn1Object() { }

	public virtual string ToString() { }

}
