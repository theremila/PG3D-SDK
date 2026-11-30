namespace Org.BouncyCastle.Crypto.Parameters;

public class Gost3410Parameters : ICipherParameters
{
	private readonly BigInteger p; //Field offset: 0x10
	private readonly BigInteger q; //Field offset: 0x18
	private readonly BigInteger a; //Field offset: 0x20
	private readonly Gost3410ValidationParameters validation; //Field offset: 0x28

	public BigInteger A
	{
		 get { } //Length: 5
	}

	public BigInteger P
	{
		 get { } //Length: 5
	}

	public BigInteger Q
	{
		 get { } //Length: 5
	}

	public Gost3410ValidationParameters ValidationParameters
	{
		 get { } //Length: 5
	}

	public Gost3410Parameters(BigInteger p, BigInteger q, BigInteger a) { }

	public Gost3410Parameters(BigInteger p, BigInteger q, BigInteger a, Gost3410ValidationParameters validation) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(Gost3410Parameters other) { }

	public BigInteger get_A() { }

	public BigInteger get_P() { }

	public BigInteger get_Q() { }

	public Gost3410ValidationParameters get_ValidationParameters() { }

	public virtual int GetHashCode() { }

}
