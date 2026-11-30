namespace Org.BouncyCastle.Crypto.Signers;

public class Gost3410Signer : IDsa
{
	private Gost3410KeyParameters key; //Field offset: 0x10
	private SecureRandom random; //Field offset: 0x18

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Gost3410Signer() { }

	public override BigInteger[] GenerateSignature(Byte[] message) { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override bool VerifySignature(Byte[] message, BigInteger r, BigInteger s) { }

}
