namespace Org.BouncyCastle.Crypto.Tls;

public class Ssl3Mac : IMac
{
	private const byte IPAD_BYTE; //Field offset: 0x0
	private const byte OPAD_BYTE; //Field offset: 0x0
	internal static readonly Byte[] IPAD; //Field offset: 0x0
	internal static readonly Byte[] OPAD; //Field offset: 0x8
	private readonly IDigest digest; //Field offset: 0x10
	private readonly int padLength; //Field offset: 0x18
	private Byte[] secret; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static Ssl3Mac() { }

	public Ssl3Mac(IDigest digest) { }

	public override void BlockUpdate(Byte[] input, int inOff, int len) { }

	public override int DoFinal(Byte[] output, int outOff) { }

	private static Byte[] GenPad(byte b, int count) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	public override void Reset() { }

	public override void Update(byte input) { }

}
