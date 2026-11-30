namespace Org.BouncyCastle.Crypto.Engines;

public sealed class AesFastEngine : IBlockCipher
{
	private static readonly Byte[] S; //Field offset: 0x0
	private const uint m5; //Field offset: 0x0
	private const uint m4; //Field offset: 0x0
	private const uint m3; //Field offset: 0x0
	private const uint m2; //Field offset: 0x0
	private const uint m1; //Field offset: 0x0
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly Byte[] Si; //Field offset: 0x8
	private static readonly Byte[] rcon; //Field offset: 0x10
	private static readonly UInt32[] T0; //Field offset: 0x18
	private static readonly UInt32[] T1; //Field offset: 0x20
	private static readonly UInt32[] T2; //Field offset: 0x28
	private static readonly UInt32[] T3; //Field offset: 0x30
	private static readonly UInt32[] Tinv0; //Field offset: 0x38
	private static readonly UInt32[] Tinv1; //Field offset: 0x40
	private static readonly UInt32[] Tinv2; //Field offset: 0x48
	private static readonly UInt32[] Tinv3; //Field offset: 0x50
	private int ROUNDS; //Field offset: 0x10
	private UInt32[][] WorkingKey; //Field offset: 0x18
	private uint C0; //Field offset: 0x20
	private uint C1; //Field offset: 0x24
	private uint C2; //Field offset: 0x28
	private uint C3; //Field offset: 0x2C
	private bool forEncryption; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public override bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static AesFastEngine() { }

	public AesFastEngine() { }

	private void DecryptBlock(UInt32[][] KW) { }

	private void EncryptBlock(UInt32[][] KW) { }

	private static uint FFmulX(uint x) { }

	private static uint FFmulX2(uint x) { }

	private UInt32[][] GenerateWorkingKey(Byte[] key, bool forEncryption) { }

	public override string get_AlgorithmName() { }

	public override bool get_IsPartialBlockOkay() { }

	public override int GetBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	private static uint Inv_Mcol(uint x) { }

	private void PackBlock(Byte[] bytes, int off) { }

	public override int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public override void Reset() { }

	private static uint Shift(uint r, int shift) { }

	private static uint SubWord(uint x) { }

	private void UnPackBlock(Byte[] bytes, int off) { }

}
