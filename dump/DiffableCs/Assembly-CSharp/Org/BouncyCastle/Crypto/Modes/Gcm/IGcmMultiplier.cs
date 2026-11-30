namespace Org.BouncyCastle.Crypto.Modes.Gcm;

public interface IGcmMultiplier
{

	public void Init(Byte[] H) { }

	public void MultiplyH(Byte[] x) { }

}
