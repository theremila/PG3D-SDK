namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsStream : Stream
{
	private readonly TlsProtocol handler; //Field offset: 0x28

	public virtual bool CanRead
	{
		 get { } //Length: 47
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 3
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 47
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

	internal TlsStream(TlsProtocol handler) { }

	public virtual void Close() { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buf, int off, int len) { }

	public virtual int ReadByte() { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buf, int off, int len) { }

	public virtual void WriteByte(byte b) { }

}
