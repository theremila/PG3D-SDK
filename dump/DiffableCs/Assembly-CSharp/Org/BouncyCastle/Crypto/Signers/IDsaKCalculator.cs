namespace Org.BouncyCastle.Crypto.Signers;

public interface IDsaKCalculator
{

	public bool IsDeterministic
	{
		 get { } //Length: 0
	}

	public bool get_IsDeterministic() { }

	public void Init(BigInteger n, SecureRandom random) { }

	public void Init(BigInteger n, BigInteger d, Byte[] message) { }

	public BigInteger NextK() { }

}
