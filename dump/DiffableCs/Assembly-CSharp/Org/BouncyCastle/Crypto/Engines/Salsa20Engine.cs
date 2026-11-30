namespace Org.BouncyCastle.Crypto.Engines;

public class Salsa20Engine : IStreamCipher
{
	public static readonly int DEFAULT_ROUNDS; //Field offset: 0x0
	private const int StateSize; //Field offset: 0x0
	private static readonly UInt32[] TAU_SIGMA; //Field offset: 0x8
	[Obsolete]
	protected static readonly Byte[] sigma; //Field offset: 0x10
	[Obsolete]
	protected static readonly Byte[] tau; //Field offset: 0x18
	protected int rounds; //Field offset: 0x10
	private int index; //Field offset: 0x14
	internal UInt32[] engineState; //Field offset: 0x18
	internal UInt32[] x; //Field offset: 0x20
	private Byte[] keyStream; //Field offset: 0x28
	private bool initialised; //Field offset: 0x30
	private uint cW0; //Field offset: 0x34
	private uint cW1; //Field offset: 0x38
	private uint cW2; //Field offset: 0x3C

	public override string AlgorithmName
	{
		 get { } //Length: 188
	}

	protected override int NonceSize
	{
		 get { } //Length: 6
	}

	private static Salsa20Engine() { }

	public Salsa20Engine() { }

	public Salsa20Engine(int rounds) { }

	protected override void AdvanceCounter() { }

	protected override void GenerateKeyStream(Byte[] output) { }

	public override string get_AlgorithmName() { }

	protected override int get_NonceSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private bool LimitExceeded() { }

	private bool LimitExceeded(uint len) { }

	internal void PackTauOrSigma(int keyLength, UInt32[] state, int stateOffset) { }

	public override void ProcessBytes(Byte[] inBytes, int inOff, int len, Byte[] outBytes, int outOff) { }

	internal static uint R(uint x, int y) { }

	public override void Reset() { }

	protected override void ResetCounter() { }

	private void ResetLimitCounter() { }

	public override byte ReturnByte(byte input) { }

	internal static void SalsaCore(int rounds, UInt32[] input, UInt32[] x) { }

	protected override void SetKey(Byte[] keyBytes, Byte[] ivBytes) { }

}
