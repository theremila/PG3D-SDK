namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsPeer
{

	public TlsCipher GetCipher() { }

	public TlsCompression GetCompression() { }

	public void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause) { }

	public void NotifyAlertReceived(byte alertLevel, byte alertDescription) { }

	public void NotifyHandshakeComplete() { }

	public void NotifySecureRenegotiation(bool secureRenegotiation) { }

	public bool ShouldUseGmtUnixTime() { }

}
