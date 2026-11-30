namespace Org.BouncyCastle.Crypto.Tls;

public class ServerName
{
	protected readonly byte mNameType; //Field offset: 0x10
	protected readonly object mName; //Field offset: 0x18

	public override object Name
	{
		 get { } //Length: 5
	}

	public override byte NameType
	{
		 get { } //Length: 5
	}

	public ServerName(byte nameType, object name) { }

	public override void Encode(Stream output) { }

	public override object get_Name() { }

	public override byte get_NameType() { }

	public override string GetHostName() { }

	protected static bool IsCorrectType(byte nameType, object name) { }

	public static ServerName Parse(Stream input) { }

}
