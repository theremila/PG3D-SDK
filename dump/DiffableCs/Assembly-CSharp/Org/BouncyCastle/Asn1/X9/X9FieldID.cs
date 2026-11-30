namespace Org.BouncyCastle.Asn1.X9;

public class X9FieldID : Asn1Encodable
{
	private readonly DerObjectIdentifier id; //Field offset: 0x10
	private readonly Asn1Object parameters; //Field offset: 0x18

	public DerObjectIdentifier Identifier
	{
		 get { } //Length: 5
	}

	public Asn1Object Parameters
	{
		 get { } //Length: 5
	}

	public X9FieldID(BigInteger primeP) { }

	public X9FieldID(int m, int k1) { }

	public X9FieldID(int m, int k1, int k2, int k3) { }

	private X9FieldID(Asn1Sequence seq) { }

	public DerObjectIdentifier get_Identifier() { }

	public Asn1Object get_Parameters() { }

	public static X9FieldID GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
