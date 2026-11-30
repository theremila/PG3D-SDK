namespace Org.BouncyCastle.Crypto.Signers;

public class RsaDigestSigner : ISigner
{
	private static readonly IDictionary oidMap; //Field offset: 0x0
	private readonly IAsymmetricBlockCipher rsaEngine; //Field offset: 0x10
	private readonly AlgorithmIdentifier algId; //Field offset: 0x18
	private readonly IDigest digest; //Field offset: 0x20
	private bool forSigning; //Field offset: 0x28

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static RsaDigestSigner() { }

	public RsaDigestSigner(IDigest digest) { }

	public RsaDigestSigner(IDigest digest, DerObjectIdentifier digestOid) { }

	public RsaDigestSigner(IDigest digest, AlgorithmIdentifier algId) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	private Byte[] DerEncode(Byte[] hash) { }

	public override Byte[] GenerateSignature() { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

	public override bool VerifySignature(Byte[] signature) { }

}
