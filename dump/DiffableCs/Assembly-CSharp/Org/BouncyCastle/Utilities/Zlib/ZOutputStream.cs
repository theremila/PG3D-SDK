namespace Org.BouncyCastle.Utilities.Zlib;

public class ZOutputStream : Stream
{
	private const int BufferSize; //Field offset: 0x0
	protected ZStream z; //Field offset: 0x28
	protected int flushLevel; //Field offset: 0x30
	protected Byte[] buf; //Field offset: 0x38
	protected Byte[] buf1; //Field offset: 0x40
	protected bool compress; //Field offset: 0x48
	protected Stream output; //Field offset: 0x50
	protected bool closed; //Field offset: 0x58

	public virtual bool CanRead
	{
		 get { } //Length: 3
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 3
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public override int FlushMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public virtual long Length
	{
		 get { } //Length: 62
	}

	public virtual long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public override long TotalIn
	{
		 get { } //Length: 27
	}

	public override long TotalOut
	{
		 get { } //Length: 27
	}

	public ZOutputStream(Stream output) { }

	public ZOutputStream(Stream output, bool nowrap) { }

	public ZOutputStream(Stream output, ZStream z) { }

	public ZOutputStream(Stream output, int level) { }

	public ZOutputStream(Stream output, int level, bool nowrap) { }

	public virtual void Close() { }

	private void DoClose() { }

	public override void End() { }

	public override void Finish() { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public override int get_FlushMode() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public override long get_TotalIn() { }

	public override long get_TotalOut() { }

	private static ZStream GetDefaultZStream(bool nowrap) { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public override void set_FlushMode(int value) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] b, int off, int len) { }

	public virtual void WriteByte(byte b) { }

}
