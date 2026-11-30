namespace Org.BouncyCastle.Asn1.CryptoPro;

public class Gost3410ParamSetParameters : Asn1Encodable
{
	private readonly int keySize; //Field offset: 0x10
	private readonly DerInteger p; //Field offset: 0x18
	private readonly DerInteger q; //Field offset: 0x20
	private readonly DerInteger a; //Field offset: 0x28

	public BigInteger A
	{
		 get { } //Length: 29
	}

	public int KeySize
	{
		 get { } //Length: 4
	}

	public BigInteger P
	{
		 get { } //Length: 29
	}

	public BigInteger Q
	{
		 get { } //Length: 29
	}

	public Gost3410ParamSetParameters(int keySize, BigInteger p, BigInteger q, BigInteger a) { }

	private Gost3410ParamSetParameters(Asn1Sequence seq) { }

	public BigInteger get_A() { }

	public int get_KeySize() { }

	public BigInteger get_P() { }

	public BigInteger get_Q() { }

	public static Gost3410ParamSetParameters GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static Gost3410ParamSetParameters GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
