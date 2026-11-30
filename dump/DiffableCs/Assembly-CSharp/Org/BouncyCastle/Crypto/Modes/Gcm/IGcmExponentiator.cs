namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public interface IGcmExponentiator
{

	public void ExponentiateX(long pow, Byte[] output) { }

	public void Init(Byte[] x) { }

}
