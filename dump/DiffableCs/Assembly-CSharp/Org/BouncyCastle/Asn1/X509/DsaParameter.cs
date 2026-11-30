namespace Org.BouncyCastle.Asn1.X509;

public class DsaParameter : Asn1Encodable
{
	internal readonly DerInteger p; //Field offset: 0x10
	internal readonly DerInteger q; //Field offset: 0x18
	internal readonly DerInteger g; //Field offset: 0x20

	public BigInteger G
	{
		 get { } //Length: 105
	}

	public BigInteger P
	{
		 get { } //Length: 105
	}

	public BigInteger Q
	{
		 get { } //Length: 105
	}

	public DsaParameter(BigInteger p, BigInteger q, BigInteger g) { }

	private DsaParameter(Asn1Sequence seq) { }

	public BigInteger get_G() { }

	public BigInteger get_P() { }

	public BigInteger get_Q() { }

	public static DsaParameter GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DsaParameter GetInstance(object obj) { }

	public virtual Asn1Object ToAsn1Object() { }

}
