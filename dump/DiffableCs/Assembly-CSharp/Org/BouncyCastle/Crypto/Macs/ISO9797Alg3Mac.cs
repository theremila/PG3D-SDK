namespace Org.BouncyCastle.Crypto.Macs;

public class ISO9797Alg3Mac : IMac
{
	private Byte[] mac; //Field offset: 0x10
	private Byte[] buf; //Field offset: 0x18
	private int bufOff; //Field offset: 0x20
	private IBlockCipher cipher; //Field offset: 0x28
	private IBlockCipherPadding padding; //Field offset: 0x30
	private int macSize; //Field offset: 0x38
	private KeyParameter lastKey2; //Field offset: 0x40
	private KeyParameter lastKey3; //Field offset: 0x48

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public ISO9797Alg3Mac(IBlockCipher cipher) { }

	public ISO9797Alg3Mac(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public ISO9797Alg3Mac(IBlockCipher cipher, int macSizeInBits) { }

	public ISO9797Alg3Mac(IBlockCipher cipher, int macSizeInBits, IBlockCipherPadding padding) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

}
