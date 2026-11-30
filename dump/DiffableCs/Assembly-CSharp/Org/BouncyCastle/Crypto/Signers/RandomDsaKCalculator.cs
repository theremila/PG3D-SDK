namespace Org.BouncyCastle.Crypto.Signers;

public class RandomDsaKCalculator : IDsaKCalculator
{
	private BigInteger q; //Field offset: 0x10
	private SecureRandom random; //Field offset: 0x18

	public override bool IsDeterministic
	{
		 get { } //Length: 3
	}

	public RandomDsaKCalculator() { }

	public override bool get_IsDeterministic() { }

	public override void Init(BigInteger n, SecureRandom random) { }

	public override void Init(BigInteger n, BigInteger d, Byte[] message) { }

	public override BigInteger NextK() { }

}
