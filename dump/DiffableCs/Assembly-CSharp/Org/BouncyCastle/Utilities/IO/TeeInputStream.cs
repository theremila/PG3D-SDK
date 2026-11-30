namespace Org.BouncyCastle.Utilities.IO;

public class TeeInputStream : BaseInputStream
{
	private readonly Stream input; //Field offset: 0x30
	private readonly Stream tee; //Field offset: 0x38

	public TeeInputStream(Stream input, Stream tee) { }

	public virtual void Close() { }

	public virtual int Read(Byte[] buf, int off, int len) { }

	public virtual int ReadByte() { }

}
