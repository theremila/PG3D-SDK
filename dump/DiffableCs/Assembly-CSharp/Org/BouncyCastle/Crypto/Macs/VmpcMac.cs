namespace Org.BouncyCastle.Crypto.Macs;

public class VmpcMac : IMac
{
	private byte g; //Field offset: 0x10
	private byte n; //Field offset: 0x11
	private Byte[] P; //Field offset: 0x18
	private byte s; //Field offset: 0x20
	private Byte[] T; //Field offset: 0x28
	private Byte[] workingIV; //Field offset: 0x30
	private Byte[] workingKey; //Field offset: 0x38
	private byte x1; //Field offset: 0x40
	private byte x2; //Field offset: 0x41
	private byte x3; //Field offset: 0x42
	private byte x4; //Field offset: 0x43

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public VmpcMac() { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	private void initKey(Byte[] keyBytes, Byte[] ivBytes) { }

	public override void Reset() { }

	public override void Update(byte input) { }

}
