namespace Org.BouncyCastle.Crypto.Engines;

public class Cast5Engine : IBlockCipher
{
	internal static readonly UInt32[] S1; //Field offset: 0x0
	private const int BLOCK_SIZE; //Field offset: 0x0
	internal static readonly UInt32[] S2; //Field offset: 0x8
	internal static readonly UInt32[] S3; //Field offset: 0x10
	internal static readonly UInt32[] S4; //Field offset: 0x18
	internal static readonly UInt32[] S5; //Field offset: 0x20
	internal static readonly UInt32[] S6; //Field offset: 0x28
	internal static readonly UInt32[] S7; //Field offset: 0x30
	internal static readonly UInt32[] S8; //Field offset: 0x38
	internal static readonly int MAX_ROUNDS; //Field offset: 0x40
	internal static readonly int RED_ROUNDS; //Field offset: 0x44
	private Int32[] _Kr; //Field offset: 0x10
	private UInt32[] _Km; //Field offset: 0x18
	private bool _encrypting; //Field offset: 0x20
	private Byte[] _workingKey; //Field offset: 0x28
	private int _rounds; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static Cast5Engine() { }

	public Cast5Engine() { }

	internal static void Bits32ToInts(uint inData, Int32[] b, int offset) { }

	internal void CAST_Decipher(uint L16, uint R16, UInt32[] result) { }

	internal void CAST_Encipher(uint L0, uint R0, UInt32[] result) { }

	internal override int DecryptBlock(Byte[] src, int srcIndex, Byte[] dst, int dstIndex) { }

	internal override int EncryptBlock(Byte[] src, int srcIndex, Byte[] dst, int dstIndex) { }

	internal static uint F1(uint D, uint Kmi, int Kri) { }

	internal static uint F2(uint D, uint Kmi, int Kri) { }

	internal static uint F3(uint D, uint Kmi, int Kri) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	internal static uint IntsTo32bits(Int32[] b, int i) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

	internal override void SetKey(Byte[] key) { }

}
