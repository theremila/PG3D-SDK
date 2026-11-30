namespace Org.BouncyCastle.Crypto.Macs;

public class HMac : IMac
{
	private const byte IPAD; //Field offset: 0x0
	private const byte OPAD; //Field offset: 0x0
	private readonly IDigest digest; //Field offset: 0x10
	private readonly int digestSize; //Field offset: 0x18
	private readonly int blockLength; //Field offset: 0x1C
	private IMemoable ipadState; //Field offset: 0x20
	private IMemoable opadState; //Field offset: 0x28
	private readonly Byte[] inputPad; //Field offset: 0x30
	private readonly Byte[] outputBuf; //Field offset: 0x38

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	public HMac(IDigest digest) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override IDigest GetUnderlyingDigest() { }

	public override void Init(ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

	private static void XorPad(Byte[] pad, int len, byte n) { }

}
