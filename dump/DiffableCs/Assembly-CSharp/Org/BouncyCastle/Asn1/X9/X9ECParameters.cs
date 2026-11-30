namespace Org.BouncyCastle.Asn1.X9;

public class X9ECParameters : Asn1Encodable
{
	private X9FieldID fieldID; //Field offset: 0x10
	private ECCurve curve; //Field offset: 0x18
	private X9ECPoint g; //Field offset: 0x20
	private BigInteger n; //Field offset: 0x28
	private BigInteger h; //Field offset: 0x30
	private Byte[] seed; //Field offset: 0x38

	public X9ECPoint BaseEntry
	{
		 get { } //Length: 5
	}

	public ECCurve Curve
	{
		 get { } //Length: 5
	}

	public X9Curve CurveEntry
	{
		 get { } //Length: 105
	}

	public X9FieldID FieldIDEntry
	{
		 get { } //Length: 5
	}

	public ECPoint G
	{
		 get { } //Length: 156
	}

	public BigInteger H
	{
		 get { } //Length: 5
	}

	public BigInteger N
	{
		 get { } //Length: 5
	}

	public X9ECParameters(Asn1Sequence seq) { }

	public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n) { }

	public X9ECParameters(ECCurve curve, X9ECPoint g, BigInteger n, BigInteger h) { }

	public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h) { }

	public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, Byte[] seed) { }

	public X9ECParameters(ECCurve curve, X9ECPoint g, BigInteger n, BigInteger h, Byte[] seed) { }

	public X9ECPoint get_BaseEntry() { }

	public ECCurve get_Curve() { }

	public X9Curve get_CurveEntry() { }

	public X9FieldID get_FieldIDEntry() { }

	public ECPoint get_G() { }

	public BigInteger get_H() { }

	public BigInteger get_N() { }

	public static X9ECParameters GetInstance(object obj) { }

	public Byte[] GetSeed() { }

	public virtual Asn1Object ToAsn1Object() { }

}
