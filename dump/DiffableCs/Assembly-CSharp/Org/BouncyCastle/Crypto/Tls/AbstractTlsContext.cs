namespace Org.BouncyCastle.Crypto.Tls;

internal abstract class AbstractTlsContext : TlsContext
{
	private static long counter; //Field offset: 0x0
	private readonly IRandomGenerator mNonceRandom; //Field offset: 0x10
	private readonly SecureRandom mSecureRandom; //Field offset: 0x18
	private readonly SecurityParameters mSecurityParameters; //Field offset: 0x20
	private ProtocolVersion mClientVersion; //Field offset: 0x28
	private ProtocolVersion mServerVersion; //Field offset: 0x30
	private TlsSession mSession; //Field offset: 0x38
	private object mUserObject; //Field offset: 0x40

	public override ProtocolVersion ClientVersion
	{
		 get { } //Length: 5
	}

	public abstract bool IsServer
	{
		 get { } //Length: 0
	}

	public override IRandomGenerator NonceRandomGenerator
	{
		 get { } //Length: 5
	}

	public override TlsSession ResumableSession
	{
		 get { } //Length: 5
	}

	public override SecureRandom SecureRandom
	{
		 get { } //Length: 5
	}

	public override SecurityParameters SecurityParameters
	{
		 get { } //Length: 5
	}

	public override ProtocolVersion ServerVersion
	{
		 get { } //Length: 5
	}

	public override object UserObject
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private static AbstractTlsContext() { }

	internal AbstractTlsContext(SecureRandom secureRandom, SecurityParameters securityParameters) { }

	public override Byte[] ExportKeyingMaterial(string asciiLabel, Byte[] context_value, int length) { }

	public override ProtocolVersion get_ClientVersion() { }

	public abstract bool get_IsServer() { }

	public override IRandomGenerator get_NonceRandomGenerator() { }

	public override TlsSession get_ResumableSession() { }

	public override SecureRandom get_SecureRandom() { }

	public override SecurityParameters get_SecurityParameters() { }

	public override ProtocolVersion get_ServerVersion() { }

	public override object get_UserObject() { }

	private static long NextCounterValue() { }

	public override void set_UserObject(object value) { }

	internal override void SetClientVersion(ProtocolVersion clientVersion) { }

	internal override void SetResumableSession(TlsSession session) { }

	internal override void SetServerVersion(ProtocolVersion serverVersion) { }

}
