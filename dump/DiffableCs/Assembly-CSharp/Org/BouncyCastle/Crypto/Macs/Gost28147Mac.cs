namespace Org.BouncyCastle.Crypto.Macs;

public class Gost28147Mac : IMac
{
	private const int blockSize; //Field offset: 0x0
	private const int macSize; //Field offset: 0x0
	private int bufOff; //Field offset: 0x10
	private Byte[] buf; //Field offset: 0x18
	private Byte[] mac; //Field offset: 0x20
	private bool firstStep; //Field offset: 0x28
	private Int32[] workingKey; //Field offset: 0x30
	private Byte[] S; //Field offset: 0x38

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Gost28147Mac() { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	private static int bytesToint(Byte[] input, int inOff) { }

	private static Byte[] CM5func(Byte[] buf, int bufOff, Byte[] mac) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	private static Int32[] generateWorkingKey(Byte[] userKey) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	private int gost28147_mainStep(int n1, int key) { }

	private void gost28147MacFunc(Int32[] workingKey, Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Init(ICipherParameters parameters) { }

	private static void intTobytes(int num, Byte[] output, int outOff) { }

	public override void Reset() { }

	public override void Update(byte input) { }

}
