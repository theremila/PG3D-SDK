namespace Org.BouncyCastle.Crypto.Tls;

public class ByteQueueStream : Stream
{
	private readonly ByteQueue buffer; //Field offset: 0x28

	public override int Available
	{
		 get { } //Length: 26
	}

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
		 get { } //Length: 3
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

	public ByteQueueStream() { }

	public virtual void Flush() { }

	public override int get_Available() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public override int Peek(Byte[] buf) { }

	public override int Read(Byte[] buf) { }

	public virtual int Read(Byte[] buf, int off, int len) { }

	public virtual int ReadByte() { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public override int Skip(int n) { }

	public override void Write(Byte[] buf) { }

	public virtual void Write(Byte[] buf, int off, int len) { }

	public virtual void WriteByte(byte b) { }

}
