namespace Org.BouncyCastle.Crypto.Parameters;

public class ElGamalParameters : ICipherParameters
{
	private readonly BigInteger p; //Field offset: 0x10
	private readonly BigInteger g; //Field offset: 0x18
	private readonly int l; //Field offset: 0x20

	public BigInteger G
	{
		 get { } //Length: 5
	}

	public int L
	{
		 get { } //Length: 4
	}

	public BigInteger P
	{
		 get { } //Length: 5
	}

	public ElGamalParameters(BigInteger p, BigInteger g) { }

	public ElGamalParameters(BigInteger p, BigInteger g, int l) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(ElGamalParameters other) { }

	public BigInteger get_G() { }

	public int get_L() { }

	public BigInteger get_P() { }

	public virtual int GetHashCode() { }

}
