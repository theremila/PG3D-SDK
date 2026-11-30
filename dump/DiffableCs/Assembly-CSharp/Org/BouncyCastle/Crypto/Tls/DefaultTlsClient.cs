namespace Org.BouncyCastle.Crypto.Tls;

public abstract class DefaultTlsClient : AbstractTlsClient
{

	public DefaultTlsClient() { }

	public DefaultTlsClient(TlsCipherFactory cipherFactory) { }

	protected override TlsKeyExchange CreateDheKeyExchange(int keyExchange) { }

	protected override TlsKeyExchange CreateDHKeyExchange(int keyExchange) { }

	protected override TlsKeyExchange CreateECDheKeyExchange(int keyExchange) { }

	protected override TlsKeyExchange CreateECDHKeyExchange(int keyExchange) { }

	protected override TlsKeyExchange CreateRsaKeyExchange() { }

	public virtual Int32[] GetCipherSuites() { }

	public virtual TlsKeyExchange GetKeyExchange() { }

}
