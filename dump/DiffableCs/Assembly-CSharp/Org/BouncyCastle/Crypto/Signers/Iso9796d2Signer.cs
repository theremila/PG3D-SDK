namespace Org.BouncyCastle.Crypto.Signers;

public class Iso9796d2Signer : ISignerWithRecovery, ISigner
{
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerImplicit; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerRipeMD160; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerRipeMD128; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha1; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha256; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha512; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha384; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerWhirlpool; //Field offset: 0x0
	private IDigest digest; //Field offset: 0x10
	private IAsymmetricBlockCipher cipher; //Field offset: 0x18
	private int trailer; //Field offset: 0x20
	private int keyBits; //Field offset: 0x24
	private Byte[] block; //Field offset: 0x28
	private Byte[] mBuf; //Field offset: 0x30
	private int messageLength; //Field offset: 0x38
	private bool fullMessage; //Field offset: 0x3C
	private Byte[] recoveredMessage; //Field offset: 0x40
	private Byte[] preSig; //Field offset: 0x48
	private Byte[] preBlock; //Field offset: 0x50

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public Iso9796d2Signer(IAsymmetricBlockCipher cipher, IDigest digest, bool isImplicit) { }

	public Iso9796d2Signer(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	private void ClearBlock(Byte[] block) { }

	public override Byte[] GenerateSignature() { }

	public override string get_AlgorithmName() { }

	public override Byte[] GetRecoveredMessage() { }

	public override bool HasFullMessage() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	private bool IsSameAs(Byte[] a, Byte[] b) { }

	public override void Reset() { }

	private bool ReturnFalse(Byte[] block) { }

	public override void Update(byte input) { }

	public override void UpdateWithRecoveredMessage(Byte[] signature) { }

	public override bool VerifySignature(Byte[] signature) { }

}
