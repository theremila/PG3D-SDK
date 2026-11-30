namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsContext
{

	public ProtocolVersion ClientVersion
	{
		 get { } //Length: 0
	}

	public bool IsServer
	{
		 get { } //Length: 0
	}

	public IRandomGenerator NonceRandomGenerator
	{
		 get { } //Length: 0
	}

	public TlsSession ResumableSession
	{
		 get { } //Length: 0
	}

	public SecureRandom SecureRandom
	{
		 get { } //Length: 0
	}

	public SecurityParameters SecurityParameters
	{
		 get { } //Length: 0
	}

	public ProtocolVersion ServerVersion
	{
		 get { } //Length: 0
	}

	public object UserObject
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Byte[] ExportKeyingMaterial(string asciiLabel, Byte[] context_value, int length) { }

	public ProtocolVersion get_ClientVersion() { }

	public bool get_IsServer() { }

	public IRandomGenerator get_NonceRandomGenerator() { }

	public TlsSession get_ResumableSession() { }

	public SecureRandom get_SecureRandom() { }

	public SecurityParameters get_SecurityParameters() { }

	public ProtocolVersion get_ServerVersion() { }

	public object get_UserObject() { }

	public void set_UserObject(object value) { }

}
