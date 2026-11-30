namespace Org.BouncyCastle.Asn1;

public class DerEnumerated : Asn1Object
{
	private static readonly DerEnumerated[] cache; //Field offset: 0x0
	private readonly Byte[] bytes; //Field offset: 0x10

	public BigInteger Value
	{
		 get { } //Length: 88
	}

	private static DerEnumerated() { }

	public DerEnumerated(int val) { }

	public DerEnumerated(BigInteger val) { }

	public DerEnumerated(Byte[] bytes) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	internal static DerEnumerated FromOctetString(Byte[] enc) { }

	public BigInteger get_Value() { }

	public static DerEnumerated GetInstance(object obj) { }

	public static DerEnumerated GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

}
