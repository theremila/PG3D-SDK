namespace Org.BouncyCastle.Crypto.Macs;

public class CbcBlockCipherMac : IMac
{
	private Byte[] buf; //Field offset: 0x10
	private int bufOff; //Field offset: 0x18
	private IBlockCipher cipher; //Field offset: 0x20
	private IBlockCipherPadding padding; //Field offset: 0x28
	private int macSize; //Field offset: 0x30

	public override string AlgorithmName
	{
		 get { } //Length: 70
	}

	public CbcBlockCipherMac(IBlockCipher cipher) { }

	public CbcBlockCipherMac(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public CbcBlockCipherMac(IBlockCipher cipher, int macSizeInBits) { }

	public CbcBlockCipherMac(IBlockCipher cipher, int macSizeInBits, IBlockCipherPadding padding) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

}
