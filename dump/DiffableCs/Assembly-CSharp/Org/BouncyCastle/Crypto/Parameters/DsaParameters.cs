namespace Org.BouncyCastle.Crypto.Parameters;

public class DsaParameters : ICipherParameters
{
	private readonly BigInteger p; //Field offset: 0x10
	private readonly BigInteger q; //Field offset: 0x18
	private readonly BigInteger g; //Field offset: 0x20
	private readonly DsaValidationParameters validation; //Field offset: 0x28

	public BigInteger G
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

	public DsaValidationParameters ValidationParameters
	{
		 get { } //Length: 5
	}

	public DsaParameters(BigInteger p, BigInteger q, BigInteger g) { }

	public DsaParameters(BigInteger p, BigInteger q, BigInteger g, DsaValidationParameters parameters) { }

	public virtual bool Equals(object obj) { }

	protected bool Equals(DsaParameters other) { }

	public BigInteger get_G() { }

	public BigInteger get_P() { }

	public BigInteger get_Q() { }

	public DsaValidationParameters get_ValidationParameters() { }

	public virtual int GetHashCode() { }

}
