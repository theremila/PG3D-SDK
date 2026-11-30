namespace Org.BouncyCastle.Crypto.Engines;

public class RC4Engine : IStreamCipher
{
	private static readonly int STATE_LENGTH; //Field offset: 0x0
	private Byte[] engineState; //Field offset: 0x10
	private int x; //Field offset: 0x18
	private int y; //Field offset: 0x1C
	private Byte[] workingKey; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static RC4Engine() { }

	public RC4Engine() { }

	public override string get_AlgorithmName() { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override void ProcessBytes(Byte[] input, int inOff, int length, Byte[] output, int outOff) { }

	public override void Reset() { }

	public override byte ReturnByte(byte input) { }

	private void SetKey(Byte[] keyBytes) { }

}
