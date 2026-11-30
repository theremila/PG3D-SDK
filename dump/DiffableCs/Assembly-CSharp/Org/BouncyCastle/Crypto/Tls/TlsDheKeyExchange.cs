namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDheKeyExchange : TlsDHKeyExchange
{
	protected TlsSignerCredentials mServerCredentials; //Field offset: 0x58

	public TlsDheKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters) { }

	public virtual Byte[] GenerateServerKeyExchange() { }

	protected override ISigner InitVerifyer(TlsSigner tlsSigner, SignatureAndHashAlgorithm algorithm, SecurityParameters securityParameters) { }

	public virtual void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public virtual void ProcessServerKeyExchange(Stream input) { }

}
