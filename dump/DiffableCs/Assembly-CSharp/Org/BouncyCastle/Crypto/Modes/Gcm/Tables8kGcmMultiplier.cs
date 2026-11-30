namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public sealed class Tables8kGcmMultiplier : IGcmMultiplier
{
	private Byte[] H; //Field offset: 0x10
	private UInt32[][][] M; //Field offset: 0x18

	public Tables8kGcmMultiplier() { }

	public override void Init(Byte[] H) { }

	public override void MultiplyH(Byte[] x) { }

}
