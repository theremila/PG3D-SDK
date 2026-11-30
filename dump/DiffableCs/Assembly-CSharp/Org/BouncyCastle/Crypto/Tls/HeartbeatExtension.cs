namespace Org.BouncyCastle.Crypto.Tls;

public class HeartbeatExtension
{
	protected readonly byte mMode; //Field offset: 0x10

	public override byte Mode
	{
		 get { } //Length: 5
	}

	public HeartbeatExtension(byte mode) { }

	public override void Encode(Stream output) { }

	public override byte get_Mode() { }

	public static HeartbeatExtension Parse(Stream input) { }

}
