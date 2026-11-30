namespace Org.BouncyCastle.Crypto.Macs;

public class CfbBlockCipherMac : IMac
{
	private Byte[] mac; //Field offset: 0x10
	private Byte[] Buffer; //Field offset: 0x18
	private int bufOff; //Field offset: 0x20
	private MacCFBBlockCipher cipher; //Field offset: 0x28
	private IBlockCipherPadding padding; //Field offset: 0x30
	private int macSize; //Field offset: 0x38

	public override string AlgorithmName
	{
		 get { } //Length: 163
	}

	public CfbBlockCipherMac(IBlockCipher cipher) { }

	public CfbBlockCipherMac(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public CfbBlockCipherMac(IBlockCipher cipher, int cfbBitSize, int macSizeInBits) { }

	public CfbBlockCipherMac(IBlockCipher cipher, int cfbBitSize, int macSizeInBits, IBlockCipherPadding padding) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

}
