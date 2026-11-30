namespace Org.BouncyCastle.Crypto.Signers;

public class ECDsaSigner : IDsa
{
	private static readonly BigInteger Eight; //Field offset: 0x0
	protected readonly IDsaKCalculator kCalculator; //Field offset: 0x10
	protected ECKeyParameters key; //Field offset: 0x18
	protected SecureRandom random; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static ECDsaSigner() { }

	public ECDsaSigner() { }

	public ECDsaSigner(IDsaKCalculator kCalculator) { }

	protected override BigInteger CalculateE(BigInteger n, Byte[] message) { }

	protected override ECMultiplier CreateBasePointMultiplier() { }

	public override BigInteger[] GenerateSignature(Byte[] message) { }

	public override string get_AlgorithmName() { }

	protected override ECFieldElement GetDenominator(int coordinateSystem, ECPoint p) { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	protected override SecureRandom InitSecureRandom(bool needed, SecureRandom provided) { }

	public override bool VerifySignature(Byte[] message, BigInteger r, BigInteger s) { }

}
