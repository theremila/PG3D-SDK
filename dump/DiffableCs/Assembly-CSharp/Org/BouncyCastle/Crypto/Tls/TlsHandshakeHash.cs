namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsHandshakeHash : IDigest
{

	public IDigest ForkPrfHash() { }

	public Byte[] GetFinalHash(byte hashAlgorithm) { }

	public void Init(TlsContext context) { }

	public TlsHandshakeHash NotifyPrfDetermined() { }

	public void SealHashAlgorithms() { }

	public TlsHandshakeHash StopTracking() { }

	public void TrackHashAlgorithm(byte hashAlgorithm) { }

}
