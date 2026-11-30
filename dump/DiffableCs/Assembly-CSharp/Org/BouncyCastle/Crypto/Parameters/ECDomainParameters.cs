namespace Org.BouncyCastle.Crypto.Parameters;

public class ECDomainParameters
{
	internal ECCurve curve; //Field offset: 0x10
	internal Byte[] seed; //Field offset: 0x18
	internal ECPoint g; //Field offset: 0x20
	internal BigInteger n; //Field offset: 0x28
	internal BigInteger h; //Field offset: 0x30

	public ECCurve Curve
	{
		 get { } //Length: 5
	}

	public ECPoint G
	{
		 get { } //Length: 5
	}

	public BigInteger H
	{
		 get { } //Length: 5
	}

	public BigInteger N
	{
		 get { } //Length: 5
	}

	public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n) { }

	public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h) { }

	public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, Byte[] seed) { }

	public virtual bool Equals(object obj) { }

	protected override bool Equals(ECDomainParameters other) { }

	public ECCurve get_Curve() { }

	public ECPoint get_G() { }

	public BigInteger get_H() { }

	public BigInteger get_N() { }

	public virtual int GetHashCode() { }

	public Byte[] GetSeed() { }

}
