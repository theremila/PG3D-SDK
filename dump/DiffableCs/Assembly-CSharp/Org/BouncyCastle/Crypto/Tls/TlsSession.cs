namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSession
{

	public bool IsResumable
	{
		 get { } //Length: 0
	}

	public Byte[] SessionID
	{
		 get { } //Length: 0
	}

	public SessionParameters ExportSessionParameters() { }

	public bool get_IsResumable() { }

	public Byte[] get_SessionID() { }

	public void Invalidate() { }

}
