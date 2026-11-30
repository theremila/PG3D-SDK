namespace Org.BouncyCastle.Crypto.Signers;

public class X931Signer : ISigner
{
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_IMPLICIT; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_RIPEMD160; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_RIPEMD128; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_SHA1; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_SHA256; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_SHA512; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_SHA384; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_WHIRLPOOL; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TRAILER_SHA224; //Field offset: 0x0
	private IDigest digest; //Field offset: 0x10
	private IAsymmetricBlockCipher cipher; //Field offset: 0x18
	private RsaKeyParameters kParam; //Field offset: 0x20
	private int trailer; //Field offset: 0x28
	private int keyBits; //Field offset: 0x2C
	private Byte[] block; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 177
	}

	public X931Signer(IAsymmetricBlockCipher cipher, IDigest digest, bool isImplicit) { }

	public X931Signer(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public override void BlockUpdate(Byte[] input, int off, int len) { }

	private void ClearBlock(Byte[] block) { }

	private void CreateSignatureBlock() { }

	public override Byte[] GenerateSignature() { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte b) { }

	public override bool VerifySignature(Byte[] signature) { }

}
