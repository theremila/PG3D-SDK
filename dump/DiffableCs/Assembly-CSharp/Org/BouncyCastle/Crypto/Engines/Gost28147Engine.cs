namespace Org.BouncyCastle.Crypto.Engines;

public class Gost28147Engine : IBlockCipher
{
	private const int BlockSize; //Field offset: 0x0
	private static readonly Byte[] Sbox_Default; //Field offset: 0x0
	private static readonly Byte[] ESbox_Test; //Field offset: 0x8
	private static readonly Byte[] ESbox_A; //Field offset: 0x10
	private static readonly Byte[] ESbox_B; //Field offset: 0x18
	private static readonly Byte[] ESbox_C; //Field offset: 0x20
	private static readonly Byte[] ESbox_D; //Field offset: 0x28
	private static readonly Byte[] DSbox_Test; //Field offset: 0x30
	private static readonly Byte[] DSbox_A; //Field offset: 0x38
	private static readonly IDictionary sBoxes; //Field offset: 0x40
	private Int32[] workingKey; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private Byte[] S; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static Gost28147Engine() { }

	public Gost28147Engine() { }

	private static void AddSBox(string sBoxName, Byte[] sBox) { }

	private static int bytesToint(Byte[] inBytes, int inOff) { }

	private Int32[] generateWorkingKey(bool forEncryption, Byte[] userKey) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public static Byte[] GetSBox(string sBoxName) { }

	private int Gost28147_mainStep(int n1, int key) { }

	private void Gost28147Func(Int32[] workingKey, Byte[] inBytes, int inOff, Byte[] outBytes, int outOff) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private static void intTobytes(int num, Byte[] outBytes, int outOff) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

}
