namespace Org.BouncyCastle.Crypto.Macs;

public class CMac : IMac
{
	private const byte CONSTANT_128; //Field offset: 0x0
	private const byte CONSTANT_64; //Field offset: 0x0
	private Byte[] ZEROES; //Field offset: 0x10
	private Byte[] mac; //Field offset: 0x18
	private Byte[] buf; //Field offset: 0x20
	private int bufOff; //Field offset: 0x28
	private IBlockCipher cipher; //Field offset: 0x30
	private int macSize; //Field offset: 0x38
	private Byte[] L; //Field offset: 0x40
	private Byte[] Lu; //Field offset: 0x48
	private Byte[] Lu2; //Field offset: 0x50

	public override string AlgorithmName
	{
		 get { } //Length: 70
	}

	public CMac(IBlockCipher cipher) { }

	public CMac(IBlockCipher cipher, int macSizeInBits) { }

	public override void BlockUpdate(Byte[] inBytes, int inOff, int len) { }

	public override int DoFinal(Byte[] outBytes, int outOff) { }

	private static Byte[] DoubleLu(Byte[] input) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	public override void Reset() { }

	private static int ShiftLeft(Byte[] block, Byte[] output) { }

	public override void Update(byte input) { }

}
