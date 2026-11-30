namespace Org.BouncyCastle.Crypto.Tls;

public class ServerNameList
{
	protected readonly IList mServerNameList; //Field offset: 0x10

	public override IList ServerNames
	{
		 get { } //Length: 5
	}

	public ServerNameList(IList serverNameList) { }

	private static Byte[] CheckNameType(Byte[] nameTypesSeen, byte nameType) { }

	public override void Encode(Stream output) { }

	public override IList get_ServerNames() { }

	public static ServerNameList Parse(Stream input) { }

}
