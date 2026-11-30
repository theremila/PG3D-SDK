namespace Org.BouncyCastle.Crypto.Signers;

public class GenericSigner : ISigner
{
	private readonly IAsymmetricBlockCipher engine; //Field offset: 0x10
	private readonly IDigest digest; //Field offset: 0x18
	private bool forSigning; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 341
	}

	public GenericSigner(IAsymmetricBlockCipher engine, IDigest digest) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	public override Byte[] GenerateSignature() { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

	public override bool VerifySignature(Byte[] signature) { }

}
