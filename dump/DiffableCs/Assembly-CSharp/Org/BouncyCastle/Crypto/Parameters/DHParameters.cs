namespace Org.BouncyCastle.Crypto.Parameters;

public class DHParameters : ICipherParameters
{
	private const int DefaultMinimumLength; //Field offset: 0x0
	private readonly BigInteger p; //Field offset: 0x10
	private readonly BigInteger g; //Field offset: 0x18
	private readonly BigInteger q; //Field offset: 0x20
	private readonly BigInteger j; //Field offset: 0x28
	private readonly int m; //Field offset: 0x30
	private readonly int l; //Field offset: 0x34
	private readonly DHValidationParameters validation; //Field offset: 0x38

	public BigInteger G
	{
		 get { } //Length: 5
	}

	public BigInteger J
	{
		 get { } //Length: 5
	}

	public int L
	{
		 get { } //Length: 4
	}

	public int M
	{
		 get { } //Length: 4
	}

	public BigInteger P
	{
		 get { } //Length: 5
	}

	public BigInteger Q
	{
		 get { } //Length: 5
	}

	public DHValidationParameters ValidationParameters
	{
		 get { } //Length: 5
	}

	public DHParameters(BigInteger p, BigInteger g) { }

	public DHParameters(BigInteger p, BigInteger g, BigInteger q) { }

	public DHParameters(BigInteger p, BigInteger g, BigInteger q, int l) { }

	public DHParameters(BigInteger p, BigInteger g, BigInteger q, int m, int l) { }

	public DHParameters(BigInteger p, BigInteger g, BigInteger q, BigInteger j, DHValidationParameters validation) { }

	public DHParameters(BigInteger p, BigInteger g, BigInteger q, int m, int l, BigInteger j, DHValidationParameters validation) { }

	protected override bool Equals(DHParameters other) { }

	public virtual bool Equals(object obj) { }

	public BigInteger get_G() { }

	public BigInteger get_J() { }

	public int get_L() { }

	public int get_M() { }

	public BigInteger get_P() { }

	public BigInteger get_Q() { }

	public DHValidationParameters get_ValidationParameters() { }

	private static int GetDefaultMParam(int lParam) { }

	public virtual int GetHashCode() { }

}
