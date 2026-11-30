namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsSessionImpl : TlsSession
{
	internal readonly Byte[] mSessionID; //Field offset: 0x10
	internal SessionParameters mSessionParameters; //Field offset: 0x18

	public override bool IsResumable
	{
		 get { } //Length: 146
	}

	public override Byte[] SessionID
	{
		 get { } //Length: 140
	}

	internal TlsSessionImpl(Byte[] sessionID, SessionParameters sessionParameters) { }

	public override SessionParameters ExportSessionParameters() { }

	public override bool get_IsResumable() { }

	public override Byte[] get_SessionID() { }

	public override void Invalidate() { }

}
