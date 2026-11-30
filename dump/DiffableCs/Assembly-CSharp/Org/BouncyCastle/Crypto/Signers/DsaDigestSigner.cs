namespace Org.BouncyCastle.Crypto.Signers;

public class DsaDigestSigner : ISigner
{
	private readonly IDigest digest; //Field offset: 0x10
	private readonly IDsa dsaSigner; //Field offset: 0x18
	private bool forSigning; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 151
	}

	public DsaDigestSigner(IDsa signer, IDigest digest) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	private BigInteger[] DerDecode(Byte[] encoding) { }

	private Byte[] DerEncode(BigInteger r, BigInteger s) { }

	public override Byte[] GenerateSignature() { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

	public override bool VerifySignature(Byte[] signature) { }

}
