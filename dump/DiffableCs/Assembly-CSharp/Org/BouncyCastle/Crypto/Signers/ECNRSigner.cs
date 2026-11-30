namespace Org.BouncyCastle.Crypto.Signers;

public class ECNRSigner : IDsa
{
	private bool forSigning; //Field offset: 0x10
	private ECKeyParameters key; //Field offset: 0x18
	private SecureRandom random; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public ECNRSigner() { }

	public override BigInteger[] GenerateSignature(Byte[] message) { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override bool VerifySignature(Byte[] message, BigInteger r, BigInteger s) { }

}
