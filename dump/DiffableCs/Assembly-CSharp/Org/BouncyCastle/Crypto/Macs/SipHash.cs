namespace Org.BouncyCastle.Crypto.Macs;

public class SipHash : IMac
{
	protected readonly int c; //Field offset: 0x10
	protected readonly int d; //Field offset: 0x14
	protected long k0; //Field offset: 0x18
	protected long k1; //Field offset: 0x20
	protected long v0; //Field offset: 0x28
	protected long v1; //Field offset: 0x30
	protected long v2; //Field offset: 0x38
	protected long v3; //Field offset: 0x40
	protected long m; //Field offset: 0x48
	protected int wordPos; //Field offset: 0x50
	protected int wordCount; //Field offset: 0x54

	public override string AlgorithmName
	{
		 get { } //Length: 123
	}

	public SipHash() { }

	public SipHash(int c, int d) { }

	protected override void ApplySipRounds(int n) { }

	public override void BlockUpdate(Byte[] input, int offset, int length) { }

	public override long DoFinal() { }

	public override int DoFinal(Byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetMacSize() { }

	public override void Init(ICipherParameters parameters) { }

	protected override void ProcessMessageWord() { }

	public override void Reset() { }

	protected static long RotateLeft(long x, int n) { }

	public override void Update(byte input) { }

}
