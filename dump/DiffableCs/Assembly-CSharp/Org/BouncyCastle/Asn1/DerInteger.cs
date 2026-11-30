namespace Org.BouncyCastle.Asn1;

public class DerInteger : Asn1Object
{
	private readonly Byte[] bytes; //Field offset: 0x10

	public BigInteger PositiveValue
	{
		 get { } //Length: 93
	}

	public BigInteger Value
	{
		 get { } //Length: 88
	}

	public DerInteger(int value) { }

	public DerInteger(BigInteger value) { }

	public DerInteger(Byte[] bytes) { }

	protected virtual bool Asn1Equals(Asn1Object asn1Object) { }

	protected virtual int Asn1GetHashCode() { }

	internal virtual void Encode(DerOutputStream derOut) { }

	public BigInteger get_PositiveValue() { }

	public BigInteger get_Value() { }

	public static DerInteger GetInstance(object obj) { }

	public static DerInteger GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public virtual string ToString() { }

}
