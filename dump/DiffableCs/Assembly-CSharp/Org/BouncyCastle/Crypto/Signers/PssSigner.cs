namespace Org.BouncyCastle.Crypto.Signers;

public class PssSigner : ISigner
{
	public const byte TrailerImplicit; //Field offset: 0x0
	private readonly IDigest contentDigest1; //Field offset: 0x10
	private readonly IDigest contentDigest2; //Field offset: 0x18
	private readonly IDigest mgfDigest; //Field offset: 0x20
	private readonly IAsymmetricBlockCipher cipher; //Field offset: 0x28
	private SecureRandom random; //Field offset: 0x30
	private int hLen; //Field offset: 0x38
	private int mgfhLen; //Field offset: 0x3C
	private int sLen; //Field offset: 0x40
	private bool sSet; //Field offset: 0x44
	private int emBits; //Field offset: 0x48
	private Byte[] salt; //Field offset: 0x50
	private Byte[] mDash; //Field offset: 0x58
	private Byte[] block; //Field offset: 0x60
	private byte trailer; //Field offset: 0x68

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	private PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest1, IDigest contentDigest2, IDigest mgfDigest, int saltLen, Byte[] salt, byte trailer) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLen) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, Byte[] salt) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, Byte[] salt) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLen, byte trailer) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen, byte trailer) { }

	public override void BlockUpdate(Byte[] input, int inOff, int length) { }

	private void ClearBlock(Byte[] block) { }

	public static PssSigner CreateRawSigner(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public static PssSigner CreateRawSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen, byte trailer) { }

	public override Byte[] GenerateSignature() { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forSigning, ICipherParameters parameters) { }

	private void ItoOSP(int i, Byte[] sp) { }

	private Byte[] MaskGeneratorFunction1(Byte[] Z, int zOff, int zLen, int length) { }

	public override void Reset() { }

	public override void Update(byte input) { }

	public override bool VerifySignature(Byte[] signature) { }

}
