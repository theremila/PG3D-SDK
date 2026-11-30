namespace Org.BouncyCastle.Crypto.Signers;

public class ECGost3410Signer : IDsa
{
	private ECKeyParameters key; //Field offset: 0x10
	private SecureRandom random; //Field offset: 0x18

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public ECGost3410Signer() { }

	protected override ECMultiplier CreateBasePointMultiplier() { }

	public override BigInteger[] GenerateSignature(Byte[] message) { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override bool VerifySignature(Byte[] message, BigInteger r, BigInteger s) { }

}
