namespace Org.BouncyCastle.Crypto.Tls;

public class TlsFatalAlert : IOException
{
	private readonly byte alertDescription; //Field offset: 0x90

	public override byte AlertDescription
	{
		 get { } //Length: 8
	}

	public TlsFatalAlert(byte alertDescription) { }

	public TlsFatalAlert(byte alertDescription, Exception alertCause) { }

	public override byte get_AlertDescription() { }

}
