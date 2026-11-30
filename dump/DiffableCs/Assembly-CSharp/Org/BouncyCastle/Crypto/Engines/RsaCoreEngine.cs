namespace Org.BouncyCastle.Crypto.Engines;

internal class RsaCoreEngine
{
	private RsaKeyParameters key; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private int bitSize; //Field offset: 0x1C

	public RsaCoreEngine() { }

	public override BigInteger ConvertInput(Byte[] inBuf, int inOff, int inLen) { }

	public override Byte[] ConvertOutput(BigInteger result) { }

	public override int GetInputBlockSize() { }

	public override int GetOutputBlockSize() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override BigInteger ProcessBlock(BigInteger input) { }

}
