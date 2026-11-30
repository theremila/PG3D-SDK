namespace Org.BouncyCastle.Crypto.Macs;

public class Poly1305 : IMac
{
	private const int BlockSize; //Field offset: 0x0
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly Byte[] singleByte; //Field offset: 0x18
	private uint r0; //Field offset: 0x20
	private uint r1; //Field offset: 0x24
	private uint r2; //Field offset: 0x28
	private uint r3; //Field offset: 0x2C
	private uint r4; //Field offset: 0x30
	private uint s1; //Field offset: 0x34
	private uint s2; //Field offset: 0x38
	private uint s3; //Field offset: 0x3C
	private uint s4; //Field offset: 0x40
	private uint k0; //Field offset: 0x44
	private uint k1; //Field offset: 0x48
	private uint k2; //Field offset: 0x4C
	private uint k3; //Field offset: 0x50
	private Byte[] currentBlock; //Field offset: 0x58
	private int currentBlockOffset; //Field offset: 0x60
	private uint h0; //Field offset: 0x64
	private uint h1; //Field offset: 0x68
	private uint h2; //Field offset: 0x6C
	private uint h3; //Field offset: 0x70
	private uint h4; //Field offset: 0x74

	public override string AlgorithmName
	{
		 get { } //Length: 122
	}

	public Poly1305() { }

	public Poly1305(IBlockCipher cipher) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	private static ulong mul32x32_64(uint i1, uint i2) { }

	private void ProcessBlock() { }

	public override void Reset() { }

	private void SetKey(Byte[] key, Byte[] nonce) { }

	public override void Update(byte input) { }

}
