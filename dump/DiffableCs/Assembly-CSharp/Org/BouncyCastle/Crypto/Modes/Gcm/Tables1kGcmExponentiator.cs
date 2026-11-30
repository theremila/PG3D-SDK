namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public class Tables1kGcmExponentiator : IGcmExponentiator
{
	private IList lookupPowX2; //Field offset: 0x10

	public Tables1kGcmExponentiator() { }

	private void EnsureAvailable(int bit) { }

	public override void ExponentiateX(long pow, Byte[] output) { }

	public override void Init(Byte[] x) { }

}
