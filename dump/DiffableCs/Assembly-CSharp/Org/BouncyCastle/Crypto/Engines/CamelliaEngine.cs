namespace Org.BouncyCastle.Crypto.Engines;

public class CamelliaEngine : IBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly UInt32[] SIGMA; //Field offset: 0x0
	private static readonly UInt32[] SBOX1_1110; //Field offset: 0x8
	private static readonly UInt32[] SBOX4_4404; //Field offset: 0x10
	private static readonly UInt32[] SBOX2_0222; //Field offset: 0x18
	private static readonly UInt32[] SBOX3_3033; //Field offset: 0x20
	private bool initialised; //Field offset: 0x10
	private bool _keyIs128; //Field offset: 0x11
	private UInt32[] subkey; //Field offset: 0x18
	private UInt32[] kw; //Field offset: 0x20
	private UInt32[] ke; //Field offset: 0x28
	private UInt32[] state; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static CamelliaEngine() { }

	public CamelliaEngine() { }

	private static uint bytes2uint(Byte[] src, int offset) { }

	private static void camelliaF2(UInt32[] s, UInt32[] skey, int keyoff) { }

	private static void camelliaFLs(UInt32[] s, UInt32[] fkey, int keyoff) { }

	private static void decroldq(int rot, UInt32[] ki, int ioff, UInt32[] ko, int ooff) { }

	private static void decroldqo32(int rot, UInt32[] ki, int ioff, UInt32[] ko, int ooff) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private static uint leftRotate(uint x, int s) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	private int processBlock128(Byte[] input, int inOff, Byte[] output, int outOff) { }

	private int processBlock192or256(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

	private static uint rightRotate(uint x, int s) { }

	private static void roldq(int rot, UInt32[] ki, int ioff, UInt32[] ko, int ooff) { }

	private static void roldqo32(int rot, UInt32[] ki, int ioff, UInt32[] ko, int ooff) { }

	private void setKey(bool forEncryption, Byte[] key) { }

	private static void uint2bytes(uint word, Byte[] dst, int offset) { }

}
