namespace Org.BouncyCastle.Crypto.Tls;

public class TlsMac
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly Byte[] secret; //Field offset: 0x18
	protected readonly IMac mac; //Field offset: 0x20
	protected readonly int digestBlockSize; //Field offset: 0x28
	protected readonly int digestOverhead; //Field offset: 0x2C
	protected readonly int macLength; //Field offset: 0x30

	public override Byte[] MacSecret
	{
		 get { } //Length: 5
	}

	public override int Size
	{
		 get { } //Length: 4
	}

	public TlsMac(TlsContext context, IDigest digest, Byte[] key, int keyOff, int keyLen) { }

	public override Byte[] CalculateMac(long seqNo, byte type, Byte[] message, int offset, int length) { }

	public override Byte[] CalculateMacConstantTime(long seqNo, byte type, Byte[] message, int offset, int length, int fullLength, Byte[] dummyData) { }

	public override Byte[] get_MacSecret() { }

	public override int get_Size() { }

	protected override int GetDigestBlockCount(int inputLength) { }

	protected override Byte[] Truncate(Byte[] bs) { }

}
