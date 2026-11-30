namespace Org.BouncyCastle.Crypto.Engines;

public class DesEdeEngine : DesEngine
{
	private Int32[] workingKey1; //Field offset: 0x18
	private Int32[] workingKey2; //Field offset: 0x20
	private Int32[] workingKey3; //Field offset: 0x28
	private bool forEncryption; //Field offset: 0x30

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public DesEdeEngine() { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessBlock(Byte[] input, int inOff, Byte[] output, int outOff) { }

	public virtual void Reset() { }

}
