namespace Org.BouncyCastle.Asn1;

public abstract class Asn1Generator
{
	private Stream _out; //Field offset: 0x10

	protected Stream Out
	{
		 get { } //Length: 5
	}

	protected Asn1Generator(Stream outStream) { }

	public abstract void AddObject(Asn1Encodable obj) { }

	public abstract void Close() { }

	protected Stream get_Out() { }

	public abstract Stream GetRawOutputStream() { }

}
