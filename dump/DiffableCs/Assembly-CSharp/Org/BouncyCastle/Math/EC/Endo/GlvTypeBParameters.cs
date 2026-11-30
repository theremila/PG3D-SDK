namespace Org.BouncyCastle.Math.EC.Endo;

public class GlvTypeBParameters
{
	protected readonly BigInteger m_beta; //Field offset: 0x10
	protected readonly BigInteger m_lambda; //Field offset: 0x18
	protected readonly BigInteger[] m_v1; //Field offset: 0x20
	protected readonly BigInteger[] m_v2; //Field offset: 0x28
	protected readonly BigInteger m_g1; //Field offset: 0x30
	protected readonly BigInteger m_g2; //Field offset: 0x38
	protected readonly int m_bits; //Field offset: 0x40

	public override BigInteger Beta
	{
		 get { } //Length: 5
	}

	public override int Bits
	{
		 get { } //Length: 4
	}

	public override BigInteger G1
	{
		 get { } //Length: 5
	}

	public override BigInteger G2
	{
		 get { } //Length: 5
	}

	public override BigInteger Lambda
	{
		 get { } //Length: 5
	}

	public override BigInteger[] V1
	{
		 get { } //Length: 5
	}

	public override BigInteger[] V2
	{
		 get { } //Length: 5
	}

	public GlvTypeBParameters(BigInteger beta, BigInteger lambda, BigInteger[] v1, BigInteger[] v2, BigInteger g1, BigInteger g2, int bits) { }

	public override BigInteger get_Beta() { }

	public override int get_Bits() { }

	public override BigInteger get_G1() { }

	public override BigInteger get_G2() { }

	public override BigInteger get_Lambda() { }

	public override BigInteger[] get_V1() { }

	public override BigInteger[] get_V2() { }

}
