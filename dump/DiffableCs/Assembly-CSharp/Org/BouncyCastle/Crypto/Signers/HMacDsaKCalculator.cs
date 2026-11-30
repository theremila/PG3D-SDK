namespace Org.BouncyCastle.Crypto.Signers;

public class HMacDsaKCalculator : IDsaKCalculator
{
	private readonly HMac hMac; //Field offset: 0x10
	private readonly Byte[] K; //Field offset: 0x18
	private readonly Byte[] V; //Field offset: 0x20
	private BigInteger n; //Field offset: 0x28

	public override bool IsDeterministic
	{
		 get { } //Length: 3
	}

	public HMacDsaKCalculator(IDigest digest) { }

	private BigInteger BitsToInt(Byte[] t) { }

	public override bool get_IsDeterministic() { }

	public override void Init(BigInteger n, SecureRandom random) { }

	public override void Init(BigInteger n, BigInteger d, Byte[] message) { }

	public override BigInteger NextK() { }

}
