namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsClientContextImpl : AbstractTlsContext, TlsClientContext, TlsContext
{

	public virtual bool IsServer
	{
		 get { } //Length: 3
	}

	internal TlsClientContextImpl(SecureRandom secureRandom, SecurityParameters securityParameters) { }

	public virtual bool get_IsServer() { }

}
