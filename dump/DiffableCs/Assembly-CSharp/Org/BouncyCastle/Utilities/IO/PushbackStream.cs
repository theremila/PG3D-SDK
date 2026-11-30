namespace Org.BouncyCastle.Utilities.IO;

public class PushbackStream : FilterStream
{
	private int buf; //Field offset: 0x30

	public PushbackStream(Stream s) { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual int ReadByte() { }

	public override void Unread(int b) { }

}
