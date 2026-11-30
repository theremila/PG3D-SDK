namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsPeer : TlsPeer
{

	protected AbstractTlsPeer() { }

	public abstract TlsCipher GetCipher() { }

	public abstract TlsCompression GetCompression() { }

	public override void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause) { }

	public override void NotifyAlertReceived(byte alertLevel, byte alertDescription) { }

	public override void NotifyHandshakeComplete() { }

	public override void NotifySecureRenegotiation(bool secureRenegotiation) { }

	public override bool ShouldUseGmtUnixTime() { }

}
